using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000C6 RID: 198
	[CallbackIdentity(702)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct LowBatteryPower_t
	{
		// Token: 0x04000265 RID: 613
		public const int k_iCallback = 702;

		// Token: 0x04000266 RID: 614
		public byte m_nMinutesBatteryLeft;
	}
}
