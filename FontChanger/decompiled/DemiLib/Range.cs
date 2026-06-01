using System;
using UnityEngine;

namespace DG.DemiLib
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public struct Range
	{
		// Token: 0x06000019 RID: 25 RVA: 0x00002629 File Offset: 0x00000829
		public Range(float min, float max)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002639 File Offset: 0x00000839
		public float RandomWithin()
		{
			return Random.Range(this.min, this.max);
		}

		// Token: 0x0400001B RID: 27
		public float min;

		// Token: 0x0400001C RID: 28
		public float max;
	}
}
