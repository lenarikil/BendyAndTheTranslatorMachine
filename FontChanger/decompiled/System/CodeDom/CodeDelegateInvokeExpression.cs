using System;

namespace System.CodeDom
{
	// Token: 0x02000307 RID: 775
	[Serializable]
	public class CodeDelegateInvokeExpression : CodeExpression
	{
		// Token: 0x060018BD RID: 6333 RVA: 0x0005FA26 File Offset: 0x0005DC26
		public CodeDelegateInvokeExpression()
		{
		}

		// Token: 0x060018BE RID: 6334 RVA: 0x0005FA39 File Offset: 0x0005DC39
		public CodeDelegateInvokeExpression(CodeExpression targetObject)
		{
			this.TargetObject = targetObject;
		}

		// Token: 0x060018BF RID: 6335 RVA: 0x0005FA53 File Offset: 0x0005DC53
		public CodeDelegateInvokeExpression(CodeExpression targetObject, params CodeExpression[] parameters)
		{
			this.TargetObject = targetObject;
			this.Parameters.AddRange(parameters);
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x060018C0 RID: 6336 RVA: 0x0005FA79 File Offset: 0x0005DC79
		// (set) Token: 0x060018C1 RID: 6337 RVA: 0x0005FA81 File Offset: 0x0005DC81
		public CodeExpression TargetObject { get; set; }

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x060018C2 RID: 6338 RVA: 0x0005FA8A File Offset: 0x0005DC8A
		public CodeExpressionCollection Parameters { get; } = new CodeExpressionCollection();
	}
}
