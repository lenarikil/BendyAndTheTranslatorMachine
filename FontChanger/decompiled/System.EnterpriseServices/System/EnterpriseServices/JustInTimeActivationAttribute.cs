using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x02000032 RID: 50
	[AttributeUsage(AttributeTargets.Class)]
	[ComVisible(false)]
	public sealed class JustInTimeActivationAttribute : Attribute
	{
		// Token: 0x06000098 RID: 152 RVA: 0x0000239C File Offset: 0x0000059C
		public JustInTimeActivationAttribute()
			: this(true)
		{
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000023A5 File Offset: 0x000005A5
		public JustInTimeActivationAttribute(bool val)
		{
			this.val = val;
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000023B4 File Offset: 0x000005B4
		public bool Value
		{
			get
			{
				return this.val;
			}
		}

		// Token: 0x0400006C RID: 108
		private bool val;
	}
}
