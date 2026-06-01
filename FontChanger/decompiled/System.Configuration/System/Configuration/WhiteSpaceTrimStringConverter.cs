using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Configuration
{
	// Token: 0x02000076 RID: 118
	public sealed class WhiteSpaceTrimStringConverter : ConfigurationConverterBase
	{
		// Token: 0x060003E1 RID: 993 RVA: 0x0000AE17 File Offset: 0x00009017
		public override object ConvertFrom(ITypeDescriptorContext ctx, CultureInfo ci, object data)
		{
			return ((string)data).Trim();
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0000AE24 File Offset: 0x00009024
		public override object ConvertTo(ITypeDescriptorContext ctx, CultureInfo ci, object value, Type type)
		{
			if (value == null)
			{
				return "";
			}
			if (!(value is string))
			{
				throw new ArgumentException("value");
			}
			return ((string)value).Trim();
		}
	}
}
