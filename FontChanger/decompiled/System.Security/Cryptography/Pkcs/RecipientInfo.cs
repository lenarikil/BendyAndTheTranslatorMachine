using System;
using Internal.Cryptography;
using Unity;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000080 RID: 128
	public abstract class RecipientInfo
	{
		// Token: 0x06000423 RID: 1059 RVA: 0x00012CE8 File Offset: 0x00010EE8
		internal RecipientInfo(RecipientInfoType type, RecipientInfoPal pal)
		{
			this.Type = type;
			this.Pal = pal;
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x00012CFE File Offset: 0x00010EFE
		public RecipientInfoType Type { get; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000425 RID: 1061
		public abstract int Version { get; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000426 RID: 1062
		public abstract SubjectIdentifier RecipientIdentifier { get; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000427 RID: 1063
		public abstract AlgorithmIdentifier KeyEncryptionAlgorithm { get; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000428 RID: 1064
		public abstract byte[] EncryptedKey { get; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x00012D06 File Offset: 0x00010F06
		internal RecipientInfoPal Pal { get; }

		// Token: 0x0600042A RID: 1066 RVA: 0x000029A4 File Offset: 0x00000BA4
		internal RecipientInfo()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
