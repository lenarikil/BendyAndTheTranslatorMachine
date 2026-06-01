using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;

namespace System.Drawing
{
	// Token: 0x0200007C RID: 124
	public class IconConverter : ExpandableObjectConverter
	{
		// Token: 0x060005DC RID: 1500 RVA: 0x00010DA2 File Offset: 0x0000EFA2
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(byte[]);
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00010DB9 File Offset: 0x0000EFB9
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(byte[]) || destinationType == typeof(string);
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00010DE4 File Offset: 0x0000EFE4
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			byte[] array = value as byte[];
			if (array == null)
			{
				return base.ConvertFrom(context, culture, value);
			}
			return new Icon(new MemoryStream(array));
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00010E10 File Offset: 0x0000F010
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value is Icon && destinationType == typeof(string))
			{
				return value.ToString();
			}
			if (value == null && destinationType == typeof(string))
			{
				return "(none)";
			}
			if (this.CanConvertTo(null, destinationType))
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					((Icon)value).Save(memoryStream);
					return memoryStream.ToArray();
				}
			}
			string text = "IconConverter can not convert from ";
			Type type = value.GetType();
			return new NotSupportedException(text + ((type != null) ? type.ToString() : null));
		}
	}
}
