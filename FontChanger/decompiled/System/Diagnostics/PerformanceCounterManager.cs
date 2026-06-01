using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x02000275 RID: 629
	[Obsolete("use PerformanceCounter")]
	[MonoTODO("not implemented")]
	[Guid("82840be1-d273-11d2-b94a-00600893b17a")]
	[ComVisible(true)]
	[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
	public sealed class PerformanceCounterManager : ICollectData
	{
		// Token: 0x06001414 RID: 5140 RVA: 0x0000219B File Offset: 0x0000039B
		[Obsolete("use PerformanceCounter")]
		public PerformanceCounterManager()
		{
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x0000829A File Offset: 0x0000649A
		void ICollectData.CloseData()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x0000829A File Offset: 0x0000649A
		void ICollectData.CollectData(int callIdx, IntPtr valueNamePtr, IntPtr dataPtr, int totalBytes, out IntPtr res)
		{
			throw new NotImplementedException();
		}
	}
}
