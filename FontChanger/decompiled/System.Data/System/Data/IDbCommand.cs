using System;

namespace System.Data
{
	// Token: 0x02000103 RID: 259
	public interface IDbCommand : IDisposable
	{
		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000F45 RID: 3909
		// (set) Token: 0x06000F46 RID: 3910
		IDbConnection Connection { get; set; }

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000F47 RID: 3911
		// (set) Token: 0x06000F48 RID: 3912
		IDbTransaction Transaction { get; set; }

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000F49 RID: 3913
		// (set) Token: 0x06000F4A RID: 3914
		string CommandText { get; set; }

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000F4B RID: 3915
		// (set) Token: 0x06000F4C RID: 3916
		int CommandTimeout { get; set; }

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000F4D RID: 3917
		// (set) Token: 0x06000F4E RID: 3918
		CommandType CommandType { get; set; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000F4F RID: 3919
		IDataParameterCollection Parameters { get; }

		// Token: 0x06000F50 RID: 3920
		void Prepare();

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000F51 RID: 3921
		// (set) Token: 0x06000F52 RID: 3922
		UpdateRowSource UpdatedRowSource { get; set; }

		// Token: 0x06000F53 RID: 3923
		void Cancel();

		// Token: 0x06000F54 RID: 3924
		IDbDataParameter CreateParameter();

		// Token: 0x06000F55 RID: 3925
		int ExecuteNonQuery();

		// Token: 0x06000F56 RID: 3926
		IDataReader ExecuteReader();

		// Token: 0x06000F57 RID: 3927
		IDataReader ExecuteReader(CommandBehavior behavior);

		// Token: 0x06000F58 RID: 3928
		object ExecuteScalar();
	}
}
