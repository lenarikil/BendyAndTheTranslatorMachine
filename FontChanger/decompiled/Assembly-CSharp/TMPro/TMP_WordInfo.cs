using System;

namespace TMPro
{
	// Token: 0x0200028D RID: 653
	public struct TMP_WordInfo
	{
		// Token: 0x06001BEE RID: 7150 RVA: 0x0009C25C File Offset: 0x0009A45C
		public string GetWord()
		{
			string text = string.Empty;
			TMP_CharacterInfo[] characterInfo = this.textComponent.textInfo.characterInfo;
			for (int i = this.firstCharacterIndex; i < this.lastCharacterIndex + 1; i++)
			{
				text += characterInfo[i].character.ToString();
			}
			return text;
		}

		// Token: 0x040017C2 RID: 6082
		public TMP_Text textComponent;

		// Token: 0x040017C3 RID: 6083
		public int firstCharacterIndex;

		// Token: 0x040017C4 RID: 6084
		public int lastCharacterIndex;

		// Token: 0x040017C5 RID: 6085
		public int characterCount;
	}
}
