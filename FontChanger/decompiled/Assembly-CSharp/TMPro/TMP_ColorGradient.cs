using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000296 RID: 662
	[Serializable]
	public class TMP_ColorGradient : ScriptableObject
	{
		// Token: 0x06001BFB RID: 7163 RVA: 0x0009D280 File Offset: 0x0009B480
		public TMP_ColorGradient()
		{
			Color white = Color.white;
			this.topLeft = white;
			this.topRight = white;
			this.bottomLeft = white;
			this.bottomRight = white;
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x0009D2B5 File Offset: 0x0009B4B5
		public TMP_ColorGradient(Color color)
		{
			this.topLeft = color;
			this.topRight = color;
			this.bottomLeft = color;
			this.bottomRight = color;
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x0009D2D9 File Offset: 0x0009B4D9
		public TMP_ColorGradient(Color color0, Color color1, Color color2, Color color3)
		{
			this.topLeft = color0;
			this.topRight = color1;
			this.bottomLeft = color2;
			this.bottomRight = color3;
		}

		// Token: 0x0400183E RID: 6206
		public Color topLeft;

		// Token: 0x0400183F RID: 6207
		public Color topRight;

		// Token: 0x04001840 RID: 6208
		public Color bottomLeft;

		// Token: 0x04001841 RID: 6209
		public Color bottomRight;
	}
}
