using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000288 RID: 648
	public struct TMP_CharacterInfo
	{
		// Token: 0x0400178D RID: 6029
		public char character;

		// Token: 0x0400178E RID: 6030
		public short index;

		// Token: 0x0400178F RID: 6031
		public TMP_TextElementType elementType;

		// Token: 0x04001790 RID: 6032
		public TMP_TextElement textElement;

		// Token: 0x04001791 RID: 6033
		public TMP_FontAsset fontAsset;

		// Token: 0x04001792 RID: 6034
		public TMP_SpriteAsset spriteAsset;

		// Token: 0x04001793 RID: 6035
		public int spriteIndex;

		// Token: 0x04001794 RID: 6036
		public Material material;

		// Token: 0x04001795 RID: 6037
		public int materialReferenceIndex;

		// Token: 0x04001796 RID: 6038
		public bool isUsingAlternateTypeface;

		// Token: 0x04001797 RID: 6039
		public float pointSize;

		// Token: 0x04001798 RID: 6040
		public short lineNumber;

		// Token: 0x04001799 RID: 6041
		public short pageNumber;

		// Token: 0x0400179A RID: 6042
		public int vertexIndex;

		// Token: 0x0400179B RID: 6043
		public TMP_Vertex vertex_TL;

		// Token: 0x0400179C RID: 6044
		public TMP_Vertex vertex_BL;

		// Token: 0x0400179D RID: 6045
		public TMP_Vertex vertex_TR;

		// Token: 0x0400179E RID: 6046
		public TMP_Vertex vertex_BR;

		// Token: 0x0400179F RID: 6047
		public Vector3 topLeft;

		// Token: 0x040017A0 RID: 6048
		public Vector3 bottomLeft;

		// Token: 0x040017A1 RID: 6049
		public Vector3 topRight;

		// Token: 0x040017A2 RID: 6050
		public Vector3 bottomRight;

		// Token: 0x040017A3 RID: 6051
		public float origin;

		// Token: 0x040017A4 RID: 6052
		public float ascender;

		// Token: 0x040017A5 RID: 6053
		public float baseLine;

		// Token: 0x040017A6 RID: 6054
		public float descender;

		// Token: 0x040017A7 RID: 6055
		public float xAdvance;

		// Token: 0x040017A8 RID: 6056
		public float aspectRatio;

		// Token: 0x040017A9 RID: 6057
		public float scale;

		// Token: 0x040017AA RID: 6058
		public Color32 color;

		// Token: 0x040017AB RID: 6059
		public FontStyles style;

		// Token: 0x040017AC RID: 6060
		public bool isVisible;
	}
}
