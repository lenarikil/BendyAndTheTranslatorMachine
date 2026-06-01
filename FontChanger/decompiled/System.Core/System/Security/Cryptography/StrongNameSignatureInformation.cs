using System;
using System.Security.Permissions;
using Unity;

namespace System.Security.Cryptography
{
	// Token: 0x02000374 RID: 884
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class StrongNameSignatureInformation
	{
		// Token: 0x06001AE7 RID: 6887 RVA: 0x0000235B File Offset: 0x0000055B
		internal StrongNameSignatureInformation()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06001AE8 RID: 6888 RVA: 0x0005A05A File Offset: 0x0005825A
		public string HashAlgorithm
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06001AE9 RID: 6889 RVA: 0x0005A1B4 File Offset: 0x000583B4
		public int HResult
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06001AEA RID: 6890 RVA: 0x0005A1D0 File Offset: 0x000583D0
		public bool IsValid
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return default(bool);
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06001AEB RID: 6891 RVA: 0x0005A05A File Offset: 0x0005825A
		public AsymmetricAlgorithm PublicKey
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06001AEC RID: 6892 RVA: 0x0005A1EC File Offset: 0x000583EC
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
