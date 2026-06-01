using System;
using System.Security.Permissions;
using Unity;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000371 RID: 881
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class AuthenticodeSignatureInformation
	{
		// Token: 0x06001AD5 RID: 6869 RVA: 0x0000235B File Offset: 0x0000055B
		internal AuthenticodeSignatureInformation()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06001AD6 RID: 6870 RVA: 0x0005A05A File Offset: 0x0005825A
		public string Description
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06001AD7 RID: 6871 RVA: 0x0005A05A File Offset: 0x0005825A
		public Uri DescriptionUrl
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06001AD8 RID: 6872 RVA: 0x0005A05A File Offset: 0x0005825A
		public string HashAlgorithm
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06001AD9 RID: 6873 RVA: 0x0005A0F0 File Offset: 0x000582F0
		public int HResult
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06001ADA RID: 6874 RVA: 0x0005A05A File Offset: 0x0005825A
		public X509Chain SignatureChain
		{
			[SecuritySafeCritical]
			[StorePermission(SecurityAction.Demand, OpenStore = true, EnumerateCertificates = true)]
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06001ADB RID: 6875 RVA: 0x0005A05A File Offset: 0x0005825A
		public X509Certificate2 SigningCertificate
		{
			[SecuritySafeCritical]
			[StorePermission(SecurityAction.Demand, OpenStore = true, EnumerateCertificates = true)]
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06001ADC RID: 6876 RVA: 0x0005A05A File Offset: 0x0005825A
		public TimestampInformation Timestamp
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06001ADD RID: 6877 RVA: 0x0005A10C File Offset: 0x0005830C
		public TrustStatus TrustStatus
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return TrustStatus.Untrusted;
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06001ADE RID: 6878 RVA: 0x0005A128 File Offset: 0x00058328
		public SignatureVerificationResult VerificationResult
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return SignatureVerificationResult.Valid;
			}
		}
	}
}
