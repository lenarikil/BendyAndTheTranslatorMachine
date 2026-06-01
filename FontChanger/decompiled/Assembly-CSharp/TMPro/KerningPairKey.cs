using System;

namespace TMPro
{
	// Token: 0x02000284 RID: 644
	public struct KerningPairKey
	{
		// Token: 0x06001BE1 RID: 7137 RVA: 0x0009BF62 File Offset: 0x0009A162
		public KerningPairKey(int ascii_left, int ascii_right)
		{
			this.ascii_Left = ascii_left;
			this.ascii_Right = ascii_right;
			this.key = (ascii_right << 16) + ascii_left;
		}

		// Token: 0x0400177E RID: 6014
		public int ascii_Left;

		// Token: 0x0400177F RID: 6015
		public int ascii_Right;

		// Token: 0x04001780 RID: 6016
		public int key;
	}
}
