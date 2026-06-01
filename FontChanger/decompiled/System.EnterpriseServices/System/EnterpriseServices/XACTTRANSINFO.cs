using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x02000056 RID: 86
	[ComVisible(false)]
	public struct XACTTRANSINFO
	{
		// Token: 0x040000B0 RID: 176
		public int grfRMSupported;

		// Token: 0x040000B1 RID: 177
		public int grfRMSupportedRetaining;

		// Token: 0x040000B2 RID: 178
		public int grfTCSupported;

		// Token: 0x040000B3 RID: 179
		public int grfTCSupportedRetaining;

		// Token: 0x040000B4 RID: 180
		public int isoFlags;

		// Token: 0x040000B5 RID: 181
		public int isoLevel;

		// Token: 0x040000B6 RID: 182
		public BOID uow;
	}
}
