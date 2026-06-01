using System;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics.Eventing.Reader
{
	// Token: 0x020003AA RID: 938
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class EventLogStatus
	{
		// Token: 0x06001BE0 RID: 7136 RVA: 0x0000235B File Offset: 0x0000055B
		internal EventLogStatus()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06001BE1 RID: 7137 RVA: 0x0005A05A File Offset: 0x0005825A
		public string LogName
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06001BE2 RID: 7138 RVA: 0x0005A830 File Offset: 0x00058A30
		public int StatusCode
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}
	}
}
