using System;

namespace Steamworks
{
	// Token: 0x02000115 RID: 277
	public enum EBroadcastUploadResult
	{
		// Token: 0x04000672 RID: 1650
		k_EBroadcastUploadResultNone,
		// Token: 0x04000673 RID: 1651
		k_EBroadcastUploadResultOK,
		// Token: 0x04000674 RID: 1652
		k_EBroadcastUploadResultInitFailed,
		// Token: 0x04000675 RID: 1653
		k_EBroadcastUploadResultFrameFailed,
		// Token: 0x04000676 RID: 1654
		k_EBroadcastUploadResultTimeout,
		// Token: 0x04000677 RID: 1655
		k_EBroadcastUploadResultBandwidthExceeded,
		// Token: 0x04000678 RID: 1656
		k_EBroadcastUploadResultLowFPS,
		// Token: 0x04000679 RID: 1657
		k_EBroadcastUploadResultMissingKeyFrames,
		// Token: 0x0400067A RID: 1658
		k_EBroadcastUploadResultNoConnection,
		// Token: 0x0400067B RID: 1659
		k_EBroadcastUploadResultRelayFailed,
		// Token: 0x0400067C RID: 1660
		k_EBroadcastUploadResultSettingsChanged,
		// Token: 0x0400067D RID: 1661
		k_EBroadcastUploadResultMissingAudio,
		// Token: 0x0400067E RID: 1662
		k_EBroadcastUploadResultTooFarBehind,
		// Token: 0x0400067F RID: 1663
		k_EBroadcastUploadResultTranscodeBehind
	}
}
