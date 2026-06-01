using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200028F RID: 655
	public struct Extents
	{
		// Token: 0x06001BEF RID: 7151 RVA: 0x0009C2B1 File Offset: 0x0009A4B1
		public Extents(Vector2 min, Vector2 max)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x0009C2C4 File Offset: 0x0009A4C4
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"Min (",
				this.min.x.ToString("f2"),
				", ",
				this.min.y.ToString("f2"),
				")   Max (",
				this.max.x.ToString("f2"),
				", ",
				this.max.y.ToString("f2"),
				")"
			});
		}

		// Token: 0x040017C9 RID: 6089
		public Vector2 min;

		// Token: 0x040017CA RID: 6090
		public Vector2 max;
	}
}
