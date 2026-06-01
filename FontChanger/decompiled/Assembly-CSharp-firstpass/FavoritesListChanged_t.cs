using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000065 RID: 101
	[CallbackIdentity(502)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct FavoritesListChanged_t
	{
		// Token: 0x04000109 RID: 265
		public const int k_iCallback = 502;

		// Token: 0x0400010A RID: 266
		public uint m_nIP;

		// Token: 0x0400010B RID: 267
		public uint m_nQueryPort;

		// Token: 0x0400010C RID: 268
		public uint m_nConnPort;

		// Token: 0x0400010D RID: 269
		public uint m_nAppID;

		// Token: 0x0400010E RID: 270
		public uint m_nFlags;

		// Token: 0x0400010F RID: 271
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bAdd;

		// Token: 0x04000110 RID: 272
		public AccountID_t m_unAccountId;
	}
}
