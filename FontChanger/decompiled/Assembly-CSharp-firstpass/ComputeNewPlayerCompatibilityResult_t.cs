using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000044 RID: 68
	[CallbackIdentity(211)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct ComputeNewPlayerCompatibilityResult_t
	{
		// Token: 0x0400007D RID: 125
		public const int k_iCallback = 211;

		// Token: 0x0400007E RID: 126
		public EResult m_eResult;

		// Token: 0x0400007F RID: 127
		public int m_cPlayersThatDontLikeCandidate;

		// Token: 0x04000080 RID: 128
		public int m_cPlayersThatCandidateDoesntLike;

		// Token: 0x04000081 RID: 129
		public int m_cClanPlayersThatDontLikeCandidate;

		// Token: 0x04000082 RID: 130
		public CSteamID m_SteamIDCandidate;
	}
}
