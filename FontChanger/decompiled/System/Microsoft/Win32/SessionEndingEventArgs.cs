using System;
using System.Security.Permissions;

namespace Microsoft.Win32
{
	// Token: 0x02000125 RID: 293
	[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	public class SessionEndingEventArgs : EventArgs
	{
		// Token: 0x060006D1 RID: 1745 RVA: 0x000136C2 File Offset: 0x000118C2
		public SessionEndingEventArgs(SessionEndReasons reason)
		{
			this.myreason = reason;
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x000136D1 File Offset: 0x000118D1
		public SessionEndReasons Reason
		{
			get
			{
				return this.myreason;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x000136D9 File Offset: 0x000118D9
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x000136E1 File Offset: 0x000118E1
		public bool Cancel
		{
			get
			{
				return this.mycancel;
			}
			set
			{
				this.mycancel = value;
			}
		}

		// Token: 0x040004D6 RID: 1238
		private SessionEndReasons myreason;

		// Token: 0x040004D7 RID: 1239
		private bool mycancel;
	}
}
