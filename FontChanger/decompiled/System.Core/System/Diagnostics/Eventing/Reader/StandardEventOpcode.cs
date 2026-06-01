using System;

namespace System.Diagnostics.Eventing.Reader
{
	// Token: 0x020003B7 RID: 951
	public enum StandardEventOpcode
	{
		// Token: 0x04000D6A RID: 3434
		DataCollectionStart = 3,
		// Token: 0x04000D6B RID: 3435
		DataCollectionStop,
		// Token: 0x04000D6C RID: 3436
		Extension,
		// Token: 0x04000D6D RID: 3437
		Info = 0,
		// Token: 0x04000D6E RID: 3438
		Receive = 240,
		// Token: 0x04000D6F RID: 3439
		Reply = 6,
		// Token: 0x04000D70 RID: 3440
		Resume,
		// Token: 0x04000D71 RID: 3441
		Send = 9,
		// Token: 0x04000D72 RID: 3442
		Start = 1,
		// Token: 0x04000D73 RID: 3443
		Stop,
		// Token: 0x04000D74 RID: 3444
		Suspend = 8
	}
}
