using System;

namespace System.CodeDom
{
	// Token: 0x02000300 RID: 768
	[Serializable]
	public class CodeCommentStatement : CodeStatement
	{
		// Token: 0x0600188E RID: 6286 RVA: 0x0005F0D5 File Offset: 0x0005D2D5
		public CodeCommentStatement()
		{
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x0005F6DD File Offset: 0x0005D8DD
		public CodeCommentStatement(CodeComment comment)
		{
			this.Comment = comment;
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x0005F6EC File Offset: 0x0005D8EC
		public CodeCommentStatement(string text)
		{
			this.Comment = new CodeComment(text);
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x0005F700 File Offset: 0x0005D900
		public CodeCommentStatement(string text, bool docComment)
		{
			this.Comment = new CodeComment(text, docComment);
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06001892 RID: 6290 RVA: 0x0005F715 File Offset: 0x0005D915
		// (set) Token: 0x06001893 RID: 6291 RVA: 0x0005F71D File Offset: 0x0005D91D
		public CodeComment Comment { get; set; }
	}
}
