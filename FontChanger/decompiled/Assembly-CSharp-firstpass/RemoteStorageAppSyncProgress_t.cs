using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000085 RID: 133
	[CallbackIdentity(1303)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageAppSyncProgress_t
	{
		// Token: 0x04000161 RID: 353
		public const int k_iCallback = 1303;

		// Token: 0x04000162 RID: 354
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string m_rgchCurrentFile;

		// Token: 0x04000163 RID: 355
		public AppId_t m_nAppID;

		// Token: 0x04000164 RID: 356
		public uint m_uBytesTransferredThisChunk;

		// Token: 0x04000165 RID: 357
		public double m_dAppPercentComplete;

		// Token: 0x04000166 RID: 358
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bUploading;
	}
}
