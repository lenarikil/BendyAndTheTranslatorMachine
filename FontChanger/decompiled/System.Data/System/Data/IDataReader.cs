using System;

namespace System.Data
{
	// Token: 0x02000101 RID: 257
	public interface IDataReader : IDisposable, IDataRecord
	{
		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000F25 RID: 3877
		int Depth { get; }

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000F26 RID: 3878
		bool IsClosed { get; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000F27 RID: 3879
		int RecordsAffected { get; }

		// Token: 0x06000F28 RID: 3880
		void Close();

		// Token: 0x06000F29 RID: 3881
		DataTable GetSchemaTable();

		// Token: 0x06000F2A RID: 3882
		bool NextResult();

		// Token: 0x06000F2B RID: 3883
		bool Read();
	}
}
