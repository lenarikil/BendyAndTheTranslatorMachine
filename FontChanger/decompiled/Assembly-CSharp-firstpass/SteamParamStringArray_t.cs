using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000122 RID: 290
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct SteamParamStringArray_t
	{
		// Token: 0x040006FD RID: 1789
		public IntPtr m_ppStrings;

		// Token: 0x040006FE RID: 1790
		public int m_nNumStrings;
	}
}
