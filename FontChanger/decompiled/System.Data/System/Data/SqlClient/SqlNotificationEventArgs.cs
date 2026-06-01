using System;

namespace System.Data.SqlClient
{
	// Token: 0x02000212 RID: 530
	public class SqlNotificationEventArgs : EventArgs
	{
		// Token: 0x060019BB RID: 6587 RVA: 0x000772B9 File Offset: 0x000754B9
		public SqlNotificationEventArgs(SqlNotificationType type, SqlNotificationInfo info, SqlNotificationSource source)
		{
			this._info = info;
			this._source = source;
			this._type = type;
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x060019BC RID: 6588 RVA: 0x000772D6 File Offset: 0x000754D6
		public SqlNotificationType Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x060019BD RID: 6589 RVA: 0x000772DE File Offset: 0x000754DE
		public SqlNotificationInfo Info
		{
			get
			{
				return this._info;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x060019BE RID: 6590 RVA: 0x000772E6 File Offset: 0x000754E6
		public SqlNotificationSource Source
		{
			get
			{
				return this._source;
			}
		}

		// Token: 0x040010A6 RID: 4262
		private SqlNotificationType _type;

		// Token: 0x040010A7 RID: 4263
		private SqlNotificationInfo _info;

		// Token: 0x040010A8 RID: 4264
		private SqlNotificationSource _source;

		// Token: 0x040010A9 RID: 4265
		internal static SqlNotificationEventArgs s_notifyError = new SqlNotificationEventArgs(SqlNotificationType.Subscribe, SqlNotificationInfo.Error, SqlNotificationSource.Object);
	}
}
