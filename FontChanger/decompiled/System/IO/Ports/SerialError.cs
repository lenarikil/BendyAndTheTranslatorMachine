using System;

namespace System.IO.Ports
{
	// Token: 0x0200052E RID: 1326
	public enum SerialError
	{
		// Token: 0x04001713 RID: 5907
		RXOver = 1,
		// Token: 0x04001714 RID: 5908
		Overrun,
		// Token: 0x04001715 RID: 5909
		RXParity = 4,
		// Token: 0x04001716 RID: 5910
		Frame = 8,
		// Token: 0x04001717 RID: 5911
		TXFull = 256
	}
}
