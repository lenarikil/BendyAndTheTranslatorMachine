using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000290 RID: 656
	[Serializable]
	public struct Mesh_Extents
	{
		// Token: 0x06001BF1 RID: 7153 RVA: 0x0009C365 File Offset: 0x0009A565
		public Mesh_Extents(Vector2 min, Vector2 max)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x0009C378 File Offset: 0x0009A578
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

		// Token: 0x040017CB RID: 6091
		public Vector2 min;

		// Token: 0x040017CC RID: 6092
		public Vector2 max;
	}
}
