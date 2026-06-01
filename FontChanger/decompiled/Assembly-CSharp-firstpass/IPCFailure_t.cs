using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000B1 RID: 177
	[CallbackIdentity(117)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct IPCFailure_t
	{
		// Token: 0x04000222 RID: 546
		public const int k_iCallback = 117;

		// Token: 0x04000223 RID: 547
		public byte m_eFailureType;
	}
}
