using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x02000033 RID: 51
	[AttributeUsage(AttributeTargets.Class)]
	[ComVisible(false)]
	public sealed class LoadBalancingSupportedAttribute : Attribute
	{
		// Token: 0x0600009B RID: 155 RVA: 0x000023BC File Offset: 0x000005BC
		public LoadBalancingSupportedAttribute()
			: this(true)
		{
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000023C5 File Offset: 0x000005C5
		public LoadBalancingSupportedAttribute(bool val)
		{
			this.val = val;
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600009D RID: 157 RVA: 0x000023D4 File Offset: 0x000005D4
		public bool Value
		{
			get
			{
				return this.val;
			}
		}

		// Token: 0x0400006D RID: 109
		private bool val;
	}
}
