using System;

namespace System.CodeDom
{
	// Token: 0x0200032B RID: 811
	[Serializable]
	public class CodeSnippetStatement : CodeStatement
	{
		// Token: 0x060019C5 RID: 6597 RVA: 0x0005F0D5 File Offset: 0x0005D2D5
		public CodeSnippetStatement()
		{
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x00060D16 File Offset: 0x0005EF16
		public CodeSnippetStatement(string value)
		{
			this.Value = value;
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x060019C7 RID: 6599 RVA: 0x00060D25 File Offset: 0x0005EF25
		// (set) Token: 0x060019C8 RID: 6600 RVA: 0x00060D36 File Offset: 0x0005EF36
		public string Value
		{
			get
			{
				return this._value ?? string.Empty;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x04000DD9 RID: 3545
		private string _value;
	}
}
