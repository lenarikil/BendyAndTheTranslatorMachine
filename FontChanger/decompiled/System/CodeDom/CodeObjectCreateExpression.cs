using System;

namespace System.CodeDom
{
	// Token: 0x02000320 RID: 800
	[Serializable]
	public class CodeObjectCreateExpression : CodeExpression
	{
		// Token: 0x06001983 RID: 6531 RVA: 0x00060950 File Offset: 0x0005EB50
		public CodeObjectCreateExpression()
		{
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x00060963 File Offset: 0x0005EB63
		public CodeObjectCreateExpression(CodeTypeReference createType, params CodeExpression[] parameters)
		{
			this.CreateType = createType;
			this.Parameters.AddRange(parameters);
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x00060989 File Offset: 0x0005EB89
		public CodeObjectCreateExpression(string createType, params CodeExpression[] parameters)
		{
			this.CreateType = new CodeTypeReference(createType);
			this.Parameters.AddRange(parameters);
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x000609B4 File Offset: 0x0005EBB4
		public CodeObjectCreateExpression(Type createType, params CodeExpression[] parameters)
		{
			this.CreateType = new CodeTypeReference(createType);
			this.Parameters.AddRange(parameters);
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06001987 RID: 6535 RVA: 0x000609E0 File Offset: 0x0005EBE0
		// (set) Token: 0x06001988 RID: 6536 RVA: 0x00060A0A File Offset: 0x0005EC0A
		public CodeTypeReference CreateType
		{
			get
			{
				CodeTypeReference codeTypeReference;
				if ((codeTypeReference = this._createType) == null)
				{
					codeTypeReference = (this._createType = new CodeTypeReference(""));
				}
				return codeTypeReference;
			}
			set
			{
				this._createType = value;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06001989 RID: 6537 RVA: 0x00060A13 File Offset: 0x0005EC13
		public CodeExpressionCollection Parameters { get; } = new CodeExpressionCollection();

		// Token: 0x04000DC5 RID: 3525
		private CodeTypeReference _createType;
	}
}
