using System;

namespace System.CodeDom
{
	// Token: 0x020002FC RID: 764
	[Serializable]
	public class CodeCatchClause
	{
		// Token: 0x06001869 RID: 6249 RVA: 0x0000219B File Offset: 0x0000039B
		public CodeCatchClause()
		{
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x0005F4C0 File Offset: 0x0005D6C0
		public CodeCatchClause(string localName)
		{
			this._localName = localName;
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x0005F4CF File Offset: 0x0005D6CF
		public CodeCatchClause(string localName, CodeTypeReference catchExceptionType)
		{
			this._localName = localName;
			this._catchExceptionType = catchExceptionType;
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x0005F4E5 File Offset: 0x0005D6E5
		public CodeCatchClause(string localName, CodeTypeReference catchExceptionType, params CodeStatement[] statements)
		{
			this._localName = localName;
			this._catchExceptionType = catchExceptionType;
			this.Statements.AddRange(statements);
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x0600186D RID: 6253 RVA: 0x0005F507 File Offset: 0x0005D707
		// (set) Token: 0x0600186E RID: 6254 RVA: 0x0005F518 File Offset: 0x0005D718
		public string LocalName
		{
			get
			{
				return this._localName ?? string.Empty;
			}
			set
			{
				this._localName = value;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x0600186F RID: 6255 RVA: 0x0005F524 File Offset: 0x0005D724
		// (set) Token: 0x06001870 RID: 6256 RVA: 0x0005F553 File Offset: 0x0005D753
		public CodeTypeReference CatchExceptionType
		{
			get
			{
				CodeTypeReference codeTypeReference;
				if ((codeTypeReference = this._catchExceptionType) == null)
				{
					codeTypeReference = (this._catchExceptionType = new CodeTypeReference(typeof(Exception)));
				}
				return codeTypeReference;
			}
			set
			{
				this._catchExceptionType = value;
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06001871 RID: 6257 RVA: 0x0005F55C File Offset: 0x0005D75C
		public CodeStatementCollection Statements
		{
			get
			{
				CodeStatementCollection codeStatementCollection;
				if ((codeStatementCollection = this._statements) == null)
				{
					codeStatementCollection = (this._statements = new CodeStatementCollection());
				}
				return codeStatementCollection;
			}
		}

		// Token: 0x04000D6D RID: 3437
		private CodeStatementCollection _statements;

		// Token: 0x04000D6E RID: 3438
		private CodeTypeReference _catchExceptionType;

		// Token: 0x04000D6F RID: 3439
		private string _localName;
	}
}
