using System;
using UnityEngine;

namespace DG.DemiLib
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	public struct IntRange
	{
		// Token: 0x06000017 RID: 23 RVA: 0x00002603 File Offset: 0x00000803
		public IntRange(int min, int max)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002613 File Offset: 0x00000813
		public float RandomWithin()
		{
			return (float)Random.Range(this.min, this.max + 1);
		}

		// Token: 0x04000019 RID: 25
		public int min;

		// Token: 0x0400001A RID: 26
		public int max;
	}
}
