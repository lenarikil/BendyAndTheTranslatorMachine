using System;

namespace TMPro
{
	// Token: 0x02000285 RID: 645
	[Serializable]
	public class KerningPair
	{
		// Token: 0x06001BE2 RID: 7138 RVA: 0x0009BF7E File Offset: 0x0009A17E
		public KerningPair(int left, int right, float offset)
		{
			this.AscII_Left = left;
			this.AscII_Right = right;
			this.XadvanceOffset = offset;
		}

		// Token: 0x04001781 RID: 6017
		public int AscII_Left;

		// Token: 0x04001782 RID: 6018
		public int AscII_Right;

		// Token: 0x04001783 RID: 6019
		public float XadvanceOffset;
	}
}
