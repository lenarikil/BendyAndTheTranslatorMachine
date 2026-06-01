using System;

namespace System.CodeDom
{
	// Token: 0x0200031A RID: 794
	[Serializable]
	public class CodeMethodInvokeExpression : CodeExpression
	{
		// Token: 0x06001940 RID: 6464 RVA: 0x00060336 File Offset: 0x0005E536
		public CodeMethodInvokeExpression()
		{
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x00060349 File Offset: 0x0005E549
		public CodeMethodInvokeExpression(CodeMethodReferenceExpression method, params CodeExpression[] parameters)
		{
			this._method = method;
			this.Parameters.AddRange(parameters);
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x0006036F File Offset: 0x0005E56F
		public CodeMethodInvokeExpression(CodeExpression targetObject, string methodName, params CodeExpression[] parameters)
		{
			this._method = new CodeMethodReferenceExpression(targetObject, methodName);
			this.Parameters.AddRange(parameters);
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001943 RID: 6467 RVA: 0x0006039C File Offset: 0x0005E59C
		// (set) Token: 0x06001944 RID: 6468 RVA: 0x000603C1 File Offset: 0x0005E5C1
		public CodeMethodReferenceExpression Method
		{
			get
			{
				CodeMethodReferenceExpression codeMethodReferenceExpression;
				if ((codeMethodReferenceExpression = this._method) == null)
				{
					codeMethodReferenceExpression = (this._method = new CodeMethodReferenceExpression());
				}
				return codeMethodReferenceExpression;
			}
			set
			{
				this._method = value;
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001945 RID: 6469 RVA: 0x000603CA File Offset: 0x0005E5CA
		public CodeExpressionCollection Parameters { get; } = new CodeExpressionCollection();

		// Token: 0x04000DB3 RID: 3507
		private CodeMethodReferenceExpression _method;
	}
}
