using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x02000013 RID: 19
	[ComVisible(false)]
	public struct BOID
	{
		// Token: 0x04000046 RID: 70
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public byte[] rgb;
	}
}
