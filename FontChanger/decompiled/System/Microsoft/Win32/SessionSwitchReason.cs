using System;

namespace Microsoft.Win32
{
	// Token: 0x02000129 RID: 297
	public enum SessionSwitchReason
	{
		// Token: 0x040004DA RID: 1242
		ConsoleConnect = 1,
		// Token: 0x040004DB RID: 1243
		ConsoleDisconnect,
		// Token: 0x040004DC RID: 1244
		RemoteConnect,
		// Token: 0x040004DD RID: 1245
		RemoteDisconnect,
		// Token: 0x040004DE RID: 1246
		SessionLogon,
		// Token: 0x040004DF RID: 1247
		SessionLogoff,
		// Token: 0x040004E0 RID: 1248
		SessionLock,
		// Token: 0x040004E1 RID: 1249
		SessionUnlock,
		// Token: 0x040004E2 RID: 1250
		SessionRemoteControl
	}
}
