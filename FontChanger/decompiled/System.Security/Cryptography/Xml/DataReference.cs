using System;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000032 RID: 50
	public sealed class DataReference : EncryptedReference
	{
		// Token: 0x06000109 RID: 265 RVA: 0x000058A0 File Offset: 0x00003AA0
		public DataReference()
		{
			base.ReferenceType = "DataReference";
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000058B3 File Offset: 0x00003AB3
		public DataReference(string uri)
			: base(uri)
		{
			base.ReferenceType = "DataReference";
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000058C7 File Offset: 0x00003AC7
		public DataReference(string uri, TransformChain transformChain)
			: base(uri, transformChain)
		{
			base.ReferenceType = "DataReference";
		}
	}
}
