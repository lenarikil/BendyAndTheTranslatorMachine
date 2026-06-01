using System;

namespace ProBuilder2.Common
{
	// Token: 0x02000054 RID: 84
	public class pb_Tuple<T1, T2, T3>
	{
		// Token: 0x06000276 RID: 630 RVA: 0x0001F3CB File Offset: 0x0001D7CB
		public pb_Tuple()
		{
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0001F3D3 File Offset: 0x0001D7D3
		public pb_Tuple(T1 item1, T2 item2, T3 item3)
		{
			this.Item1 = item1;
			this.Item2 = item2;
			this.Item3 = item3;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0001F3F0 File Offset: 0x0001D7F0
		public override string ToString()
		{
			return string.Format("{0}, {1}, {2}", this.Item1.ToString(), this.Item2.ToString(), this.Item3.ToString());
		}

		// Token: 0x040001C2 RID: 450
		public T1 Item1;

		// Token: 0x040001C3 RID: 451
		public T2 Item2;

		// Token: 0x040001C4 RID: 452
		public T3 Item3;
	}
}
