using System;

namespace ProBuilder2.Common
{
	// Token: 0x02000055 RID: 85
	public class pb_Tuple<T1, T2, T3, T4>
	{
		// Token: 0x06000279 RID: 633 RVA: 0x0001F42F File Offset: 0x0001D82F
		public pb_Tuple()
		{
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0001F437 File Offset: 0x0001D837
		public pb_Tuple(T1 item1, T2 item2, T3 item3, T4 item4)
		{
			this.Item1 = item1;
			this.Item2 = item2;
			this.Item3 = item3;
			this.Item4 = item4;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0001F45C File Offset: 0x0001D85C
		public override string ToString()
		{
			return string.Format("{0}, {1}, {2}, {3}", new object[]
			{
				this.Item1.ToString(),
				this.Item2.ToString(),
				this.Item3.ToString(),
				this.Item4.ToString()
			});
		}

		// Token: 0x040001C5 RID: 453
		public T1 Item1;

		// Token: 0x040001C6 RID: 454
		public T2 Item2;

		// Token: 0x040001C7 RID: 455
		public T3 Item3;

		// Token: 0x040001C8 RID: 456
		public T4 Item4;
	}
}
