using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000184 RID: 388
	[AttributeUsage(AttributeTargets.Parameter)]
	public sealed class DefaultParameterValueAttribute : Attribute
	{
		// Token: 0x06000A65 RID: 2661 RVA: 0x0002D4D9 File Offset: 0x0002B6D9
		public DefaultParameterValueAttribute(object value)
		{
			this.value = value;
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x0002D4E8 File Offset: 0x0002B6E8
		public object Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x040006E7 RID: 1767
		private object value;
	}
}
