using System;
using System.Runtime.InteropServices;

namespace System.Configuration.Internal
{
	// Token: 0x0200007E RID: 126
	[ComVisible(false)]
	public interface IConfigurationManagerInternal
	{
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600042D RID: 1069
		string ApplicationConfigUri { get; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600042E RID: 1070
		string ExeLocalConfigDirectory { get; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600042F RID: 1071
		string ExeLocalConfigPath { get; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000430 RID: 1072
		string ExeProductName { get; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000431 RID: 1073
		string ExeProductVersion { get; }

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000432 RID: 1074
		string ExeRoamingConfigDirectory { get; }

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000433 RID: 1075
		string ExeRoamingConfigPath { get; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000434 RID: 1076
		string MachineConfigPath { get; }

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000435 RID: 1077
		bool SetConfigurationSystemInProgress { get; }

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000436 RID: 1078
		bool SupportsUserConfig { get; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000437 RID: 1079
		string UserConfigFilename { get; }
	}
}
