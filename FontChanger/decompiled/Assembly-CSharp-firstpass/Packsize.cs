using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000135 RID: 309
	public static class Packsize
	{
		// Token: 0x060006D5 RID: 1749 RVA: 0x00008E24 File Offset: 0x00007024
		public static bool Test()
		{
			int num = Marshal.SizeOf(typeof(Packsize.ValvePackingSentinel_t));
			int num2 = Marshal.SizeOf(typeof(RemoteStorageEnumerateUserSubscribedFilesResult_t));
			return num == 32 && num2 == 616;
		}

		// Token: 0x04000757 RID: 1879
		public const int value = 8;

		// Token: 0x02000184 RID: 388
		[StructLayout(LayoutKind.Sequential, Pack = 8)]
		private struct ValvePackingSentinel_t
		{
			// Token: 0x040007C4 RID: 1988
			private uint m_u32;

			// Token: 0x040007C5 RID: 1989
			private ulong m_u64;

			// Token: 0x040007C6 RID: 1990
			private ushort m_u16;

			// Token: 0x040007C7 RID: 1991
			private double m_d;
		}
	}
}
