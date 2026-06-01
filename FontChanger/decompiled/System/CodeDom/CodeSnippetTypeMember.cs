using System;

namespace System.CodeDom
{
	// Token: 0x0200032C RID: 812
	[Serializable]
	public class CodeSnippetTypeMember : CodeTypeMember
	{
		// Token: 0x060019C9 RID: 6601 RVA: 0x0005FE51 File Offset: 0x0005E051
		public CodeSnippetTypeMember()
		{
		}

		// Token: 0x060019CA RID: 6602 RVA: 0x00060D3F File Offset: 0x0005EF3F
		public CodeSnippetTypeMember(string text)
		{
			this.Text = text;
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x060019CB RID: 6603 RVA: 0x00060D4E File Offset: 0x0005EF4E
		// (set) Token: 0x060019CC RID: 6604 RVA: 0x00060D5F File Offset: 0x0005EF5F
		public string Text
		{
			get
			{
				return this._text ?? string.Empty;
			}
			set
			{
				this._text = value;
			}
		}

		// Token: 0x04000DDA RID: 3546
		private string _text;
	}
}
