using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020002C3 RID: 707
	public enum X509FindType
	{
		// Token: 0x04000C93 RID: 3219
		FindByThumbprint,
		// Token: 0x04000C94 RID: 3220
		FindBySubjectName,
		// Token: 0x04000C95 RID: 3221
		FindBySubjectDistinguishedName,
		// Token: 0x04000C96 RID: 3222
		FindByIssuerName,
		// Token: 0x04000C97 RID: 3223
		FindByIssuerDistinguishedName,
		// Token: 0x04000C98 RID: 3224
		FindBySerialNumber,
		// Token: 0x04000C99 RID: 3225
		FindByTimeValid,
		// Token: 0x04000C9A RID: 3226
		FindByTimeNotYetValid,
		// Token: 0x04000C9B RID: 3227
		FindByTimeExpired,
		// Token: 0x04000C9C RID: 3228
		FindByTemplateName,
		// Token: 0x04000C9D RID: 3229
		FindByApplicationPolicy,
		// Token: 0x04000C9E RID: 3230
		FindByCertificatePolicy,
		// Token: 0x04000C9F RID: 3231
		FindByExtension,
		// Token: 0x04000CA0 RID: 3232
		FindByKeyUsage,
		// Token: 0x04000CA1 RID: 3233
		FindBySubjectKeyIdentifier
	}
}
