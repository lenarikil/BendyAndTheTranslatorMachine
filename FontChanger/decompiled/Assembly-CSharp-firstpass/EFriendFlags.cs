using System;

namespace Steamworks
{
	// Token: 0x020000D7 RID: 215
	[Flags]
	public enum EFriendFlags
	{
		// Token: 0x04000407 RID: 1031
		k_EFriendFlagNone = 0,
		// Token: 0x04000408 RID: 1032
		k_EFriendFlagBlocked = 1,
		// Token: 0x04000409 RID: 1033
		k_EFriendFlagFriendshipRequested = 2,
		// Token: 0x0400040A RID: 1034
		k_EFriendFlagImmediate = 4,
		// Token: 0x0400040B RID: 1035
		k_EFriendFlagClanMember = 8,
		// Token: 0x0400040C RID: 1036
		k_EFriendFlagOnGameServer = 16,
		// Token: 0x0400040D RID: 1037
		k_EFriendFlagRequestingFriendship = 128,
		// Token: 0x0400040E RID: 1038
		k_EFriendFlagRequestingInfo = 256,
		// Token: 0x0400040F RID: 1039
		k_EFriendFlagIgnored = 512,
		// Token: 0x04000410 RID: 1040
		k_EFriendFlagIgnoredFriend = 1024,
		// Token: 0x04000411 RID: 1041
		k_EFriendFlagChatMember = 4096,
		// Token: 0x04000412 RID: 1042
		k_EFriendFlagAll = 65535
	}
}
