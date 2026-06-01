using System;

namespace System.CodeDom
{
	// Token: 0x020002F9 RID: 761
	[Serializable]
	public class CodeBinaryOperatorExpression : CodeExpression
	{
		// Token: 0x06001859 RID: 6233 RVA: 0x0005EE88 File Offset: 0x0005D088
		public CodeBinaryOperatorExpression()
		{
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x0005F3E0 File Offset: 0x0005D5E0
		public CodeBinaryOperatorExpression(CodeExpression left, CodeBinaryOperatorType op, CodeExpression right)
		{
			this.Right = right;
			this.Operator = op;
			this.Left = left;
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x0600185B RID: 6235 RVA: 0x0005F3FD File Offset: 0x0005D5FD
		// (set) Token: 0x0600185C RID: 6236 RVA: 0x0005F405 File Offset: 0x0005D605
		public CodeExpression Right { get; set; }

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x0600185D RID: 6237 RVA: 0x0005F40E File Offset: 0x0005D60E
		// (set) Token: 0x0600185E RID: 6238 RVA: 0x0005F416 File Offset: 0x0005D616
		public CodeExpression Left { get; set; }

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x0600185F RID: 6239 RVA: 0x0005F41F File Offset: 0x0005D61F
		// (set) Token: 0x06001860 RID: 6240 RVA: 0x0005F427 File Offset: 0x0005D627
		public CodeBinaryOperatorType Operator { get; set; }
	}
}
