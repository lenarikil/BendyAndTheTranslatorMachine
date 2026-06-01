using System;

namespace Steamworks
{
	// Token: 0x02000137 RID: 311
	public static class SteamAPI
	{
		// Token: 0x060006D6 RID: 1750 RVA: 0x00008E5F File Offset: 0x0000705F
		public static bool InitSafe()
		{
			return SteamAPI.Init();
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00008E66 File Offset: 0x00007066
		public static bool Init()
		{
			InteropHelp.TestIfPlatformSupported();
			return NativeMethods.SteamAPI_Init();
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00008E72 File Offset: 0x00007072
		public static void Shutdown()
		{
			InteropHelp.TestIfPlatformSupported();
			NativeMethods.SteamAPI_Shutdown();
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00008E7E File Offset: 0x0000707E
		public static bool RestartAppIfNecessary(AppId_t unOwnAppID)
		{
			InteropHelp.TestIfPlatformSupported();
			return NativeMethods.SteamAPI_RestartAppIfNecessary(unOwnAppID);
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00008E8B File Offset: 0x0000708B
		public static void ReleaseCurrentThreadMemory()
		{
			InteropHelp.TestIfPlatformSupported();
			NativeMethods.SteamAPI_ReleaseCurrentThreadMemory();
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00008E97 File Offset: 0x00007097
		public static void RunCallbacks()
		{
			InteropHelp.TestIfPlatformSupported();
			NativeMethods.SteamAPI_RunCallbacks();
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00008EA3 File Offset: 0x000070A3
		public static bool IsSteamRunning()
		{
			InteropHelp.TestIfPlatformSupported();
			return NativeMethods.SteamAPI_IsSteamRunning();
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00008EAF File Offset: 0x000070AF
		public static HSteamUser GetHSteamUserCurrent()
		{
			InteropHelp.TestIfPlatformSupported();
			return (HSteamUser)NativeMethods.Steam_GetHSteamUserCurrent();
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00008EC0 File Offset: 0x000070C0
		public static HSteamPipe GetHSteamPipe()
		{
			InteropHelp.TestIfPlatformSupported();
			return (HSteamPipe)NativeMethods.SteamAPI_GetHSteamPipe();
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00008ED1 File Offset: 0x000070D1
		public static HSteamUser GetHSteamUser()
		{
			InteropHelp.TestIfPlatformSupported();
			return (HSteamUser)NativeMethods.SteamAPI_GetHSteamUser();
		}
	}
}
