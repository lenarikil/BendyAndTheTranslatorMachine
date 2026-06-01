using System;

namespace System.Diagnostics.Eventing.Reader
{
	// Token: 0x020003B5 RID: 949
	[Flags]
	public enum StandardEventKeywords : long
	{
		// Token: 0x04000D58 RID: 3416
		AuditFailure = 4503599627370496L,
		// Token: 0x04000D59 RID: 3417
		AuditSuccess = 9007199254740992L,
		// Token: 0x04000D5A RID: 3418
		[Obsolete("Incorrect value: use CorrelationHint2 instead", false)]
		CorrelationHint = 4503599627370496L,
		// Token: 0x04000D5B RID: 3419
		CorrelationHint2 = 18014398509481984L,
		// Token: 0x04000D5C RID: 3420
		EventLogClassic = 36028797018963968L,
		// Token: 0x04000D5D RID: 3421
		None = 0L,
		// Token: 0x04000D5E RID: 3422
		ResponseTime = 281474976710656L,
		// Token: 0x04000D5F RID: 3423
		Sqm = 2251799813685248L,
		// Token: 0x04000D60 RID: 3424
		WdiContext = 562949953421312L,
		// Token: 0x04000D61 RID: 3425
		WdiDiagnostic = 1125899906842624L
	}
}
