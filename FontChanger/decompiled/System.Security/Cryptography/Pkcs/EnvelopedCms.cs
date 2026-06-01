using System;
using System.Security.Cryptography.X509Certificates;
using Internal.Cryptography;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000075 RID: 117
	public sealed class EnvelopedCms
	{
		// Token: 0x060003CF RID: 975 RVA: 0x00012294 File Offset: 0x00010494
		public EnvelopedCms()
			: this(new ContentInfo(Array.Empty<byte>()))
		{
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x000122A6 File Offset: 0x000104A6
		public EnvelopedCms(ContentInfo contentInfo)
			: this(contentInfo, new AlgorithmIdentifier(Oid.FromOidValue("1.2.840.113549.3.7", OidGroup.EncryptionAlgorithm)))
		{
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x000122C0 File Offset: 0x000104C0
		public EnvelopedCms(ContentInfo contentInfo, AlgorithmIdentifier encryptionAlgorithm)
		{
			if (contentInfo == null)
			{
				throw new ArgumentNullException("contentInfo");
			}
			if (encryptionAlgorithm == null)
			{
				throw new ArgumentNullException("encryptionAlgorithm");
			}
			this.Version = 0;
			this.ContentInfo = contentInfo;
			this.ContentEncryptionAlgorithm = encryptionAlgorithm;
			this.Certificates = new X509Certificate2Collection();
			this.UnprotectedAttributes = new CryptographicAttributeObjectCollection();
			this._decryptorPal = null;
			this._lastCall = EnvelopedCms.LastCall.Ctor;
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x00012328 File Offset: 0x00010528
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x00012330 File Offset: 0x00010530
		public int Version { get; private set; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x00012339 File Offset: 0x00010539
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x00012341 File Offset: 0x00010541
		public ContentInfo ContentInfo { get; private set; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x0001234A File Offset: 0x0001054A
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x00012352 File Offset: 0x00010552
		public AlgorithmIdentifier ContentEncryptionAlgorithm { get; private set; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x0001235B File Offset: 0x0001055B
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x00012363 File Offset: 0x00010563
		public X509Certificate2Collection Certificates { get; private set; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060003DA RID: 986 RVA: 0x0001236C File Offset: 0x0001056C
		// (set) Token: 0x060003DB RID: 987 RVA: 0x00012374 File Offset: 0x00010574
		public CryptographicAttributeObjectCollection UnprotectedAttributes { get; private set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00012380 File Offset: 0x00010580
		public RecipientInfoCollection RecipientInfos
		{
			get
			{
				switch (this._lastCall)
				{
				case EnvelopedCms.LastCall.Ctor:
					return new RecipientInfoCollection();
				case EnvelopedCms.LastCall.Encrypt:
					throw PkcsPal.Instance.CreateRecipientInfosAfterEncryptException();
				case EnvelopedCms.LastCall.Decode:
				case EnvelopedCms.LastCall.Decrypt:
					return this._decryptorPal.RecipientInfos;
				default:
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x060003DD RID: 989 RVA: 0x000123D0 File Offset: 0x000105D0
		public void Encrypt(CmsRecipient recipient)
		{
			if (recipient == null)
			{
				throw new ArgumentNullException("recipient");
			}
			this.Encrypt(new CmsRecipientCollection(recipient));
		}

		// Token: 0x060003DE RID: 990 RVA: 0x000123EC File Offset: 0x000105EC
		public void Encrypt(CmsRecipientCollection recipients)
		{
			if (recipients == null)
			{
				throw new ArgumentNullException("recipients");
			}
			if (recipients.Count == 0)
			{
				throw new PlatformNotSupportedException("The recipients collection is empty. You must specify at least one recipient. This platform does not implement the certificate picker UI.");
			}
			if (this._decryptorPal != null)
			{
				this._decryptorPal.Dispose();
				this._decryptorPal = null;
			}
			this._encodedMessage = PkcsPal.Instance.Encrypt(recipients, this.ContentInfo, this.ContentEncryptionAlgorithm, this.Certificates, this.UnprotectedAttributes);
			this._lastCall = EnvelopedCms.LastCall.Encrypt;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00012464 File Offset: 0x00010664
		public byte[] Encode()
		{
			if (this._encodedMessage == null)
			{
				throw new InvalidOperationException("The CMS message is not encrypted.");
			}
			return this._encodedMessage.CloneByteArray();
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00012484 File Offset: 0x00010684
		public void Decode(byte[] encodedMessage)
		{
			if (encodedMessage == null)
			{
				throw new ArgumentNullException("encodedMessage");
			}
			if (this._decryptorPal != null)
			{
				this._decryptorPal.Dispose();
				this._decryptorPal = null;
			}
			int num;
			ContentInfo contentInfo;
			AlgorithmIdentifier algorithmIdentifier;
			X509Certificate2Collection x509Certificate2Collection;
			CryptographicAttributeObjectCollection cryptographicAttributeObjectCollection;
			this._decryptorPal = PkcsPal.Instance.Decode(encodedMessage, out num, out contentInfo, out algorithmIdentifier, out x509Certificate2Collection, out cryptographicAttributeObjectCollection);
			this.Version = num;
			this.ContentInfo = contentInfo;
			this.ContentEncryptionAlgorithm = algorithmIdentifier;
			this.Certificates = x509Certificate2Collection;
			this.UnprotectedAttributes = cryptographicAttributeObjectCollection;
			this._encodedMessage = contentInfo.Content.CloneByteArray();
			this._lastCall = EnvelopedCms.LastCall.Decode;
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00012510 File Offset: 0x00010710
		public void Decrypt()
		{
			this.DecryptContent(this.RecipientInfos, null);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0001251F File Offset: 0x0001071F
		public void Decrypt(RecipientInfo recipientInfo)
		{
			if (recipientInfo == null)
			{
				throw new ArgumentNullException("recipientInfo");
			}
			this.DecryptContent(new RecipientInfoCollection(recipientInfo), null);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0001253C File Offset: 0x0001073C
		public void Decrypt(RecipientInfo recipientInfo, X509Certificate2Collection extraStore)
		{
			if (recipientInfo == null)
			{
				throw new ArgumentNullException("recipientInfo");
			}
			if (extraStore == null)
			{
				throw new ArgumentNullException("extraStore");
			}
			this.DecryptContent(new RecipientInfoCollection(recipientInfo), extraStore);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00012567 File Offset: 0x00010767
		public void Decrypt(X509Certificate2Collection extraStore)
		{
			if (extraStore == null)
			{
				throw new ArgumentNullException("extraStore");
			}
			this.DecryptContent(this.RecipientInfos, extraStore);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00012584 File Offset: 0x00010784
		private void DecryptContent(RecipientInfoCollection recipientInfos, X509Certificate2Collection extraStore)
		{
			switch (this._lastCall)
			{
			case EnvelopedCms.LastCall.Ctor:
				throw new InvalidOperationException("The CMS message is not encrypted.");
			case EnvelopedCms.LastCall.Encrypt:
				throw PkcsPal.Instance.CreateDecryptAfterEncryptException();
			case EnvelopedCms.LastCall.Decode:
			{
				extraStore = extraStore ?? new X509Certificate2Collection();
				X509Certificate2Collection x509Certificate2Collection = new X509Certificate2Collection();
				PkcsPal.Instance.AddCertsFromStoreForDecryption(x509Certificate2Collection);
				x509Certificate2Collection.AddRange(extraStore);
				X509Certificate2Collection certificates = this.Certificates;
				ContentInfo contentInfo = null;
				Exception ex = PkcsPal.Instance.CreateRecipientsNotFoundException();
				foreach (RecipientInfo recipientInfo in recipientInfos)
				{
					X509Certificate2 x509Certificate = x509Certificate2Collection.TryFindMatchingCertificate(recipientInfo.RecipientIdentifier);
					if (x509Certificate == null)
					{
						ex = PkcsPal.Instance.CreateRecipientsNotFoundException();
					}
					else
					{
						contentInfo = this._decryptorPal.TryDecrypt(recipientInfo, x509Certificate, certificates, extraStore, out ex);
						if (ex == null)
						{
							break;
						}
					}
				}
				if (ex != null)
				{
					throw ex;
				}
				this.ContentInfo = contentInfo;
				this._encodedMessage = contentInfo.Content.CloneByteArray();
				this._lastCall = EnvelopedCms.LastCall.Decrypt;
				return;
			}
			case EnvelopedCms.LastCall.Decrypt:
				throw PkcsPal.Instance.CreateDecryptTwiceException();
			default:
				throw new InvalidOperationException();
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0001268A File Offset: 0x0001088A
		public EnvelopedCms(SubjectIdentifierType recipientIdentifierType, ContentInfo contentInfo)
			: this(contentInfo)
		{
			if (recipientIdentifierType == SubjectIdentifierType.SubjectKeyIdentifier)
			{
				this.Version = 2;
			}
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0001269E File Offset: 0x0001089E
		public EnvelopedCms(SubjectIdentifierType recipientIdentifierType, ContentInfo contentInfo, AlgorithmIdentifier encryptionAlgorithm)
			: this(contentInfo, encryptionAlgorithm)
		{
			if (recipientIdentifierType == SubjectIdentifierType.SubjectKeyIdentifier)
			{
				this.Version = 2;
			}
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x000126B3 File Offset: 0x000108B3
		public void Encrypt()
		{
			this.Encrypt(new CmsRecipientCollection());
		}

		// Token: 0x04000281 RID: 641
		private DecryptorPal _decryptorPal;

		// Token: 0x04000282 RID: 642
		private byte[] _encodedMessage;

		// Token: 0x04000283 RID: 643
		private EnvelopedCms.LastCall _lastCall;

		// Token: 0x02000076 RID: 118
		private enum LastCall
		{
			// Token: 0x04000285 RID: 645
			Ctor = 1,
			// Token: 0x04000286 RID: 646
			Encrypt,
			// Token: 0x04000287 RID: 647
			Decode,
			// Token: 0x04000288 RID: 648
			Decrypt
		}
	}
}
