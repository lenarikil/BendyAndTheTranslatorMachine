using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000022 RID: 34
	[CallbackIdentity(1005)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct DlcInstalled_t
	{
		// Token: 0x04000007 RID: 7
		public const int k_iCallback = 1005;

		// Token: 0x04000008 RID: 8
		public AppId_t m_nAppID;
	}
}
