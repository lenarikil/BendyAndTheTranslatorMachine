using System;
using UnityEngine;

namespace Parabox.CSG
{
	// Token: 0x0200001B RID: 27
	internal struct CSG_Vertex
	{
		// Token: 0x060000B9 RID: 185 RVA: 0x0000DF3B File Offset: 0x0000C33B
		public CSG_Vertex(Vector3 position, Vector3 normal, Vector2 uv, Color color)
		{
			this.position = position;
			this.normal = normal;
			this.uv = uv;
			this.color = color;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000DF5A File Offset: 0x0000C35A
		public void Flip()
		{
			this.normal *= -1f;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000DF74 File Offset: 0x0000C374
		public static CSG_Vertex Interpolate(CSG_Vertex a, CSG_Vertex b, float t)
		{
			return new CSG_Vertex
			{
				position = Vector3.Lerp(a.position, b.position, t),
				normal = Vector3.Lerp(a.normal, b.normal, t),
				uv = Vector2.Lerp(a.uv, b.uv, t),
				color = (a.color + b.color) / 2f
			};
		}

		// Token: 0x04000038 RID: 56
		public Vector3 position;

		// Token: 0x04000039 RID: 57
		public Color color;

		// Token: 0x0400003A RID: 58
		public Vector3 normal;

		// Token: 0x0400003B RID: 59
		public Vector2 uv;
	}
}
