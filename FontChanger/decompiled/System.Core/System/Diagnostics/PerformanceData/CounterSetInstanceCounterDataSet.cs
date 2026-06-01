using System;
using System.Security;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics.PerformanceData
{
	// Token: 0x02000392 RID: 914
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class CounterSetInstanceCounterDataSet : IDisposable
	{
		// Token: 0x06001B4C RID: 6988 RVA: 0x0000235B File Offset: 0x0000055B
		internal CounterSetInstanceCounterDataSet()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x0005A05A File Offset: 0x0005825A
		public CounterData get_Item(int counterId)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x170004CE RID: 1230
		public CounterData this[string counterName]
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x06001B4F RID: 6991 RVA: 0x0000235B File Offset: 0x0000055B
		[SecurityCritical]
		public void Dispose()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
