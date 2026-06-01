using System;

namespace System.Security.Cryptography
{
	// Token: 0x02000373 RID: 883
	public enum SignatureVerificationResult
	{
		// Token: 0x04000CE0 RID: 3296
		AssemblyIdentityMismatch = 1,
		// Token: 0x04000CE1 RID: 3297
		BadDigest = -2146869232,
		// Token: 0x04000CE2 RID: 3298
		BadSignatureFormat = -2146762749,
		// Token: 0x04000CE3 RID: 3299
		BasicConstraintsNotObserved = -2146869223,
		// Token: 0x04000CE4 RID: 3300
		CertificateExpired = -2146762495,
		// Token: 0x04000CE5 RID: 3301
		CertificateExplicitlyDistrusted = -2146762479,
		// Token: 0x04000CE6 RID: 3302
		CertificateMalformed = -2146762488,
		// Token: 0x04000CE7 RID: 3303
		CertificateNotExplicitlyTrusted = -2146762748,
		// Token: 0x04000CE8 RID: 3304
		CertificateRevoked = -2146762484,
		// Token: 0x04000CE9 RID: 3305
		CertificateUsageNotAllowed = -2146762490,
		// Token: 0x04000CEA RID: 3306
		ContainingSignatureInvalid = 2,
		// Token: 0x04000CEB RID: 3307
		CouldNotBuildChain = -2146762486,
		// Token: 0x04000CEC RID: 3308
		GenericTrustFailure,
		// Token: 0x04000CED RID: 3309
		InvalidCertificateName = -2146762476,
		// Token: 0x04000CEE RID: 3310
		InvalidCertificatePolicy = -2146762477,
		// Token: 0x04000CEF RID: 3311
		InvalidCertificateRole = -2146762493,
		// Token: 0x04000CF0 RID: 3312
		InvalidCertificateSignature = -2146869244,
		// Token: 0x04000CF1 RID: 3313
		InvalidCertificateUsage = -2146762480,
		// Token: 0x04000CF2 RID: 3314
		InvalidCountersignature = -2146869245,
		// Token: 0x04000CF3 RID: 3315
		InvalidSignerCertificate = -2146869246,
		// Token: 0x04000CF4 RID: 3316
		InvalidTimePeriodNesting = -2146762494,
		// Token: 0x04000CF5 RID: 3317
		InvalidTimestamp = -2146869243,
		// Token: 0x04000CF6 RID: 3318
		IssuerChainingError = -2146762489,
		// Token: 0x04000CF7 RID: 3319
		MissingSignature = -2146762496,
		// Token: 0x04000CF8 RID: 3320
		PathLengthConstraintViolated = -2146762492,
		// Token: 0x04000CF9 RID: 3321
		PublicKeyTokenMismatch = 3,
		// Token: 0x04000CFA RID: 3322
		PublisherMismatch,
		// Token: 0x04000CFB RID: 3323
		RevocationCheckFailure = -2146762482,
		// Token: 0x04000CFC RID: 3324
		SystemError = -2146869247,
		// Token: 0x04000CFD RID: 3325
		UnknownCriticalExtension = -2146762491,
		// Token: 0x04000CFE RID: 3326
		UnknownTrustProvider = -2146762751,
		// Token: 0x04000CFF RID: 3327
		UnknownVerificationAction,
		// Token: 0x04000D00 RID: 3328
		UntrustedCertificationAuthority = -2146762478,
		// Token: 0x04000D01 RID: 3329
		UntrustedRootCertificate = -2146762487,
		// Token: 0x04000D02 RID: 3330
		UntrustedTestRootCertificate = -2146762483,
		// Token: 0x04000D03 RID: 3331
		Valid = 0
	}
}
