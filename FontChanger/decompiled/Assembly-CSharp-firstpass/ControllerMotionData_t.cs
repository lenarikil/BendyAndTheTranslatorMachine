using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200011D RID: 285
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct ControllerMotionData_t
	{
		// Token: 0x040006E0 RID: 1760
		public float rotQuatX;

		// Token: 0x040006E1 RID: 1761
		public float rotQuatY;

		// Token: 0x040006E2 RID: 1762
		public float rotQuatZ;

		// Token: 0x040006E3 RID: 1763
		public float rotQuatW;

		// Token: 0x040006E4 RID: 1764
		public float posAccelX;

		// Token: 0x040006E5 RID: 1765
		public float posAccelY;

		// Token: 0x040006E6 RID: 1766
		public float posAccelZ;

		// Token: 0x040006E7 RID: 1767
		public float rotVelX;

		// Token: 0x040006E8 RID: 1768
		public float rotVelY;

		// Token: 0x040006E9 RID: 1769
		public float rotVelZ;
	}
}
