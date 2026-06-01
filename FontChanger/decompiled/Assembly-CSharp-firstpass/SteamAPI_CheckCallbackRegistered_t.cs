using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200013F RID: 319
	// (Invoke) Token: 0x06000726 RID: 1830
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	public delegate void SteamAPI_CheckCallbackRegistered_t(int iCallbackNum);
}
