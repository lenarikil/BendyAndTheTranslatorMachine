using System;

namespace Steamworks
{
	// Token: 0x020000E3 RID: 227
	[Flags]
	public enum EChatMemberStateChange
	{
		// Token: 0x0400047F RID: 1151
		k_EChatMemberStateChangeEntered = 1,
		// Token: 0x04000480 RID: 1152
		k_EChatMemberStateChangeLeft = 2,
		// Token: 0x04000481 RID: 1153
		k_EChatMemberStateChangeDisconnected = 4,
		// Token: 0x04000482 RID: 1154
		k_EChatMemberStateChangeKicked = 8,
		// Token: 0x04000483 RID: 1155
		k_EChatMemberStateChangeBanned = 16
	}
}
