using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200012B RID: 299
	[StructLayout(LayoutKind.Sequential)]
	internal class CCallbackBaseVTable
	{
		// Token: 0x04000739 RID: 1849
		private const CallingConvention cc = CallingConvention.Cdecl;

		// Token: 0x0400073A RID: 1850
		[NonSerialized]
		[MarshalAs(UnmanagedType.FunctionPtr)]
		public CCallbackBaseVTable.RunCBDel m_RunCallback;

		// Token: 0x0400073B RID: 1851
		[NonSerialized]
		[MarshalAs(UnmanagedType.FunctionPtr)]
		public CCallbackBaseVTable.RunCRDel m_RunCallResult;

		// Token: 0x0400073C RID: 1852
		[NonSerialized]
		[MarshalAs(UnmanagedType.FunctionPtr)]
		public CCallbackBaseVTable.GetCallbackSizeBytesDel m_GetCallbackSizeBytes;

		// Token: 0x02000165 RID: 357
		// (Invoke) Token: 0x060008BE RID: 2238
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate void RunCBDel(IntPtr thisptr, IntPtr pvParam);

		// Token: 0x02000166 RID: 358
		// (Invoke) Token: 0x060008C2 RID: 2242
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate void RunCRDel(IntPtr thisptr, IntPtr pvParam, [MarshalAs(UnmanagedType.I1)] bool bIOFailure, ulong hSteamAPICall);

		// Token: 0x02000167 RID: 359
		// (Invoke) Token: 0x060008C6 RID: 2246
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate int GetCallbackSizeBytesDel(IntPtr thisptr);
	}
}
