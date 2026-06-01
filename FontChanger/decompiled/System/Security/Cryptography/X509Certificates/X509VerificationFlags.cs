using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020002CA RID: 714
	[Flags]
	public enum X509VerificationFlags
	{
		// Token: 0x04000CC6 RID: 3270
		NoFlag = 0,
		// Token: 0x04000CC7 RID: 3271
		IgnoreNotTimeValid = 1,
		// Token: 0x04000CC8 RID: 3272
		IgnoreCtlNotTimeValid = 2,
		// Token: 0x04000CC9 RID: 3273
		IgnoreNotTimeNested = 4,
		// Token: 0x04000CCA RID: 3274
		IgnoreInvalidBasicConstraints = 8,
		// Token: 0x04000CCB RID: 3275
		AllowUnknownCertificateAuthority = 16,
		// Token: 0x04000CCC RID: 3276
		IgnoreWrongUsage = 32,
		// Token: 0x04000CCD RID: 3277
		IgnoreInvalidName = 64,
		// Token: 0x04000CCE RID: 3278
		IgnoreInvalidPolicy = 128,
		// Token: 0x04000CCF RID: 3279
		IgnoreEndRevocationUnknown = 256,
		// Token: 0x04000CD0 RID: 3280
		IgnoreCtlSignerRevocationUnknown = 512,
		// Token: 0x04000CD1 RID: 3281
		IgnoreCertificateAuthorityRevocationUnknown = 1024,
		// Token: 0x04000CD2 RID: 3282
		IgnoreRootRevocationUnknown = 2048,
		// Token: 0x04000CD3 RID: 3283
		AllFlags = 4095
	}
}
