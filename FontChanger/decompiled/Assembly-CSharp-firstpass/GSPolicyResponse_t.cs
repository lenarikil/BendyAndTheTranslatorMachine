using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200003F RID: 63
	[CallbackIdentity(115)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct GSPolicyResponse_t
	{
		// Token: 0x04000067 RID: 103
		public const int k_iCallback = 115;

		// Token: 0x04000068 RID: 104
		public byte m_bSecure;
	}
}
