using System;

namespace Steamworks
{
	// Token: 0x0200001E RID: 30
	public static class SteamVideo
	{
		// Token: 0x06000332 RID: 818 RVA: 0x00007FA9 File Offset: 0x000061A9
		public static void GetVideoURL(AppId_t unVideoAppID)
		{
			InteropHelp.TestIfAvailableClient();
			NativeMethods.ISteamVideo_GetVideoURL(unVideoAppID);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00007FB6 File Offset: 0x000061B6
		public static bool IsBroadcasting(out int pnNumViewers)
		{
			InteropHelp.TestIfAvailableClient();
			return NativeMethods.ISteamVideo_IsBroadcasting(out pnNumViewers);
		}
	}
}
