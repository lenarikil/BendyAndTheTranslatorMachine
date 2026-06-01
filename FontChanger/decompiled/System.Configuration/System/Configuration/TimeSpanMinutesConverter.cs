using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Configuration
{
	// Token: 0x0200006E RID: 110
	public class TimeSpanMinutesConverter : ConfigurationConverterBase
	{
		// Token: 0x060003BF RID: 959 RVA: 0x0000A9FD File Offset: 0x00008BFD
		public override object ConvertFrom(ITypeDescriptorContext ctx, CultureInfo ci, object data)
		{
			return TimeSpan.FromMinutes((double)long.Parse((string)data));
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0000AA18 File Offset: 0x00008C18
		public override object ConvertTo(ITypeDescriptorContext ctx, CultureInfo ci, object value, Type type)
		{
			if (value.GetType() != typeof(TimeSpan))
			{
				throw new ArgumentException();
			}
			return ((long)((TimeSpan)value).TotalMinutes).ToString();
		}
	}
}
