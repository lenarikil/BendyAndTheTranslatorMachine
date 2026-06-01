using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics
{
	// Token: 0x02000268 RID: 616
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("73386977-D6FD-11D2-BED5-00C04F79E3AE")]
	[ComImport]
	public interface ICollectData
	{
		// Token: 0x0600136A RID: 4970
		void CloseData();

		// Token: 0x0600136B RID: 4971
		[return: MarshalAs(UnmanagedType.I4)]
		void CollectData([MarshalAs(UnmanagedType.I4)] [In] int id, [MarshalAs(UnmanagedType.SysInt)] [In] IntPtr valueName, [MarshalAs(UnmanagedType.SysInt)] [In] IntPtr data, [MarshalAs(UnmanagedType.I4)] [In] int totalBytes, [MarshalAs(UnmanagedType.SysInt)] out IntPtr res);
	}
}
