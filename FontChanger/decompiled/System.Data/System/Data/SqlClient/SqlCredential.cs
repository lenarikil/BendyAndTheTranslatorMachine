using System;
using System.Security;

namespace System.Data.SqlClient
{
	// Token: 0x02000282 RID: 642
	[Serializable]
	public sealed class SqlCredential
	{
		// Token: 0x06001E23 RID: 7715 RVA: 0x0008EF1C File Offset: 0x0008D11C
		public SqlCredential(string userId, SecureString password)
		{
			if (userId == null)
			{
				throw new ArgumentNullException("userId");
			}
			if (password == null)
			{
				throw new ArgumentNullException("password");
			}
			this.uid = userId;
			this.pwd = password;
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06001E24 RID: 7716 RVA: 0x0008EF59 File Offset: 0x0008D159
		public string UserId
		{
			get
			{
				return this.uid;
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06001E25 RID: 7717 RVA: 0x0008EF61 File Offset: 0x0008D161
		public SecureString Password
		{
			get
			{
				return this.pwd;
			}
		}

		// Token: 0x040014AC RID: 5292
		private string uid = "";

		// Token: 0x040014AD RID: 5293
		private SecureString pwd;
	}
}
