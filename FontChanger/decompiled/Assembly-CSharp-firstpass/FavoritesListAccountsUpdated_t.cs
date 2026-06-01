using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200006F RID: 111
	[CallbackIdentity(516)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct FavoritesListAccountsUpdated_t
	{
		// Token: 0x04000136 RID: 310
		public const int k_iCallback = 516;

		// Token: 0x04000137 RID: 311
		public EResult m_eResult;
	}
}
