using System;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Unity;

namespace System.Security.Cryptography
{
	// Token: 0x02000370 RID: 880
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class ManifestSignatureInformation
	{
		// Token: 0x06001ACE RID: 6862 RVA: 0x0000235B File Offset: 0x0000055B
		internal ManifestSignatureInformation()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06001ACF RID: 6863 RVA: 0x0005A05A File Offset: 0x0005825A
		public AuthenticodeSignatureInformation AuthenticodeSignature
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06001AD0 RID: 6864 RVA: 0x0005A0D4 File Offset: 0x000582D4
		public ManifestKinds Manifest
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return ManifestKinds.None;
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06001AD1 RID: 6865 RVA: 0x0005A05A File Offset: 0x0005825A
		public StrongNameSignatureInformation StrongNameSignature
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x0005A05A File Offset: 0x0005825A
		public static ManifestSignatureInformationCollection VerifySignature(ActivationContext application)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x0005A05A File Offset: 0x0005825A
		public static ManifestSignatureInformationCollection VerifySignature(ActivationContext application, ManifestKinds manifests)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x0005A05A File Offset: 0x0005825A
		[SecuritySafeCritical]
		public static ManifestSignatureInformationCollection VerifySignature(ActivationContext application, ManifestKinds manifests, X509RevocationFlag revocationFlag, X509RevocationMode revocationMode)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}
}
