using System;

namespace System.Data
{
	// Token: 0x020000FC RID: 252
	public interface IColumnMapping
	{
		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000EFF RID: 3839
		// (set) Token: 0x06000F00 RID: 3840
		string DataSetColumn { get; set; }

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000F01 RID: 3841
		// (set) Token: 0x06000F02 RID: 3842
		string SourceColumn { get; set; }
	}
}
