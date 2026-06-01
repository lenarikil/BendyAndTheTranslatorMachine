using System;

namespace System.Net.Sockets
{
	// Token: 0x020007BC RID: 1980
	[Flags]
	public enum TransmitFileOptions
	{
		// Token: 0x040025C0 RID: 9664
		UseDefaultWorkerThread = 0,
		// Token: 0x040025C1 RID: 9665
		Disconnect = 1,
		// Token: 0x040025C2 RID: 9666
		ReuseSocket = 2,
		// Token: 0x040025C3 RID: 9667
		WriteBehind = 4,
		// Token: 0x040025C4 RID: 9668
		UseSystemThread = 16,
		// Token: 0x040025C5 RID: 9669
		UseKernelApc = 32
	}
}
