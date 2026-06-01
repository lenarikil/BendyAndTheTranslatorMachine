using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000087 RID: 135
	[CallbackIdentity(1307)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageFileShareResult_t
	{
		// Token: 0x0400016A RID: 362
		public const int k_iCallback = 1307;

		// Token: 0x0400016B RID: 363
		public EResult m_eResult;

		// Token: 0x0400016C RID: 364
		public UGCHandle_t m_hFile;

		// Token: 0x0400016D RID: 365
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string m_rgchFilename;
	}
}
