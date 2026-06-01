using System;

namespace Steamworks
{
	// Token: 0x020000DA RID: 218
	[Flags]
	public enum EPersonaChange
	{
		// Token: 0x04000421 RID: 1057
		k_EPersonaChangeName = 1,
		// Token: 0x04000422 RID: 1058
		k_EPersonaChangeStatus = 2,
		// Token: 0x04000423 RID: 1059
		k_EPersonaChangeComeOnline = 4,
		// Token: 0x04000424 RID: 1060
		k_EPersonaChangeGoneOffline = 8,
		// Token: 0x04000425 RID: 1061
		k_EPersonaChangeGamePlayed = 16,
		// Token: 0x04000426 RID: 1062
		k_EPersonaChangeGameServer = 32,
		// Token: 0x04000427 RID: 1063
		k_EPersonaChangeAvatar = 64,
		// Token: 0x04000428 RID: 1064
		k_EPersonaChangeJoinedSource = 128,
		// Token: 0x04000429 RID: 1065
		k_EPersonaChangeLeftSource = 256,
		// Token: 0x0400042A RID: 1066
		k_EPersonaChangeRelationshipChanged = 512,
		// Token: 0x0400042B RID: 1067
		k_EPersonaChangeNameFirstSet = 1024,
		// Token: 0x0400042C RID: 1068
		k_EPersonaChangeFacebookInfo = 2048,
		// Token: 0x0400042D RID: 1069
		k_EPersonaChangeNickname = 4096,
		// Token: 0x0400042E RID: 1070
		k_EPersonaChangeSteamLevel = 8192
	}
}
