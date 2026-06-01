using System;
using System.Collections.Generic;
using System.Linq;

namespace TMPro
{
	// Token: 0x02000286 RID: 646
	[Serializable]
	public class KerningTable
	{
		// Token: 0x06001BE3 RID: 7139 RVA: 0x0009BF9B File Offset: 0x0009A19B
		public KerningTable()
		{
			this.kerningPairs = new List<KerningPair>();
		}

		// Token: 0x06001BE4 RID: 7140 RVA: 0x0009BFB0 File Offset: 0x0009A1B0
		public void AddKerningPair()
		{
			if (this.kerningPairs.Count == 0)
			{
				this.kerningPairs.Add(new KerningPair(0, 0, 0f));
				return;
			}
			int ascII_Left = this.kerningPairs.Last<KerningPair>().AscII_Left;
			int ascII_Right = this.kerningPairs.Last<KerningPair>().AscII_Right;
			float xadvanceOffset = this.kerningPairs.Last<KerningPair>().XadvanceOffset;
			this.kerningPairs.Add(new KerningPair(ascII_Left, ascII_Right, xadvanceOffset));
		}

		// Token: 0x06001BE5 RID: 7141 RVA: 0x0009C028 File Offset: 0x0009A228
		public int AddKerningPair(int left, int right, float offset)
		{
			if (this.kerningPairs.FindIndex((KerningPair item) => item.AscII_Left == left && item.AscII_Right == right) == -1)
			{
				this.kerningPairs.Add(new KerningPair(left, right, offset));
				return 0;
			}
			return -1;
		}

		// Token: 0x06001BE6 RID: 7142 RVA: 0x0009C084 File Offset: 0x0009A284
		public void RemoveKerningPair(int left, int right)
		{
			int num = this.kerningPairs.FindIndex((KerningPair item) => item.AscII_Left == left && item.AscII_Right == right);
			if (num != -1)
			{
				this.kerningPairs.RemoveAt(num);
			}
		}

		// Token: 0x06001BE7 RID: 7143 RVA: 0x0009C0CD File Offset: 0x0009A2CD
		public void RemoveKerningPair(int index)
		{
			this.kerningPairs.RemoveAt(index);
		}

		// Token: 0x06001BE8 RID: 7144 RVA: 0x0009C0DC File Offset: 0x0009A2DC
		public void SortKerningPairs()
		{
			if (this.kerningPairs.Count > 0)
			{
				this.kerningPairs = (from s in this.kerningPairs
					orderby s.AscII_Left, s.AscII_Right
					select s).ToList<KerningPair>();
			}
		}

		// Token: 0x04001784 RID: 6020
		public List<KerningPair> kerningPairs;
	}
}
