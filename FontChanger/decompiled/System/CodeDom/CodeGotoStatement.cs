using System;

namespace System.CodeDom
{
	// Token: 0x02000311 RID: 785
	[Serializable]
	public class CodeGotoStatement : CodeStatement
	{
		// Token: 0x060018F6 RID: 6390 RVA: 0x0005F0D5 File Offset: 0x0005D2D5
		public CodeGotoStatement()
		{
		}

		// Token: 0x060018F7 RID: 6391 RVA: 0x0005FCB9 File Offset: 0x0005DEB9
		public CodeGotoStatement(string label)
		{
			this.Label = label;
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x0005FCC8 File Offset: 0x0005DEC8
		// (set) Token: 0x060018F9 RID: 6393 RVA: 0x0005FCD0 File Offset: 0x0005DED0
		public string Label
		{
			get
			{
				return this._label;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentNullException("value");
				}
				this._label = value;
			}
		}

		// Token: 0x04000D8D RID: 3469
		private string _label;
	}
}
