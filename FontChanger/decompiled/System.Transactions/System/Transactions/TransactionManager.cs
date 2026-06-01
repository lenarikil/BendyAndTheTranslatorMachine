using System;
using System.Configuration;
using System.Transactions.Configuration;

namespace System.Transactions
{
	// Token: 0x02000025 RID: 37
	public static class TransactionManager
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00002D3C File Offset: 0x00000F3C
		public static TimeSpan DefaultTimeout
		{
			get
			{
				if (TransactionManager.defaultSettings != null)
				{
					return TransactionManager.defaultSettings.Timeout;
				}
				return TransactionManager.defaultTimeout;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000AC RID: 172 RVA: 0x0000216A File Offset: 0x0000036A
		// (set) Token: 0x060000AD RID: 173 RVA: 0x0000216A File Offset: 0x0000036A
		[MonoTODO("Not implemented")]
		public static HostCurrentTransactionCallback HostCurrentCallback
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00002D55 File Offset: 0x00000F55
		public static TimeSpan MaximumTimeout
		{
			get
			{
				if (TransactionManager.machineSettings != null)
				{
					return TransactionManager.machineSettings.MaxTimeout;
				}
				return TransactionManager.maxTimeout;
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000216A File Offset: 0x0000036A
		[MonoTODO("Not implemented")]
		public static void RecoveryComplete(Guid resourceManagerIdentifier)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000216A File Offset: 0x0000036A
		[MonoTODO("Not implemented")]
		public static Enlistment Reenlist(Guid resourceManagerIdentifier, byte[] recoveryInformation, IEnlistmentNotification enlistmentNotification)
		{
			throw new NotImplementedException();
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060000B1 RID: 177 RVA: 0x00002D70 File Offset: 0x00000F70
		// (remove) Token: 0x060000B2 RID: 178 RVA: 0x00002DA4 File Offset: 0x00000FA4
		public static event TransactionStartedEventHandler DistributedTransactionStarted;

		// Token: 0x04000060 RID: 96
		private static DefaultSettingsSection defaultSettings = ConfigurationManager.GetSection("system.transactions/defaultSettings") as DefaultSettingsSection;

		// Token: 0x04000061 RID: 97
		private static MachineSettingsSection machineSettings = ConfigurationManager.GetSection("system.transactions/machineSettings") as MachineSettingsSection;

		// Token: 0x04000062 RID: 98
		private static TimeSpan defaultTimeout = new TimeSpan(0, 1, 0);

		// Token: 0x04000063 RID: 99
		private static TimeSpan maxTimeout = new TimeSpan(0, 10, 0);
	}
}
