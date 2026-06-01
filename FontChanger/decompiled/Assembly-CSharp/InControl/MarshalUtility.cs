using System;
using System.Runtime.InteropServices;

namespace InControl
{
	// Token: 0x020003CC RID: 972
	public static class MarshalUtility
	{
		// Token: 0x060024C2 RID: 9410 RVA: 0x000DB6DF File Offset: 0x000D98DF
		public static void Copy(IntPtr source, uint[] destination, int length)
		{
			Utility.ArrayExpand<int>(ref MarshalUtility.buffer, length);
			Marshal.Copy(source, MarshalUtility.buffer, 0, length);
			Buffer.BlockCopy(MarshalUtility.buffer, 0, destination, 0, 4 * length);
		}

		// Token: 0x04001E90 RID: 7824
		private static int[] buffer = new int[32];
	}
}
