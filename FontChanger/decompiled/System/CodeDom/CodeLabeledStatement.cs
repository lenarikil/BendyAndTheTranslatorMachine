using System;

namespace System.CodeDom
{
	// Token: 0x02000314 RID: 788
	[Serializable]
	public class CodeLabeledStatement : CodeStatement
	{
		// Token: 0x06001908 RID: 6408 RVA: 0x0005F0D5 File Offset: 0x0005D2D5
		public CodeLabeledStatement()
		{
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x0005FDC0 File Offset: 0x0005DFC0
		public CodeLabeledStatement(string label)
		{
			this._label = label;
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x0005FDCF File Offset: 0x0005DFCF
		public CodeLabeledStatement(string label, CodeStatement statement)
		{
			this._label = label;
			this.Statement = statement;
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x0600190B RID: 6411 RVA: 0x0005FDE5 File Offset: 0x0005DFE5
		// (set) Token: 0x0600190C RID: 6412 RVA: 0x0005FDF6 File Offset: 0x0005DFF6
		public string Label
		{
			get
			{
				return this._label ?? string.Empty;
			}
			set
			{
				this._label = value;
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x0600190D RID: 6413 RVA: 0x0005FDFF File Offset: 0x0005DFFF
		// (set) Token: 0x0600190E RID: 6414 RVA: 0x0005FE07 File Offset: 0x0005E007
		public CodeStatement Statement { get; set; }

		// Token: 0x04000D94 RID: 3476
		private string _label;
	}
}
