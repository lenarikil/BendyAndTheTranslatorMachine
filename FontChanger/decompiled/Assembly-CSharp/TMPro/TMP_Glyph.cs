using System;

namespace TMPro
{
	// Token: 0x02000281 RID: 641
	[Serializable]
	public class TMP_Glyph : TMP_TextElement
	{
		// Token: 0x06001BDE RID: 7134 RVA: 0x0009BED4 File Offset: 0x0009A0D4
		public static TMP_Glyph Clone(TMP_Glyph source)
		{
			return new TMP_Glyph
			{
				id = source.id,
				x = source.x,
				y = source.y,
				width = source.width,
				height = source.height,
				xOffset = source.xOffset,
				yOffset = source.yOffset,
				xAdvance = source.xAdvance,
				scale = source.scale
			};
		}
	}
}
