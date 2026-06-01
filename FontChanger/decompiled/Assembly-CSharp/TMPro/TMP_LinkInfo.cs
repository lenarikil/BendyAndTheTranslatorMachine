using System;

namespace TMPro
{
	// Token: 0x0200028C RID: 652
	public struct TMP_LinkInfo
	{
		// Token: 0x06001BEB RID: 7147 RVA: 0x0009C190 File Offset: 0x0009A390
		internal void SetLinkID(char[] text, int startIndex, int length)
		{
			if (this.linkID == null || this.linkID.Length < length)
			{
				this.linkID = new char[length];
			}
			for (int i = 0; i < length; i++)
			{
				this.linkID[i] = text[startIndex + i];
			}
		}

		// Token: 0x06001BEC RID: 7148 RVA: 0x0009C1D8 File Offset: 0x0009A3D8
		public string GetLinkText()
		{
			string text = string.Empty;
			TMP_TextInfo textInfo = this.textComponent.textInfo;
			for (int i = this.linkTextfirstCharacterIndex; i < this.linkTextfirstCharacterIndex + this.linkTextLength; i++)
			{
				text += textInfo.characterInfo[i].character.ToString();
			}
			return text;
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x0009C232 File Offset: 0x0009A432
		public string GetLinkID()
		{
			if (this.textComponent == null)
			{
				return string.Empty;
			}
			return new string(this.linkID, 0, this.linkIdLength);
		}

		// Token: 0x040017BB RID: 6075
		public TMP_Text textComponent;

		// Token: 0x040017BC RID: 6076
		public int hashCode;

		// Token: 0x040017BD RID: 6077
		public int linkIdFirstCharacterIndex;

		// Token: 0x040017BE RID: 6078
		public int linkIdLength;

		// Token: 0x040017BF RID: 6079
		public int linkTextfirstCharacterIndex;

		// Token: 0x040017C0 RID: 6080
		public int linkTextLength;

		// Token: 0x040017C1 RID: 6081
		internal char[] linkID;
	}
}
