using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x0200018A RID: 394
	public struct FORMATETC
	{
		// Token: 0x04000700 RID: 1792
		[MarshalAs(UnmanagedType.U2)]
		public short cfFormat;

		// Token: 0x04000701 RID: 1793
		[MarshalAs(UnmanagedType.U4)]
		public DVASPECT dwAspect;

		// Token: 0x04000702 RID: 1794
		public int lindex;

		// Token: 0x04000703 RID: 1795
		public IntPtr ptd;

		// Token: 0x04000704 RID: 1796
		[MarshalAs(UnmanagedType.U4)]
		public TYMED tymed;
	}
}
