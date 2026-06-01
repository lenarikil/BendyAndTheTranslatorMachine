using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020002C2 RID: 706
	[Flags]
	public enum X509ChainStatusFlags
	{
		// Token: 0x04000C78 RID: 3192
		NoError = 0,
		// Token: 0x04000C79 RID: 3193
		NotTimeValid = 1,
		// Token: 0x04000C7A RID: 3194
		NotTimeNested = 2,
		// Token: 0x04000C7B RID: 3195
		Revoked = 4,
		// Token: 0x04000C7C RID: 3196
		NotSignatureValid = 8,
		// Token: 0x04000C7D RID: 3197
		NotValidForUsage = 16,
		// Token: 0x04000C7E RID: 3198
		UntrustedRoot = 32,
		// Token: 0x04000C7F RID: 3199
		RevocationStatusUnknown = 64,
		// Token: 0x04000C80 RID: 3200
		Cyclic = 128,
		// Token: 0x04000C81 RID: 3201
		InvalidExtension = 256,
		// Token: 0x04000C82 RID: 3202
		InvalidPolicyConstraints = 512,
		// Token: 0x04000C83 RID: 3203
		InvalidBasicConstraints = 1024,
		// Token: 0x04000C84 RID: 3204
		InvalidNameConstraints = 2048,
		// Token: 0x04000C85 RID: 3205
		HasNotSupportedNameConstraint = 4096,
		// Token: 0x04000C86 RID: 3206
		HasNotDefinedNameConstraint = 8192,
		// Token: 0x04000C87 RID: 3207
		HasNotPermittedNameConstraint = 16384,
		// Token: 0x04000C88 RID: 3208
		HasExcludedNameConstraint = 32768,
		// Token: 0x04000C89 RID: 3209
		PartialChain = 65536,
		// Token: 0x04000C8A RID: 3210
		CtlNotTimeValid = 131072,
		// Token: 0x04000C8B RID: 3211
		CtlNotSignatureValid = 262144,
		// Token: 0x04000C8C RID: 3212
		CtlNotValidForUsage = 524288,
		// Token: 0x04000C8D RID: 3213
		OfflineRevocation = 16777216,
		// Token: 0x04000C8E RID: 3214
		NoIssuanceChainPolicy = 33554432,
		// Token: 0x04000C8F RID: 3215
		ExplicitDistrust = 67108864,
		// Token: 0x04000C90 RID: 3216
		HasNotSupportedCriticalExtension = 134217728,
		// Token: 0x04000C91 RID: 3217
		HasWeakSignature = 1048576
	}
}
