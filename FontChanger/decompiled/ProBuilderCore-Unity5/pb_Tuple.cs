using System;

namespace ProBuilder2.Common
{
	// Token: 0x02000053 RID: 83
	public class pb_Tuple<T1, T2>
	{
		// Token: 0x06000273 RID: 627 RVA: 0x0001F37F File Offset: 0x0001D77F
		public pb_Tuple()
		{
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0001F387 File Offset: 0x0001D787
		public pb_Tuple(T1 item1, T2 item2)
		{
			this.Item1 = item1;
			this.Item2 = item2;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0001F39D File Offset: 0x0001D79D
		public override string ToString()
		{
			return string.Format("{0}, {1}", this.Item1.ToString(), this.Item2.ToString());
		}

		// Token: 0x040001C0 RID: 448
		public T1 Item1;

		// Token: 0x040001C1 RID: 449
		public T2 Item2;
	}
}
