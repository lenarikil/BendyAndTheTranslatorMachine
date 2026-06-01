using System;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x0200028E RID: 654
	[ComVisible(false)]
	public sealed class SemaphoreAccessRule : AccessRule
	{
		// Token: 0x060014AE RID: 5294 RVA: 0x000543CE File Offset: 0x000525CE
		public SemaphoreAccessRule(IdentityReference identity, SemaphoreRights eventRights, AccessControlType type)
			: base(identity, (int)eventRights, false, InheritanceFlags.None, PropagationFlags.None, type)
		{
		}

		// Token: 0x060014AF RID: 5295 RVA: 0x000543DC File Offset: 0x000525DC
		public SemaphoreAccessRule(string identity, SemaphoreRights eventRights, AccessControlType type)
			: this(new NTAccount(identity), eventRights, type)
		{
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x060014B0 RID: 5296 RVA: 0x000543EC File Offset: 0x000525EC
		public SemaphoreRights SemaphoreRights
		{
			get
			{
				return (SemaphoreRights)base.AccessMask;
			}
		}
	}
}
