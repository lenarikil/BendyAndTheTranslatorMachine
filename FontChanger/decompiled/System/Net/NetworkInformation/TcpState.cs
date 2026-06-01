using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000706 RID: 1798
	public enum TcpState
	{
		// Token: 0x040021CF RID: 8655
		Unknown,
		// Token: 0x040021D0 RID: 8656
		Closed,
		// Token: 0x040021D1 RID: 8657
		Listen,
		// Token: 0x040021D2 RID: 8658
		SynSent,
		// Token: 0x040021D3 RID: 8659
		SynReceived,
		// Token: 0x040021D4 RID: 8660
		Established,
		// Token: 0x040021D5 RID: 8661
		FinWait1,
		// Token: 0x040021D6 RID: 8662
		FinWait2,
		// Token: 0x040021D7 RID: 8663
		CloseWait,
		// Token: 0x040021D8 RID: 8664
		Closing,
		// Token: 0x040021D9 RID: 8665
		LastAck,
		// Token: 0x040021DA RID: 8666
		TimeWait,
		// Token: 0x040021DB RID: 8667
		DeleteTcb
	}
}
