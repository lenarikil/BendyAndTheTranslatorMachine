using System;
using System.Data.SqlClient;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x02000065 RID: 101
	public sealed class SqlPipe
	{
		// Token: 0x060004A9 RID: 1193 RVA: 0x00003D93 File Offset: 0x00001F93
		private SqlPipe()
		{
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x00006D64 File Offset: 0x00004F64
		public bool IsSendingResults
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00010C60 File Offset: 0x0000EE60
		public void ExecuteAndSend(SqlCommand command)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00010C60 File Offset: 0x0000EE60
		public void Send(string message)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00010C60 File Offset: 0x0000EE60
		public void Send(SqlDataReader reader)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00010C60 File Offset: 0x0000EE60
		public void Send(SqlDataRecord record)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00010C60 File Offset: 0x0000EE60
		public void SendResultsStart(SqlDataRecord record)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00010C60 File Offset: 0x0000EE60
		public void SendResultsRow(SqlDataRecord record)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00010C60 File Offset: 0x0000EE60
		public void SendResultsEnd()
		{
			throw new NotImplementedException();
		}
	}
}
