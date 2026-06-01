using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x0200018D RID: 397
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("00000103-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IEnumFORMATETC
	{
		// Token: 0x06000A7E RID: 2686
		void Clone(out IEnumFORMATETC newEnum);

		// Token: 0x06000A7F RID: 2687
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray)] [Out] FORMATETC[] rgelt, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] pceltFetched);

		// Token: 0x06000A80 RID: 2688
		[PreserveSig]
		int Reset();

		// Token: 0x06000A81 RID: 2689
		[PreserveSig]
		int Skip(int celt);
	}
}
