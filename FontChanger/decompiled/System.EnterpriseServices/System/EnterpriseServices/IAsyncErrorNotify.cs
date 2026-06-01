using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x0200001E RID: 30
	[Guid("FE6777FB-A674-4177-8F32-6D707E113484")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IAsyncErrorNotify
	{
		// Token: 0x0600006B RID: 107
		void OnError(int hresult);
	}
}
