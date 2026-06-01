using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x02000022 RID: 34
	[Guid("72380d55-8d2b-43a3-8513-2b6ef31434e9")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IProcessInitControl
	{
		// Token: 0x06000074 RID: 116
		void ResetInitializerTimeout(int dwSecondsRemaining);
	}
}
