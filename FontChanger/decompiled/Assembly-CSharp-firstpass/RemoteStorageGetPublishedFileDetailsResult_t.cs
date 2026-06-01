using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000090 RID: 144
	[CallbackIdentity(1318)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageGetPublishedFileDetailsResult_t
	{
		// Token: 0x04000191 RID: 401
		public const int k_iCallback = 1318;

		// Token: 0x04000192 RID: 402
		public EResult m_eResult;

		// Token: 0x04000193 RID: 403
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x04000194 RID: 404
		public AppId_t m_nCreatorAppID;

		// Token: 0x04000195 RID: 405
		public AppId_t m_nConsumerAppID;

		// Token: 0x04000196 RID: 406
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 129)]
		public string m_rgchTitle;

		// Token: 0x04000197 RID: 407
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 8000)]
		public string m_rgchDescription;

		// Token: 0x04000198 RID: 408
		public UGCHandle_t m_hFile;

		// Token: 0x04000199 RID: 409
		public UGCHandle_t m_hPreviewFile;

		// Token: 0x0400019A RID: 410
		public ulong m_ulSteamIDOwner;

		// Token: 0x0400019B RID: 411
		public uint m_rtimeCreated;

		// Token: 0x0400019C RID: 412
		public uint m_rtimeUpdated;

		// Token: 0x0400019D RID: 413
		public ERemoteStoragePublishedFileVisibility m_eVisibility;

		// Token: 0x0400019E RID: 414
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bBanned;

		// Token: 0x0400019F RID: 415
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 1025)]
		public string m_rgchTags;

		// Token: 0x040001A0 RID: 416
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bTagsTruncated;

		// Token: 0x040001A1 RID: 417
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string m_pchFileName;

		// Token: 0x040001A2 RID: 418
		public int m_nFileSize;

		// Token: 0x040001A3 RID: 419
		public int m_nPreviewFileSize;

		// Token: 0x040001A4 RID: 420
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string m_rgchURL;

		// Token: 0x040001A5 RID: 421
		public EWorkshopFileType m_eFileType;

		// Token: 0x040001A6 RID: 422
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bAcceptedForUse;
	}
}
