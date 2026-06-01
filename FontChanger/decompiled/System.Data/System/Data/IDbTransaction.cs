using System;

namespace System.Data
{
	// Token: 0x02000107 RID: 263
	public interface IDbTransaction : IDisposable
	{
		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000F72 RID: 3954
		IDbConnection Connection { get; }

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000F73 RID: 3955
		IsolationLevel IsolationLevel { get; }

		// Token: 0x06000F74 RID: 3956
		void Commit();

		// Token: 0x06000F75 RID: 3957
		void Rollback();
	}
}
