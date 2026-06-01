using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006FA RID: 1786
	public enum OperationalStatus
	{
		// Token: 0x0400219D RID: 8605
		Up = 1,
		// Token: 0x0400219E RID: 8606
		Down,
		// Token: 0x0400219F RID: 8607
		Testing,
		// Token: 0x040021A0 RID: 8608
		Unknown,
		// Token: 0x040021A1 RID: 8609
		Dormant,
		// Token: 0x040021A2 RID: 8610
		NotPresent,
		// Token: 0x040021A3 RID: 8611
		LowerLayerDown
	}
}
