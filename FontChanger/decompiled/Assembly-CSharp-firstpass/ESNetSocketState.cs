using System;

namespace Steamworks
{
	// Token: 0x020000E7 RID: 231
	public enum ESNetSocketState
	{
		// Token: 0x04000496 RID: 1174
		k_ESNetSocketStateInvalid,
		// Token: 0x04000497 RID: 1175
		k_ESNetSocketStateConnected,
		// Token: 0x04000498 RID: 1176
		k_ESNetSocketStateInitiated = 10,
		// Token: 0x04000499 RID: 1177
		k_ESNetSocketStateLocalCandidatesFound,
		// Token: 0x0400049A RID: 1178
		k_ESNetSocketStateReceivedRemoteCandidates,
		// Token: 0x0400049B RID: 1179
		k_ESNetSocketStateChallengeHandshake = 15,
		// Token: 0x0400049C RID: 1180
		k_ESNetSocketStateDisconnecting = 21,
		// Token: 0x0400049D RID: 1181
		k_ESNetSocketStateLocalDisconnect,
		// Token: 0x0400049E RID: 1182
		k_ESNetSocketStateTimeoutDuringConnect,
		// Token: 0x0400049F RID: 1183
		k_ESNetSocketStateRemoteEndDisconnected,
		// Token: 0x040004A0 RID: 1184
		k_ESNetSocketStateConnectionBroken
	}
}
