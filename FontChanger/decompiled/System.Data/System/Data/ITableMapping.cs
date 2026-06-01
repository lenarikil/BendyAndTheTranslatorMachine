using System;

namespace System.Data
{
	// Token: 0x02000108 RID: 264
	public interface ITableMapping
	{
		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000F76 RID: 3958
		IColumnMappingCollection ColumnMappings { get; }

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000F77 RID: 3959
		// (set) Token: 0x06000F78 RID: 3960
		string DataSetTable { get; set; }

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000F79 RID: 3961
		// (set) Token: 0x06000F7A RID: 3962
		string SourceTable { get; set; }
	}
}
