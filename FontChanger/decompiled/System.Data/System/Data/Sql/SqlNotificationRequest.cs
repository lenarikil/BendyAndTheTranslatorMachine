using System;
using System.Data.Common;

namespace System.Data.Sql
{
	// Token: 0x02000176 RID: 374
	public sealed class SqlNotificationRequest
	{
		// Token: 0x060013DF RID: 5087 RVA: 0x0005AE4C File Offset: 0x0005904C
		public SqlNotificationRequest()
			: this(null, null, 0)
		{
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x0005AE57 File Offset: 0x00059057
		public SqlNotificationRequest(string userData, string options, int timeout)
		{
			this.UserData = userData;
			this.Timeout = timeout;
			this.Options = options;
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x060013E1 RID: 5089 RVA: 0x0005AE74 File Offset: 0x00059074
		// (set) Token: 0x060013E2 RID: 5090 RVA: 0x0005AE7C File Offset: 0x0005907C
		public string Options
		{
			get
			{
				return this._options;
			}
			set
			{
				if (value != null && 65535 < value.Length)
				{
					throw ADP.ArgumentOutOfRange(string.Empty, "Options");
				}
				this._options = value;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x060013E3 RID: 5091 RVA: 0x0005AEA5 File Offset: 0x000590A5
		// (set) Token: 0x060013E4 RID: 5092 RVA: 0x0005AEAD File Offset: 0x000590AD
		public int Timeout
		{
			get
			{
				return this._timeout;
			}
			set
			{
				if (0 > value)
				{
					throw ADP.ArgumentOutOfRange(string.Empty, "Timeout");
				}
				this._timeout = value;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x060013E5 RID: 5093 RVA: 0x0005AECA File Offset: 0x000590CA
		// (set) Token: 0x060013E6 RID: 5094 RVA: 0x0005AED2 File Offset: 0x000590D2
		public string UserData
		{
			get
			{
				return this._userData;
			}
			set
			{
				if (value != null && 65535 < value.Length)
				{
					throw ADP.ArgumentOutOfRange(string.Empty, "UserData");
				}
				this._userData = value;
			}
		}

		// Token: 0x04000C27 RID: 3111
		private string _userData;

		// Token: 0x04000C28 RID: 3112
		private string _options;

		// Token: 0x04000C29 RID: 3113
		private int _timeout;
	}
}
