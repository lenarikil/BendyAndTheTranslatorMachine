using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200011C RID: 284
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct ControllerDigitalActionData_t
	{
		// Token: 0x040006DE RID: 1758
		public byte bState;

		// Token: 0x040006DF RID: 1759
		public byte bActive;
	}
}
