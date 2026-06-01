using System;
using Internal.Cryptography;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000074 RID: 116
	public sealed class ContentInfo
	{
		// Token: 0x060003CA RID: 970 RVA: 0x00012223 File Offset: 0x00010423
		public ContentInfo(byte[] content)
			: this(Oid.FromOidValue("1.2.840.113549.1.7.1", OidGroup.ExtensionOrAttribute), content)
		{
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00012237 File Offset: 0x00010437
		public ContentInfo(Oid contentType, byte[] content)
		{
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			this.ContentType = contentType;
			this.Content = content;
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060003CC RID: 972 RVA: 0x00012269 File Offset: 0x00010469
		public Oid ContentType { get; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060003CD RID: 973 RVA: 0x00012271 File Offset: 0x00010471
		public byte[] Content { get; }

		// Token: 0x060003CE RID: 974 RVA: 0x00012279 File Offset: 0x00010479
		public static Oid GetContentType(byte[] encodedMessage)
		{
			if (encodedMessage == null)
			{
				throw new ArgumentNullException("encodedMessage");
			}
			return PkcsPal.Instance.GetEncodedMessageType(encodedMessage);
		}
	}
}
