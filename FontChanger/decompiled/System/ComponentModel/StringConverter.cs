using System;
using System.Globalization;

namespace System.ComponentModel
{
	// Token: 0x020003ED RID: 1005
	public class StringConverter : TypeConverter
	{
		// Token: 0x060020E7 RID: 8423 RVA: 0x0001846B File Offset: 0x0001666B
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060020E8 RID: 8424 RVA: 0x000718F1 File Offset: 0x0006FAF1
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				return (string)value;
			}
			if (value == null)
			{
				return string.Empty;
			}
			return base.ConvertFrom(context, culture, value);
		}
	}
}
