using System;
using System.ComponentModel.Design.Serialization;
using System.Globalization;

namespace System.ComponentModel
{
	// Token: 0x020003F6 RID: 1014
	public abstract class TypeListConverter : TypeConverter
	{
		// Token: 0x06002115 RID: 8469 RVA: 0x00071E9C File Offset: 0x0007009C
		protected TypeListConverter(Type[] types)
		{
			this._types = types;
		}

		// Token: 0x06002116 RID: 8470 RVA: 0x00069EB7 File Offset: 0x000680B7
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06002117 RID: 8471 RVA: 0x00069ED5 File Offset: 0x000680D5
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06002118 RID: 8472 RVA: 0x00071EAC File Offset: 0x000700AC
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				foreach (Type type in this._types)
				{
					if (value.Equals(type.FullName))
					{
						return type;
					}
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06002119 RID: 8473 RVA: 0x00071EF4 File Offset: 0x000700F4
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (!(destinationType == typeof(string)))
			{
				return base.ConvertTo(context, culture, value, destinationType);
			}
			if (value == null)
			{
				return "(none)";
			}
			return ((Type)value).FullName;
		}

		// Token: 0x0600211A RID: 8474 RVA: 0x00071F4C File Offset: 0x0007014C
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (this._values == null)
			{
				object[] array;
				if (this._types != null)
				{
					array = new object[this._types.Length];
					Array.Copy(this._types, array, this._types.Length);
				}
				else
				{
					array = null;
				}
				this._values = new TypeConverter.StandardValuesCollection(array);
			}
			return this._values;
		}

		// Token: 0x0600211B RID: 8475 RVA: 0x0000390E File Offset: 0x00001B0E
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x0600211C RID: 8476 RVA: 0x0000390E File Offset: 0x00001B0E
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x04000FF6 RID: 4086
		private readonly Type[] _types;

		// Token: 0x04000FF7 RID: 4087
		private TypeConverter.StandardValuesCollection _values;
	}
}
