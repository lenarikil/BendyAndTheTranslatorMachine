using System;

namespace System.CodeDom
{
	// Token: 0x02000331 RID: 817
	[Serializable]
	public class CodeTryCatchFinallyStatement : CodeStatement
	{
		// Token: 0x060019E5 RID: 6629 RVA: 0x00060E98 File Offset: 0x0005F098
		public CodeTryCatchFinallyStatement()
		{
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x00060EC4 File Offset: 0x0005F0C4
		public CodeTryCatchFinallyStatement(CodeStatement[] tryStatements, CodeCatchClause[] catchClauses)
		{
			this.TryStatements.AddRange(tryStatements);
			this.CatchClauses.AddRange(catchClauses);
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x00060F10 File Offset: 0x0005F110
		public CodeTryCatchFinallyStatement(CodeStatement[] tryStatements, CodeCatchClause[] catchClauses, CodeStatement[] finallyStatements)
		{
			this.TryStatements.AddRange(tryStatements);
			this.CatchClauses.AddRange(catchClauses);
			this.FinallyStatements.AddRange(finallyStatements);
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x060019E8 RID: 6632 RVA: 0x00060F68 File Offset: 0x0005F168
		public CodeStatementCollection TryStatements { get; } = new CodeStatementCollection();

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x060019E9 RID: 6633 RVA: 0x00060F70 File Offset: 0x0005F170
		public CodeCatchClauseCollection CatchClauses { get; } = new CodeCatchClauseCollection();

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x060019EA RID: 6634 RVA: 0x00060F78 File Offset: 0x0005F178
		public CodeStatementCollection FinallyStatements { get; } = new CodeStatementCollection();
	}
}
