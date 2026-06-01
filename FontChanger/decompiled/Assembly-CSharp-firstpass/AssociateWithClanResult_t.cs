using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000043 RID: 67
	[CallbackIdentity(210)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct AssociateWithClanResult_t
	{
		// Token: 0x0400007B RID: 123
		public const int k_iCallback = 210;

		// Token: 0x0400007C RID: 124
		public EResult m_eResult;
	}
}
