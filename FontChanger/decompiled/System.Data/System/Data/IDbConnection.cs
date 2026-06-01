using System;

namespace System.Data
{
	// Token: 0x02000104 RID: 260
	public interface IDbConnection : IDisposable
	{
		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000F59 RID: 3929
		// (set) Token: 0x06000F5A RID: 3930
		string ConnectionString { get; set; }

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000F5B RID: 3931
		int ConnectionTimeout { get; }

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000F5C RID: 3932
		string Database { get; }

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000F5D RID: 3933
		ConnectionState State { get; }

		// Token: 0x06000F5E RID: 3934
		IDbTransaction BeginTransaction();

		// Token: 0x06000F5F RID: 3935
		IDbTransaction BeginTransaction(IsolationLevel il);

		// Token: 0x06000F60 RID: 3936
		void Close();

		// Token: 0x06000F61 RID: 3937
		void ChangeDatabase(string databaseName);

		// Token: 0x06000F62 RID: 3938
		IDbCommand CreateCommand();

		// Token: 0x06000F63 RID: 3939
		void Open();
	}
}
