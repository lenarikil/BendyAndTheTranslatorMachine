using System;

namespace System.Net.Mail
{
	// Token: 0x020007FD RID: 2045
	[Flags]
	public enum DeliveryNotificationOptions
	{
		// Token: 0x04002726 RID: 10022
		None = 0,
		// Token: 0x04002727 RID: 10023
		OnSuccess = 1,
		// Token: 0x04002728 RID: 10024
		OnFailure = 2,
		// Token: 0x04002729 RID: 10025
		Delay = 4,
		// Token: 0x0400272A RID: 10026
		Never = 134217728
	}
}
