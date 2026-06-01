using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200011B RID: 283
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct ControllerAnalogActionData_t
	{
		// Token: 0x040006DA RID: 1754
		public EControllerSourceMode eMode;

		// Token: 0x040006DB RID: 1755
		public float x;

		// Token: 0x040006DC RID: 1756
		public float y;

		// Token: 0x040006DD RID: 1757
		public byte bActive;
	}
}
