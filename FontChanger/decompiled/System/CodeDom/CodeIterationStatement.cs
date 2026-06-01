using System;

namespace System.CodeDom
{
	// Token: 0x02000313 RID: 787
	[Serializable]
	public class CodeIterationStatement : CodeStatement
	{
		// Token: 0x060018FF RID: 6399 RVA: 0x0005FD3D File Offset: 0x0005DF3D
		public CodeIterationStatement()
		{
		}

		// Token: 0x06001900 RID: 6400 RVA: 0x0005FD50 File Offset: 0x0005DF50
		public CodeIterationStatement(CodeStatement initStatement, CodeExpression testExpression, CodeStatement incrementStatement, params CodeStatement[] statements)
		{
			this.InitStatement = initStatement;
			this.TestExpression = testExpression;
			this.IncrementStatement = incrementStatement;
			this.Statements.AddRange(statements);
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06001901 RID: 6401 RVA: 0x0005FD85 File Offset: 0x0005DF85
		// (set) Token: 0x06001902 RID: 6402 RVA: 0x0005FD8D File Offset: 0x0005DF8D
		public CodeStatement InitStatement { get; set; }

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06001903 RID: 6403 RVA: 0x0005FD96 File Offset: 0x0005DF96
		// (set) Token: 0x06001904 RID: 6404 RVA: 0x0005FD9E File Offset: 0x0005DF9E
		public CodeExpression TestExpression { get; set; }

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001905 RID: 6405 RVA: 0x0005FDA7 File Offset: 0x0005DFA7
		// (set) Token: 0x06001906 RID: 6406 RVA: 0x0005FDAF File Offset: 0x0005DFAF
		public CodeStatement IncrementStatement { get; set; }

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06001907 RID: 6407 RVA: 0x0005FDB8 File Offset: 0x0005DFB8
		public CodeStatementCollection Statements { get; } = new CodeStatementCollection();
	}
}
