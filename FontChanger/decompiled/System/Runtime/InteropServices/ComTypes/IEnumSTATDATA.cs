using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x0200018E RID: 398
	[Guid("00000103-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IEnumSTATDATA
	{
		// Token: 0x06000A82 RID: 2690
		void Clone(out IEnumSTATDATA newEnum);

		// Token: 0x06000A83 RID: 2691
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray)] [Out] STATDATA[] rgelt, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] pceltFetched);

		// Token: 0x06000A84 RID: 2692
		[PreserveSig]
		int Reset();

		// Token: 0x06000A85 RID: 2693
		[PreserveSig]
		int Skip(int celt);
	}
}
