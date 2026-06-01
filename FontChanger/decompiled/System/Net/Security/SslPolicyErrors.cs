using System;

namespace System.Net.Security
{
	// Token: 0x0200085E RID: 2142
	[Flags]
	public enum SslPolicyErrors
	{
		// Token: 0x04002926 RID: 10534
		None = 0,
		// Token: 0x04002927 RID: 10535
		RemoteCertificateNotAvailable = 1,
		// Token: 0x04002928 RID: 10536
		RemoteCertificateNameMismatch = 2,
		// Token: 0x04002929 RID: 10537
		RemoteCertificateChainErrors = 4
	}
}
