using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000123 RID: 291
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct SteamUGCDetails_t
	{
		// Token: 0x040006FF RID: 1791
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x04000700 RID: 1792
		public EResult m_eResult;

		// Token: 0x04000701 RID: 1793
		public EWorkshopFileType m_eFileType;

		// Token: 0x04000702 RID: 1794
		public AppId_t m_nCreatorAppID;

		// Token: 0x04000703 RID: 1795
		public AppId_t m_nConsumerAppID;

		// Token: 0x04000704 RID: 1796
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 129)]
		public string m_rgchTitle;

		// Token: 0x04000705 RID: 1797
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 8000)]
		public string m_rgchDescription;

		// Token: 0x04000706 RID: 1798
		public ulong m_ulSteamIDOwner;

		// Token: 0x04000707 RID: 1799
		public uint m_rtimeCreated;

		// Token: 0x04000708 RID: 1800
		public uint m_rtimeUpdated;

		// Token: 0x04000709 RID: 1801
		public uint m_rtimeAddedToUserList;

		// Token: 0x0400070A RID: 1802
		public ERemoteStoragePublishedFileVisibility m_eVisibility;

		// Token: 0x0400070B RID: 1803
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bBanned;

		// Token: 0x0400070C RID: 1804
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bAcceptedForUse;

		// Token: 0x0400070D RID: 1805
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bTagsTruncated;

		// Token: 0x0400070E RID: 1806
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 1025)]
		public string m_rgchTags;

		// Token: 0x0400070F RID: 1807
		public UGCHandle_t m_hFile;

		// Token: 0x04000710 RID: 1808
		public UGCHandle_t m_hPreviewFile;

		// Token: 0x04000711 RID: 1809
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string m_pchFileName;

		// Token: 0x04000712 RID: 1810
		public int m_nFileSize;

		// Token: 0x04000713 RID: 1811
		public int m_nPreviewFileSize;

		// Token: 0x04000714 RID: 1812
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string m_rgchURL;

		// Token: 0x04000715 RID: 1813
		public uint m_unVotesUp;

		// Token: 0x04000716 RID: 1814
		public uint m_unVotesDown;

		// Token: 0x04000717 RID: 1815
		public float m_flScore;

		// Token: 0x04000718 RID: 1816
		public uint m_unNumChildren;
	}
}
