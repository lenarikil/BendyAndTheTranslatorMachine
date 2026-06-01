using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200028A RID: 650
	[Serializable]
	public struct VertexGradient
	{
		// Token: 0x06001BE9 RID: 7145 RVA: 0x0009C150 File Offset: 0x0009A350
		public VertexGradient(Color color)
		{
			this.topLeft = color;
			this.topRight = color;
			this.bottomLeft = color;
			this.bottomRight = color;
		}

		// Token: 0x06001BEA RID: 7146 RVA: 0x0009C16E File Offset: 0x0009A36E
		public VertexGradient(Color color0, Color color1, Color color2, Color color3)
		{
			this.topLeft = color0;
			this.topRight = color1;
			this.bottomLeft = color2;
			this.bottomRight = color3;
		}

		// Token: 0x040017B2 RID: 6066
		public Color topLeft;

		// Token: 0x040017B3 RID: 6067
		public Color topRight;

		// Token: 0x040017B4 RID: 6068
		public Color bottomLeft;

		// Token: 0x040017B5 RID: 6069
		public Color bottomRight;
	}
}
