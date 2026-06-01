using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x02000034 RID: 52
	[AttributeUsage(AttributeTargets.Class)]
	[ComVisible(false)]
	public sealed class MustRunInClientContextAttribute : Attribute
	{
		// Token: 0x0600009E RID: 158 RVA: 0x000023DC File Offset: 0x000005DC
		public MustRunInClientContextAttribute()
			: this(true)
		{
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000023E5 File Offset: 0x000005E5
		public MustRunInClientContextAttribute(bool val)
		{
			this.val = val;
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x000023F4 File Offset: 0x000005F4
		public bool Value
		{
			get
			{
				return this.val;
			}
		}

		// Token: 0x0400006E RID: 110
		private bool val;
	}
}
