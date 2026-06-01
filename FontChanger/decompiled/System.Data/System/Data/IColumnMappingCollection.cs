using System;
using System.Collections;

namespace System.Data
{
	// Token: 0x020000FD RID: 253
	public interface IColumnMappingCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x1700028B RID: 651
		object this[string index] { get; set; }

		// Token: 0x06000F05 RID: 3845
		IColumnMapping Add(string sourceColumnName, string dataSetColumnName);

		// Token: 0x06000F06 RID: 3846
		bool Contains(string sourceColumnName);

		// Token: 0x06000F07 RID: 3847
		IColumnMapping GetByDataSetColumn(string dataSetColumnName);

		// Token: 0x06000F08 RID: 3848
		int IndexOf(string sourceColumnName);

		// Token: 0x06000F09 RID: 3849
		void RemoveAt(string sourceColumnName);
	}
}
