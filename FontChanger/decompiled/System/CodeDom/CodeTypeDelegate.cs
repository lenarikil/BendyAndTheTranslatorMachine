using System;
using System.Reflection;

namespace System.CodeDom
{
	// Token: 0x02000335 RID: 821
	[Serializable]
	public class CodeTypeDelegate : CodeTypeDeclaration
	{
		// Token: 0x06001A0E RID: 6670 RVA: 0x0006131C File Offset: 0x0005F51C
		public CodeTypeDelegate()
		{
			base.TypeAttributes &= ~TypeAttributes.ClassSemanticsMask;
			base.TypeAttributes |= TypeAttributes.NotPublic;
			base.BaseTypes.Clear();
			base.BaseTypes.Add(new CodeTypeReference("System.Delegate"));
		}

		// Token: 0x06001A0F RID: 6671 RVA: 0x00061378 File Offset: 0x0005F578
		public CodeTypeDelegate(string name)
			: this()
		{
			base.Name = name;
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06001A10 RID: 6672 RVA: 0x00061388 File Offset: 0x0005F588
		// (set) Token: 0x06001A11 RID: 6673 RVA: 0x000613B2 File Offset: 0x0005F5B2
		public CodeTypeReference ReturnType
		{
			get
			{
				CodeTypeReference codeTypeReference;
				if ((codeTypeReference = this._returnType) == null)
				{
					codeTypeReference = (this._returnType = new CodeTypeReference(""));
				}
				return codeTypeReference;
			}
			set
			{
				this._returnType = value;
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06001A12 RID: 6674 RVA: 0x000613BB File Offset: 0x0005F5BB
		public CodeParameterDeclarationExpressionCollection Parameters { get; } = new CodeParameterDeclarationExpressionCollection();

		// Token: 0x04000DEE RID: 3566
		private CodeTypeReference _returnType;
	}
}
