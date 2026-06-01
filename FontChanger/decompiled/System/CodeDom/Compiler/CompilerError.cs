using System;
using System.Globalization;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000349 RID: 841
	[Serializable]
	public class CompilerError
	{
		// Token: 0x06001BAA RID: 7082 RVA: 0x00065FFC File Offset: 0x000641FC
		public CompilerError()
			: this(string.Empty, 0, 0, string.Empty, string.Empty)
		{
		}

		// Token: 0x06001BAB RID: 7083 RVA: 0x00066015 File Offset: 0x00064215
		public CompilerError(string fileName, int line, int column, string errorNumber, string errorText)
		{
			this.Line = line;
			this.Column = column;
			this.ErrorNumber = errorNumber;
			this.ErrorText = errorText;
			this.FileName = fileName;
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001BAC RID: 7084 RVA: 0x00066042 File Offset: 0x00064242
		// (set) Token: 0x06001BAD RID: 7085 RVA: 0x0006604A File Offset: 0x0006424A
		public int Line { get; set; }

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06001BAE RID: 7086 RVA: 0x00066053 File Offset: 0x00064253
		// (set) Token: 0x06001BAF RID: 7087 RVA: 0x0006605B File Offset: 0x0006425B
		public int Column { get; set; }

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06001BB0 RID: 7088 RVA: 0x00066064 File Offset: 0x00064264
		// (set) Token: 0x06001BB1 RID: 7089 RVA: 0x0006606C File Offset: 0x0006426C
		public string ErrorNumber { get; set; }

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06001BB2 RID: 7090 RVA: 0x00066075 File Offset: 0x00064275
		// (set) Token: 0x06001BB3 RID: 7091 RVA: 0x0006607D File Offset: 0x0006427D
		public string ErrorText { get; set; }

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06001BB4 RID: 7092 RVA: 0x00066086 File Offset: 0x00064286
		// (set) Token: 0x06001BB5 RID: 7093 RVA: 0x0006608E File Offset: 0x0006428E
		public bool IsWarning { get; set; }

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06001BB6 RID: 7094 RVA: 0x00066097 File Offset: 0x00064297
		// (set) Token: 0x06001BB7 RID: 7095 RVA: 0x0006609F File Offset: 0x0006429F
		public string FileName { get; set; }

		// Token: 0x06001BB8 RID: 7096 RVA: 0x000660A8 File Offset: 0x000642A8
		public override string ToString()
		{
			if (this.FileName.Length <= 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0} {1}: {2}", this.WarningString, this.ErrorNumber, this.ErrorText);
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}({1},{2}) : {3} {4}: {5}", new object[] { this.FileName, this.Line, this.Column, this.WarningString, this.ErrorNumber, this.ErrorText });
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06001BB9 RID: 7097 RVA: 0x0006613A File Offset: 0x0006433A
		private string WarningString
		{
			get
			{
				if (!this.IsWarning)
				{
					return "error";
				}
				return "warning";
			}
		}
	}
}
