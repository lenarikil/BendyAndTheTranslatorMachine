using System;
using System.Collections;

namespace System.Data
{
	// Token: 0x02000109 RID: 265
	public interface ITableMappingCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x170002B4 RID: 692
		object this[string index] { get; set; }

		// Token: 0x06000F7D RID: 3965
		ITableMapping Add(string sourceTableName, string dataSetTableName);

		// Token: 0x06000F7E RID: 3966
		bool Contains(string sourceTableName);

		// Token: 0x06000F7F RID: 3967
		ITableMapping GetByDataSetTable(string dataSetTableName);

		// Token: 0x06000F80 RID: 3968
		int IndexOf(string sourceTableName);

		// Token: 0x06000F81 RID: 3969
		void RemoveAt(string sourceTableName);
	}
}
