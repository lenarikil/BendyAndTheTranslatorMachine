using System;

namespace Steamworks
{
	// Token: 0x02000138 RID: 312
	public static class GameServer
	{
		// Token: 0x060006E0 RID: 1760 RVA: 0x00008EE4 File Offset: 0x000070E4
		public static bool Init(uint unIP, ushort usSteamPort, ushort usGamePort, ushort usQueryPort, EServerMode eServerMode, string pchVersionString)
		{
			InteropHelp.TestIfPlatformSupported();
			bool flag;
			using (InteropHelp.UTF8StringHandle utf8StringHandle = new InteropHelp.UTF8StringHandle(pchVersionString))
			{
				flag = NativeMethods.SteamGameServer_Init(unIP, usSteamPort, usGamePort, usQueryPort, eServerMode, utf8StringHandle);
			}
			return flag;
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00008F28 File Offset: 0x00007128
		public static void Shutdown()
		{
			InteropHelp.TestIfPlatformSupported();
			NativeMethods.SteamGameServer_Shutdown();
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00008F34 File Offset: 0x00007134
		public static void RunCallbacks()
		{
			InteropHelp.TestIfPlatformSupported();
			NativeMethods.SteamGameServer_RunCallbacks();
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00008F40 File Offset: 0x00007140
		public static void ReleaseCurrentThreadMemory()
		{
			InteropHelp.TestIfPlatformSupported();
			NativeMethods.SteamGameServer_ReleaseCurrentThreadMemory();
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00008F4C File Offset: 0x0000714C
		public static bool BSecure()
		{
			InteropHelp.TestIfPlatformSupported();
			return NativeMethods.SteamGameServer_BSecure();
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00008F58 File Offset: 0x00007158
		public static CSteamID GetSteamID()
		{
			InteropHelp.TestIfPlatformSupported();
			return (CSteamID)NativeMethods.SteamGameServer_GetSteamID();
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00008F69 File Offset: 0x00007169
		public static HSteamPipe GetHSteamPipe()
		{
			InteropHelp.TestIfPlatformSupported();
			return (HSteamPipe)NativeMethods.SteamGameServer_GetHSteamPipe();
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00008F7A File Offset: 0x0000717A
		public static HSteamUser GetHSteamUser()
		{
			InteropHelp.TestIfPlatformSupported();
			return (HSteamUser)NativeMethods.SteamGameServer_GetHSteamUser();
		}
	}
}
