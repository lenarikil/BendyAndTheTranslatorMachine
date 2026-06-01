using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000C9 RID: 201
	[CallbackIdentity(705)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct CheckFileSignature_t
	{
		// Token: 0x0400026C RID: 620
		public const int k_iCallback = 705;

		// Token: 0x0400026D RID: 621
		public ECheckFileSignature m_eCheckFileSignature;
	}
}
