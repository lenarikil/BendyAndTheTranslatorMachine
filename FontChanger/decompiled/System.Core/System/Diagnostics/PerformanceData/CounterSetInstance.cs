using System;
using System.Security;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics.PerformanceData
{
	// Token: 0x02000391 RID: 913
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class CounterSetInstance : IDisposable
	{
		// Token: 0x06001B49 RID: 6985 RVA: 0x0000235B File Offset: 0x0000055B
		internal CounterSetInstance()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06001B4A RID: 6986 RVA: 0x0005A05A File Offset: 0x0005825A
		public CounterSetInstanceCounterDataSet Counters
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x0000235B File Offset: 0x0000055B
		[SecurityCritical]
		public void Dispose()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
