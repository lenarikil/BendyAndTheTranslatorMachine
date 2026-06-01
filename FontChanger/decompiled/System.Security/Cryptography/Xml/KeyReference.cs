using System;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000047 RID: 71
	public sealed class KeyReference : EncryptedReference
	{
		// Token: 0x060001E3 RID: 483 RVA: 0x00008D60 File Offset: 0x00006F60
		public KeyReference()
		{
			base.ReferenceType = "KeyReference";
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00008D73 File Offset: 0x00006F73
		public KeyReference(string uri)
			: base(uri)
		{
			base.ReferenceType = "KeyReference";
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00008D87 File Offset: 0x00006F87
		public KeyReference(string uri, TransformChain transformChain)
			: base(uri, transformChain)
		{
			base.ReferenceType = "KeyReference";
		}
	}
}
