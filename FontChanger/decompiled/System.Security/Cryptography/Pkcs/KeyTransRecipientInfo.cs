using System;
using Internal.Cryptography;
using Unity;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000078 RID: 120
	public sealed class KeyTransRecipientInfo : RecipientInfo
	{
		// Token: 0x060003F3 RID: 1011 RVA: 0x00012808 File Offset: 0x00010A08
		internal KeyTransRecipientInfo(KeyTransRecipientInfoPal pal)
			: base(RecipientInfoType.KeyTransport, pal)
		{
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x00012812 File Offset: 0x00010A12
		public override int Version
		{
			get
			{
				return this.Pal.Version;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00012820 File Offset: 0x00010A20
		public override SubjectIdentifier RecipientIdentifier
		{
			get
			{
				SubjectIdentifier subjectIdentifier;
				if ((subjectIdentifier = this._lazyRecipientIdentifier) == null)
				{
					subjectIdentifier = (this._lazyRecipientIdentifier = this.Pal.RecipientIdentifier);
				}
				return subjectIdentifier;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00012850 File Offset: 0x00010A50
		public override AlgorithmIdentifier KeyEncryptionAlgorithm
		{
			get
			{
				AlgorithmIdentifier algorithmIdentifier;
				if ((algorithmIdentifier = this._lazyKeyEncryptionAlgorithm) == null)
				{
					algorithmIdentifier = (this._lazyKeyEncryptionAlgorithm = this.Pal.KeyEncryptionAlgorithm);
				}
				return algorithmIdentifier;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00012880 File Offset: 0x00010A80
		public override byte[] EncryptedKey
		{
			get
			{
				byte[] array;
				if ((array = this._lazyEncryptedKey) == null)
				{
					array = (this._lazyEncryptedKey = this.Pal.EncryptedKey);
				}
				return array;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x000128AF File Offset: 0x00010AAF
		private new KeyTransRecipientInfoPal Pal
		{
			get
			{
				return (KeyTransRecipientInfoPal)base.Pal;
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x000029A4 File Offset: 0x00000BA4
		internal KeyTransRecipientInfo()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x0400028F RID: 655
		private volatile SubjectIdentifier _lazyRecipientIdentifier;

		// Token: 0x04000290 RID: 656
		private volatile AlgorithmIdentifier _lazyKeyEncryptionAlgorithm;

		// Token: 0x04000291 RID: 657
		private volatile byte[] _lazyEncryptedKey;
	}
}
