using System;
using System.Security.Permissions;
using Microsoft.Win32.SafeHandles;
using Unity;

namespace System.Security.Cryptography
{
	// Token: 0x0200036D RID: 877
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class ECDiffieHellmanCng : ECDiffieHellman
	{
		// Token: 0x06001AAF RID: 6831 RVA: 0x0000235B File Offset: 0x0000055B
		public ECDiffieHellmanCng()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x0000235B File Offset: 0x0000055B
		public ECDiffieHellmanCng(int keySize)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x0000235B File Offset: 0x0000055B
		[SecuritySafeCritical]
		public ECDiffieHellmanCng(CngKey key)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x0000235B File Offset: 0x0000055B
		public ECDiffieHellmanCng(ECCurve curve)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06001AB3 RID: 6835 RVA: 0x0005A05A File Offset: 0x0005825A
		// (set) Token: 0x06001AB4 RID: 6836 RVA: 0x0000235B File Offset: 0x0000055B
		public CngAlgorithm HashAlgorithm
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06001AB5 RID: 6837 RVA: 0x0005A05A File Offset: 0x0005825A
		// (set) Token: 0x06001AB6 RID: 6838 RVA: 0x0000235B File Offset: 0x0000055B
		public byte[] HmacKey
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06001AB7 RID: 6839 RVA: 0x0005A05A File Offset: 0x0005825A
		public CngKey Key
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06001AB8 RID: 6840 RVA: 0x0005A09C File Offset: 0x0005829C
		// (set) Token: 0x06001AB9 RID: 6841 RVA: 0x0000235B File Offset: 0x0000055B
		public ECDiffieHellmanKeyDerivationFunction KeyDerivationFunction
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return ECDiffieHellmanKeyDerivationFunction.Hash;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06001ABA RID: 6842 RVA: 0x0005A05A File Offset: 0x0005825A
		// (set) Token: 0x06001ABB RID: 6843 RVA: 0x0000235B File Offset: 0x0000055B
		public byte[] Label
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06001ABC RID: 6844 RVA: 0x0005A05A File Offset: 0x0005825A
		public override ECDiffieHellmanPublicKey PublicKey
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06001ABD RID: 6845 RVA: 0x0005A05A File Offset: 0x0005825A
		// (set) Token: 0x06001ABE RID: 6846 RVA: 0x0000235B File Offset: 0x0000055B
		public byte[] SecretAppend
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06001ABF RID: 6847 RVA: 0x0005A05A File Offset: 0x0005825A
		// (set) Token: 0x06001AC0 RID: 6848 RVA: 0x0000235B File Offset: 0x0000055B
		public byte[] SecretPrepend
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06001AC1 RID: 6849 RVA: 0x0005A05A File Offset: 0x0005825A
		// (set) Token: 0x06001AC2 RID: 6850 RVA: 0x0000235B File Offset: 0x0000055B
		public byte[] Seed
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06001AC3 RID: 6851 RVA: 0x0005A0B8 File Offset: 0x000582B8
		public bool UseSecretAgreementAsHmacKey
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return default(bool);
			}
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x0005A05A File Offset: 0x0005825A
		[SecuritySafeCritical]
		public byte[] DeriveKeyMaterial(CngKey otherPartyPublicKey)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x0005A05A File Offset: 0x0005825A
		[SecurityCritical]
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		public SafeNCryptSecretHandle DeriveSecretAgreementHandle(CngKey otherPartyPublicKey)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x0005A05A File Offset: 0x0005825A
		public SafeNCryptSecretHandle DeriveSecretAgreementHandle(ECDiffieHellmanPublicKey otherPartyPublicKey)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x0000235B File Offset: 0x0000055B
		public void FromXmlString(string xml, ECKeyXmlFormat format)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x0005A05A File Offset: 0x0005825A
		public string ToXmlString(ECKeyXmlFormat format)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}
}
