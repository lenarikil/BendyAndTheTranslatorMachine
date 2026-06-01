using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000032 RID: 50
	[CallbackIdentity(341)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct DownloadClanActivityCountsResult_t
	{
		// Token: 0x0400003D RID: 61
		public const int k_iCallback = 341;

		// Token: 0x0400003E RID: 62
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bSuccess;
	}
}
