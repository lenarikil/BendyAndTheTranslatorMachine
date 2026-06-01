using System;

namespace Steamworks
{
	// Token: 0x020000D8 RID: 216
	public enum EUserRestriction
	{
		// Token: 0x04000414 RID: 1044
		k_nUserRestrictionNone,
		// Token: 0x04000415 RID: 1045
		k_nUserRestrictionUnknown,
		// Token: 0x04000416 RID: 1046
		k_nUserRestrictionAnyChat,
		// Token: 0x04000417 RID: 1047
		k_nUserRestrictionVoiceChat = 4,
		// Token: 0x04000418 RID: 1048
		k_nUserRestrictionGroupChat = 8,
		// Token: 0x04000419 RID: 1049
		k_nUserRestrictionRating = 16,
		// Token: 0x0400041A RID: 1050
		k_nUserRestrictionGameInvites = 32,
		// Token: 0x0400041B RID: 1051
		k_nUserRestrictionTrading = 64
	}
}
