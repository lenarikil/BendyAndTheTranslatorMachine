using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000CD RID: 205
	[CallbackIdentity(4611)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct GetVideoURLResult_t
	{
		// Token: 0x04000274 RID: 628
		public const int k_iCallback = 4611;

		// Token: 0x04000275 RID: 629
		public EResult m_eResult;

		// Token: 0x04000276 RID: 630
		public AppId_t m_unVideoAppID;

		// Token: 0x04000277 RID: 631
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string m_rgchURL;
	}
}
