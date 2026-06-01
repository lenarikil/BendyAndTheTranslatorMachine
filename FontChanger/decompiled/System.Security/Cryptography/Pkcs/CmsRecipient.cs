using System;
using System.Security.Cryptography.X509Certificates;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000069 RID: 105
	public sealed class CmsRecipient
	{
		// Token: 0x0600037E RID: 894 RVA: 0x00010E58 File Offset: 0x0000F058
		public CmsRecipient(X509Certificate2 certificate)
			: this(SubjectIdentifierType.IssuerAndSerialNumber, certificate)
		{
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00010E64 File Offset: 0x0000F064
		public CmsRecipient(SubjectIdentifierType recipientIdentifierType, X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			switch (recipientIdentifierType)
			{
			case SubjectIdentifierType.Unknown:
				recipientIdentifierType = SubjectIdentifierType.IssuerAndSerialNumber;
				break;
			case SubjectIdentifierType.IssuerAndSerialNumber:
			case SubjectIdentifierType.SubjectKeyIdentifier:
				break;
			default:
				throw new CryptographicException(SR.Format("The subject identifier type {0} is not valid.", recipientIdentifierType));
			}
			this.RecipientIdentifierType = recipientIdentifierType;
			this.Certificate = certificate;
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000380 RID: 896 RVA: 0x00010EC2 File Offset: 0x0000F0C2
		public SubjectIdentifierType RecipientIdentifierType { get; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00010ECA File Offset: 0x0000F0CA
		public X509Certificate2 Certificate { get; }
	}
}
