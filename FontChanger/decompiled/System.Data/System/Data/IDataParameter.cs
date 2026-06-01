using System;

namespace System.Data
{
	// Token: 0x020000FF RID: 255
	public interface IDataParameter
	{
		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000F13 RID: 3859
		// (set) Token: 0x06000F14 RID: 3860
		DbType DbType { get; set; }

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000F15 RID: 3861
		// (set) Token: 0x06000F16 RID: 3862
		ParameterDirection Direction { get; set; }

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000F17 RID: 3863
		bool IsNullable { get; }

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000F18 RID: 3864
		// (set) Token: 0x06000F19 RID: 3865
		string ParameterName { get; set; }

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000F1A RID: 3866
		// (set) Token: 0x06000F1B RID: 3867
		string SourceColumn { get; set; }

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000F1C RID: 3868
		// (set) Token: 0x06000F1D RID: 3869
		DataRowVersion SourceVersion { get; set; }

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000F1E RID: 3870
		// (set) Token: 0x06000F1F RID: 3871
		object Value { get; set; }
	}
}
