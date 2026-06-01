using System;

namespace System.CodeDom
{
	// Token: 0x0200032A RID: 810
	[Serializable]
	public class CodeSnippetExpression : CodeExpression
	{
		// Token: 0x060019C1 RID: 6593 RVA: 0x0005EE88 File Offset: 0x0005D088
		public CodeSnippetExpression()
		{
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x00060CED File Offset: 0x0005EEED
		public CodeSnippetExpression(string value)
		{
			this.Value = value;
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x060019C3 RID: 6595 RVA: 0x00060CFC File Offset: 0x0005EEFC
		// (set) Token: 0x060019C4 RID: 6596 RVA: 0x00060D0D File Offset: 0x0005EF0D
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

		// Token: 0x04000DD8 RID: 3544
		private string _value;
	}
}
