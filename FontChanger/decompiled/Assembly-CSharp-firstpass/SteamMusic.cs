using System;

namespace Steamworks
{
	// Token: 0x02000014 RID: 20
	public static class SteamMusic
	{
		// Token: 0x06000208 RID: 520 RVA: 0x00005AB2 File Offset: 0x00003CB2
		public static bool BIsEnabled()
		{
			InteropHelp.TestIfAvailableClient();
			return NativeMethods.ISteamMusic_BIsEnabled();
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00005ABE File Offset: 0x00003CBE
		public static bool BIsPlaying()
		{
			InteropHelp.TestIfAvailableClient();
			return NativeMethods.ISteamMusic_BIsPlaying();
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00005ACA File Offset: 0x00003CCA
		public static AudioPlayback_Status GetPlaybackStatus()
		{
			InteropHelp.TestIfAvailableClient();
			return NativeMethods.ISteamMusic_GetPlaybackStatus();
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00005AD6 File Offset: 0x00003CD6
		public static void Play()
		{
			InteropHelp.TestIfAvailableClient();
			NativeMethods.ISteamMusic_Play();
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00005AE2 File Offset: 0x00003CE2
		public static void Pause()
		{
			InteropHelp.TestIfAvailableClient();
			NativeMethods.ISteamMusic_Pause();
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00005AEE File Offset: 0x00003CEE
		public static void PlayPrevious()
		{
			InteropHelp.TestIfAvailableClient();
			NativeMethods.ISteamMusic_PlayPrevious();
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00005AFA File Offset: 0x00003CFA
		public static void PlayNext()
		{
			InteropHelp.TestIfAvailableClient();
			NativeMethods.ISteamMusic_PlayNext();
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00005B06 File Offset: 0x00003D06
		public static void SetVolume(float flVolume)
		{
			InteropHelp.TestIfAvailableClient();
			NativeMethods.ISteamMusic_SetVolume(flVolume);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00005B13 File Offset: 0x00003D13
		public static float GetVolume()
		{
			InteropHelp.TestIfAvailableClient();
			return NativeMethods.ISteamMusic_GetVolume();
		}
	}
}
