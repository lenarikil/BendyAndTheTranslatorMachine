using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000190 RID: 400
	public struct STGMEDIUM
	{
		// Token: 0x04000709 RID: 1801
		[MarshalAs(UnmanagedType.IUnknown)]
		public object pUnkForRelease;

		// Token: 0x0400070A RID: 1802
		public TYMED tymed;

		// Token: 0x0400070B RID: 1803
		public IntPtr unionmember;
	}
}
