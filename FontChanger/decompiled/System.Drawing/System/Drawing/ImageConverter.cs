using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;

namespace System.Drawing
{
	// Token: 0x02000082 RID: 130
	public class ImageConverter : TypeConverter
	{
		// Token: 0x06000630 RID: 1584 RVA: 0x00010DA2 File Offset: 0x0000EFA2
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(byte[]);
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00010DB9 File Offset: 0x0000EFB9
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(byte[]) || destinationType == typeof(string);
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0001200C File Offset: 0x0001020C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			byte[] array = value as byte[];
			if (array == null)
			{
				return base.ConvertFrom(context, culture, value);
			}
			return Image.FromStream(new MemoryStream(array));
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00012038 File Offset: 0x00010238
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return "(none)";
			}
			if (value is Image)
			{
				if (destinationType == typeof(string))
				{
					return value.ToString();
				}
				if (this.CanConvertTo(null, destinationType))
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						((Image)value).Save(memoryStream, ((Image)value).RawFormat);
						return memoryStream.ToArray();
					}
				}
			}
			throw new NotSupportedException(Locale.GetText("ImageConverter can not convert from type '{0}'.", new object[] { value.GetType() }));
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x000120DC File Offset: 0x000102DC
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			return TypeDescriptor.GetProperties(typeof(Image), attributes);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00003610 File Offset: 0x00001810
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return true;
		}
	}
}
