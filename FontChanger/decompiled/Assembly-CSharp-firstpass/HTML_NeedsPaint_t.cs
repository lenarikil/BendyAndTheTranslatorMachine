using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000049 RID: 73
	[CallbackIdentity(4502)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_NeedsPaint_t
	{
		// Token: 0x0400008D RID: 141
		public const int k_iCallback = 4502;

		// Token: 0x0400008E RID: 142
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x0400008F RID: 143
		public IntPtr pBGRA;

		// Token: 0x04000090 RID: 144
		public uint unWide;

		// Token: 0x04000091 RID: 145
		public uint unTall;

		// Token: 0x04000092 RID: 146
		public uint unUpdateX;

		// Token: 0x04000093 RID: 147
		public uint unUpdateY;

		// Token: 0x04000094 RID: 148
		public uint unUpdateWide;

		// Token: 0x04000095 RID: 149
		public uint unUpdateTall;

		// Token: 0x04000096 RID: 150
		public uint unScrollX;

		// Token: 0x04000097 RID: 151
		public uint unScrollY;

		// Token: 0x04000098 RID: 152
		public float flPageScale;

		// Token: 0x04000099 RID: 153
		public uint unPageSerial;
	}
}
