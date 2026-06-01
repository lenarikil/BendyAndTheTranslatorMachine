using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x0200018B RID: 395
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("0000010F-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IAdviseSink
	{
		// Token: 0x06000A70 RID: 2672
		[PreserveSig]
		void OnClose();

		// Token: 0x06000A71 RID: 2673
		[PreserveSig]
		void OnDataChange([In] ref FORMATETC format, [In] ref STGMEDIUM stgmedium);

		// Token: 0x06000A72 RID: 2674
		[PreserveSig]
		void OnRename(IMoniker moniker);

		// Token: 0x06000A73 RID: 2675
		[PreserveSig]
		void OnSave();

		// Token: 0x06000A74 RID: 2676
		[PreserveSig]
		void OnViewChange(int aspect, int index);
	}
}
