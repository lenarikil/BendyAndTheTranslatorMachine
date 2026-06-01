using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000029 RID: 41
	[CallbackIdentity(332)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct GameServerChangeRequested_t
	{
		// Token: 0x0400001C RID: 28
		public const int k_iCallback = 332;

		// Token: 0x0400001D RID: 29
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string m_rgchServer;

		// Token: 0x0400001E RID: 30
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string m_rgchPassword;
	}
}
