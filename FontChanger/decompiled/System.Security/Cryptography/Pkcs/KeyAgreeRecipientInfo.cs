using System;
using System.Threading;
using Internal.Cryptography;
using Unity;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000077 RID: 119
	public sealed class KeyAgreeRecipientInfo : RecipientInfo
	{
		// Token: 0x060003E9 RID: 1001 RVA: 0x000126C0 File Offset: 0x000108C0
		internal KeyAgreeRecipientInfo(KeyAgreeRecipientInfoPal pal)
			: base(RecipientInfoType.KeyAgreement, pal)
		{
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x000126CA File Offset: 0x000108CA
		public override int Version
		{
			get
			{
				return this.Pal.Version;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x000126D8 File Offset: 0x000108D8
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

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x00012708 File Offset: 0x00010908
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

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x00012738 File Offset: 0x00010938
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

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x00012768 File Offset: 0x00010968
		public SubjectIdentifierOrKey OriginatorIdentifierOrKey
		{
			get
			{
				SubjectIdentifierOrKey subjectIdentifierOrKey;
				if ((subjectIdentifierOrKey = this._lazyOriginatorIdentifierKey) == null)
				{
					subjectIdentifierOrKey = (this._lazyOriginatorIdentifierKey = this.Pal.OriginatorIdentifierOrKey);
				}
				return subjectIdentifierOrKey;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x00012797 File Offset: 0x00010997
		public DateTime Date
		{
			get
			{
				if (this._lazyDate == null)
				{
					this._lazyDate = new DateTime?(this.Pal.Date);
					Interlocked.MemoryBarrier();
				}
				return this._lazyDate.Value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x000127CC File Offset: 0x000109CC
		public CryptographicAttributeObject OtherKeyAttribute
		{
			get
			{
				CryptographicAttributeObject cryptographicAttributeObject;
				if ((cryptographicAttributeObject = this._lazyOtherKeyAttribute) == null)
				{
					cryptographicAttributeObject = (this._lazyOtherKeyAttribute = this.Pal.OtherKeyAttribute);
				}
				return cryptographicAttributeObject;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x000127FB File Offset: 0x000109FB
		private new KeyAgreeRecipientInfoPal Pal
		{
			get
			{
				return (KeyAgreeRecipientInfoPal)base.Pal;
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x000029A4 File Offset: 0x00000BA4
		internal KeyAgreeRecipientInfo()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04000289 RID: 649
		private volatile SubjectIdentifier _lazyRecipientIdentifier;

		// Token: 0x0400028A RID: 650
		private volatile AlgorithmIdentifier _lazyKeyEncryptionAlgorithm;

		// Token: 0x0400028B RID: 651
		private volatile byte[] _lazyEncryptedKey;

		// Token: 0x0400028C RID: 652
		private volatile SubjectIdentifierOrKey _lazyOriginatorIdentifierKey;

		// Token: 0x0400028D RID: 653
		private DateTime? _lazyDate;

		// Token: 0x0400028E RID: 654
		private volatile CryptographicAttributeObject _lazyOtherKeyAttribute;
	}
}
