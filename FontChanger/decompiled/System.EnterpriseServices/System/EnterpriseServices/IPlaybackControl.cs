using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x02000021 RID: 33
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("51372AFD-CAE7-11CF-BE81-00AA00A2FA25")]
	[ComImport]
	public interface IPlaybackControl
	{
		// Token: 0x06000072 RID: 114
		void FinalClientRetry();

		// Token: 0x06000073 RID: 115
		void FinalServerRetry();
	}
}
