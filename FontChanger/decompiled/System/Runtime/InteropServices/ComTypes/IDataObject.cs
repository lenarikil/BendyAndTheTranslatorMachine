using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x0200018C RID: 396
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("0000010e-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IDataObject
	{
		// Token: 0x06000A75 RID: 2677
		[PreserveSig]
		int DAdvise([In] ref FORMATETC pFormatetc, ADVF advf, IAdviseSink adviseSink, out int connection);

		// Token: 0x06000A76 RID: 2678
		void DUnadvise(int connection);

		// Token: 0x06000A77 RID: 2679
		[PreserveSig]
		int EnumDAdvise(out IEnumSTATDATA enumAdvise);

		// Token: 0x06000A78 RID: 2680
		IEnumFORMATETC EnumFormatEtc(DATADIR direction);

		// Token: 0x06000A79 RID: 2681
		[PreserveSig]
		int GetCanonicalFormatEtc([In] ref FORMATETC formatIn, out FORMATETC formatOut);

		// Token: 0x06000A7A RID: 2682
		void GetData([In] ref FORMATETC format, out STGMEDIUM medium);

		// Token: 0x06000A7B RID: 2683
		void GetDataHere([In] ref FORMATETC format, ref STGMEDIUM medium);

		// Token: 0x06000A7C RID: 2684
		[PreserveSig]
		int QueryGetData([In] ref FORMATETC format);

		// Token: 0x06000A7D RID: 2685
		void SetData([In] ref FORMATETC formatIn, [In] ref STGMEDIUM medium, [MarshalAs(UnmanagedType.Bool)] bool release);
	}
}
