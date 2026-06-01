using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000291 RID: 657
	public struct WordWrapState
	{
		// Token: 0x040017CD RID: 6093
		public int previous_WordBreak;

		// Token: 0x040017CE RID: 6094
		public int total_CharacterCount;

		// Token: 0x040017CF RID: 6095
		public int visible_CharacterCount;

		// Token: 0x040017D0 RID: 6096
		public int visible_SpriteCount;

		// Token: 0x040017D1 RID: 6097
		public int visible_LinkCount;

		// Token: 0x040017D2 RID: 6098
		public int firstCharacterIndex;

		// Token: 0x040017D3 RID: 6099
		public int firstVisibleCharacterIndex;

		// Token: 0x040017D4 RID: 6100
		public int lastCharacterIndex;

		// Token: 0x040017D5 RID: 6101
		public int lastVisibleCharIndex;

		// Token: 0x040017D6 RID: 6102
		public int lineNumber;

		// Token: 0x040017D7 RID: 6103
		public float maxCapHeight;

		// Token: 0x040017D8 RID: 6104
		public float maxAscender;

		// Token: 0x040017D9 RID: 6105
		public float maxDescender;

		// Token: 0x040017DA RID: 6106
		public float maxLineAscender;

		// Token: 0x040017DB RID: 6107
		public float maxLineDescender;

		// Token: 0x040017DC RID: 6108
		public float previousLineAscender;

		// Token: 0x040017DD RID: 6109
		public float xAdvance;

		// Token: 0x040017DE RID: 6110
		public float preferredWidth;

		// Token: 0x040017DF RID: 6111
		public float preferredHeight;

		// Token: 0x040017E0 RID: 6112
		public float previousLineScale;

		// Token: 0x040017E1 RID: 6113
		public int wordCount;

		// Token: 0x040017E2 RID: 6114
		public FontStyles fontStyle;

		// Token: 0x040017E3 RID: 6115
		public float fontScale;

		// Token: 0x040017E4 RID: 6116
		public float fontScaleMultiplier;

		// Token: 0x040017E5 RID: 6117
		public float currentFontSize;

		// Token: 0x040017E6 RID: 6118
		public float baselineOffset;

		// Token: 0x040017E7 RID: 6119
		public float lineOffset;

		// Token: 0x040017E8 RID: 6120
		public TMP_TextInfo textInfo;

		// Token: 0x040017E9 RID: 6121
		public TMP_LineInfo lineInfo;

		// Token: 0x040017EA RID: 6122
		public Color32 vertexColor;

		// Token: 0x040017EB RID: 6123
		public TMP_XmlTagStack<Color32> colorStack;

		// Token: 0x040017EC RID: 6124
		public TMP_XmlTagStack<float> sizeStack;

		// Token: 0x040017ED RID: 6125
		public TMP_XmlTagStack<int> fontWeightStack;

		// Token: 0x040017EE RID: 6126
		public TMP_XmlTagStack<int> styleStack;

		// Token: 0x040017EF RID: 6127
		public TMP_XmlTagStack<int> actionStack;

		// Token: 0x040017F0 RID: 6128
		public TMP_XmlTagStack<MaterialReference> materialReferenceStack;

		// Token: 0x040017F1 RID: 6129
		public TMP_FontAsset currentFontAsset;

		// Token: 0x040017F2 RID: 6130
		public TMP_SpriteAsset currentSpriteAsset;

		// Token: 0x040017F3 RID: 6131
		public Material currentMaterial;

		// Token: 0x040017F4 RID: 6132
		public int currentMaterialIndex;

		// Token: 0x040017F5 RID: 6133
		public Extents meshExtents;

		// Token: 0x040017F6 RID: 6134
		public bool tagNoParsing;
	}
}
