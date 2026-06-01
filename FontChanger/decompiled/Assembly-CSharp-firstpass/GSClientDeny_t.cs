using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200003C RID: 60
	[CallbackIdentity(202)]
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	public struct GSClientDeny_t
	{
		// Token: 0x0400005C RID: 92
		public const int k_iCallback = 202;

		// Token: 0x0400005D RID: 93
		public CSteamID m_SteamID;

		// Token: 0x0400005E RID: 94
		public EDenyReason m_eDenyReason;

		// Token: 0x0400005F RID: 95
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string m_rgchOptionalText;
	}
}
