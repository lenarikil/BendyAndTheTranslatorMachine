using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000023 RID: 35
	[CallbackIdentity(1008)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RegisterActivationCodeResponse_t
	{
		// Token: 0x04000009 RID: 9
		public const int k_iCallback = 1008;

		// Token: 0x0400000A RID: 10
		public ERegisterActivationCodeResult m_eResult;

		// Token: 0x0400000B RID: 11
		public uint m_unPackageRegistered;
	}
}
