using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Configuration
{
	// Token: 0x02000046 RID: 70
	public sealed class InfiniteTimeSpanConverter : ConfigurationConverterBase
	{
		// Token: 0x06000251 RID: 593 RVA: 0x00007AD6 File Offset: 0x00005CD6
		public override object ConvertFrom(ITypeDescriptorContext ctx, CultureInfo ci, object data)
		{
			if ((string)data == "Infinite")
			{
				return TimeSpan.MaxValue;
			}
			return TimeSpan.Parse((string)data);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00007B05 File Offset: 0x00005D05
		public override object ConvertTo(ITypeDescriptorContext ctx, CultureInfo ci, object value, Type type)
		{
			if (value.GetType() != typeof(TimeSpan))
			{
				throw new ArgumentException();
			}
			if ((TimeSpan)value == TimeSpan.MaxValue)
			{
				return "Infinite";
			}
			return value.ToString();
		}
	}
}
