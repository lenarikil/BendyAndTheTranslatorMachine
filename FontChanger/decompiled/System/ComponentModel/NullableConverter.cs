using System;
using System.Collections;
using System.Globalization;

namespace System.ComponentModel
{
	// Token: 0x020003DD RID: 989
	public class NullableConverter : TypeConverter
	{
		// Token: 0x06002035 RID: 8245 RVA: 0x0006F960 File Offset: 0x0006DB60
		public NullableConverter(Type type)
		{
			this.NullableType = type;
			this.UnderlyingType = Nullable.GetUnderlyingType(type);
			if (this.UnderlyingType == null)
			{
				throw new ArgumentException("The specified type is not a nullable type.", "type");
			}
			this.UnderlyingTypeConverter = TypeDescriptor.GetConverter(this.UnderlyingType);
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x0006F9B5 File Offset: 0x0006DBB5
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			if (sourceType == this.UnderlyingType)
			{
				return true;
			}
			if (this.UnderlyingTypeConverter != null)
			{
				return this.UnderlyingTypeConverter.CanConvertFrom(context, sourceType);
			}
			return base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x0006F9E8 File Offset: 0x0006DBE8
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null || value.GetType() == this.UnderlyingType)
			{
				return value;
			}
			if (value is string && string.IsNullOrEmpty(value as string))
			{
				return null;
			}
			if (this.UnderlyingTypeConverter != null)
			{
				return this.UnderlyingTypeConverter.ConvertFrom(context, culture, value);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x0006FA44 File Offset: 0x0006DC44
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			if (destinationType == this.UnderlyingType)
			{
				return true;
			}
			if (this.UnderlyingTypeConverter != null)
			{
				return this.UnderlyingTypeConverter.CanConvertTo(context, destinationType);
			}
			return base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x0006FA74 File Offset: 0x0006DC74
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == this.UnderlyingType && value != null && this.NullableType.IsInstanceOfType(value))
			{
				return value;
			}
			if (value == null)
			{
				if (destinationType == typeof(string))
				{
					return string.Empty;
				}
			}
			else if (this.UnderlyingTypeConverter != null)
			{
				return this.UnderlyingTypeConverter.ConvertTo(context, culture, value, destinationType);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x0006FAF8 File Offset: 0x0006DCF8
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			if (this.UnderlyingTypeConverter != null)
			{
				return this.UnderlyingTypeConverter.CreateInstance(context, propertyValues);
			}
			return base.CreateInstance(context, propertyValues);
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x0006FB18 File Offset: 0x0006DD18
		public override bool GetCreateInstanceSupported(ITypeDescriptorContext context)
		{
			if (this.UnderlyingTypeConverter != null)
			{
				return this.UnderlyingTypeConverter.GetCreateInstanceSupported(context);
			}
			return base.GetCreateInstanceSupported(context);
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x0006FB38 File Offset: 0x0006DD38
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			if (this.UnderlyingTypeConverter != null)
			{
				return this.UnderlyingTypeConverter.GetProperties(context, value, attributes);
			}
			return base.GetProperties(context, value, attributes);
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x0006FB67 File Offset: 0x0006DD67
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			if (this.UnderlyingTypeConverter != null)
			{
				return this.UnderlyingTypeConverter.GetPropertiesSupported(context);
			}
			return base.GetPropertiesSupported(context);
		}

		// Token: 0x0600203E RID: 8254 RVA: 0x0006FB88 File Offset: 0x0006DD88
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (this.UnderlyingTypeConverter != null)
			{
				TypeConverter.StandardValuesCollection standardValues = this.UnderlyingTypeConverter.GetStandardValues(context);
				if (this.GetStandardValuesSupported(context) && standardValues != null)
				{
					object[] array = new object[standardValues.Count + 1];
					int num = 0;
					array[num++] = null;
					foreach (object obj in standardValues)
					{
						array[num++] = obj;
					}
					return new TypeConverter.StandardValuesCollection(array);
				}
			}
			return base.GetStandardValues(context);
		}

		// Token: 0x0600203F RID: 8255 RVA: 0x0006FC24 File Offset: 0x0006DE24
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			if (this.UnderlyingTypeConverter != null)
			{
				return this.UnderlyingTypeConverter.GetStandardValuesExclusive(context);
			}
			return base.GetStandardValuesExclusive(context);
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x0006FC42 File Offset: 0x0006DE42
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			if (this.UnderlyingTypeConverter != null)
			{
				return this.UnderlyingTypeConverter.GetStandardValuesSupported(context);
			}
			return base.GetStandardValuesSupported(context);
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x0006FC60 File Offset: 0x0006DE60
		public override bool IsValid(ITypeDescriptorContext context, object value)
		{
			if (this.UnderlyingTypeConverter != null)
			{
				return value == null || this.UnderlyingTypeConverter.IsValid(context, value);
			}
			return base.IsValid(context, value);
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06002042 RID: 8258 RVA: 0x0006FC92 File Offset: 0x0006DE92
		public Type NullableType { get; }

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06002043 RID: 8259 RVA: 0x0006FC9A File Offset: 0x0006DE9A
		public Type UnderlyingType { get; }

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06002044 RID: 8260 RVA: 0x0006FCA2 File Offset: 0x0006DEA2
		public TypeConverter UnderlyingTypeConverter { get; }
	}
}
