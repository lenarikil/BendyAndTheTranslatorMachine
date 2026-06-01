using System;
using System.Collections.Generic;

namespace TMPro
{
	// Token: 0x020002A3 RID: 675
	internal static class TMP_ListPool<T>
	{
		// Token: 0x06001CFF RID: 7423 RVA: 0x000A287D File Offset: 0x000A0A7D
		public static List<T> Get()
		{
			return TMP_ListPool<T>.s_ListPool.Get();
		}

		// Token: 0x06001D00 RID: 7424 RVA: 0x000A2889 File Offset: 0x000A0A89
		public static void Release(List<T> toRelease)
		{
			TMP_ListPool<T>.s_ListPool.Release(toRelease);
		}

		// Token: 0x040018C4 RID: 6340
		private static readonly TMP_ObjectPool<List<T>> s_ListPool = new TMP_ObjectPool<List<T>>(null, delegate(List<T> l)
		{
			l.Clear();
		});
	}
}
