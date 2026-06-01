using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000071 RID: 113
	[CallbackIdentity(4002)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct VolumeHasChanged_t
	{
		// Token: 0x04000139 RID: 313
		public const int k_iCallback = 4002;

		// Token: 0x0400013A RID: 314
		public float m_flNewVolume;
	}
}
