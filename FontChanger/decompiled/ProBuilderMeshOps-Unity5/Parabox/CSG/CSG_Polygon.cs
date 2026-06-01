using System;
using System.Collections.Generic;

namespace Parabox.CSG
{
	// Token: 0x0200001A RID: 26
	internal class CSG_Polygon
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x0000DE78 File Offset: 0x0000C278
		public CSG_Polygon(List<CSG_Vertex> list)
		{
			this.vertices = list;
			this.plane = new CSG_Plane(list[0].position, list[1].position, list[2].position);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000DECC File Offset: 0x0000C2CC
		public void Flip()
		{
			this.vertices.Reverse();
			for (int i = 0; i < this.vertices.Count; i++)
			{
				this.vertices[i].Flip();
			}
			this.plane.Flip();
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000DF1F File Offset: 0x0000C31F
		public override string ToString()
		{
			return "N: " + this.plane.normal;
		}

		// Token: 0x04000036 RID: 54
		public List<CSG_Vertex> vertices;

		// Token: 0x04000037 RID: 55
		public CSG_Plane plane;
	}
}
