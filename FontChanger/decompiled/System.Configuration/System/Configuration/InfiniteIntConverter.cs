using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Configuration
{
	// Token: 0x02000045 RID: 69
	public sealed class InfiniteIntConverter : ConfigurationConverterBase
	{
		// Token: 0x0600024E RID: 590 RVA: 0x00007A6D File Offset: 0x00005C6D
		public override object ConvertFrom(ITypeDescriptorContext ctx, CultureInfo ci, object data)
		{
			if ((string)data == "Infinite")
			{
				return int.MaxValue;
			}
			return Convert.ToInt32((string)data, 10);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00007A9E File Offset: 0x00005C9E
		public override object ConvertTo(ITypeDescriptorContext ctx, CultureInfo ci, object value, Type type)
		{
			if (value.GetType() != typeof(int))
			{
				throw new ArgumentException();
			}
			if ((int)value == 2147483647)
			{
				return "Infinite";
			}
			return value.ToString();
		}
	}
}
