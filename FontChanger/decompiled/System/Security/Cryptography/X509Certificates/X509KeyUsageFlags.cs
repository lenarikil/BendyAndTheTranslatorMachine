using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020002C5 RID: 709
	[Flags]
	public enum X509KeyUsageFlags
	{
		// Token: 0x04000CA8 RID: 3240
		None = 0,
		// Token: 0x04000CA9 RID: 3241
		EncipherOnly = 1,
		// Token: 0x04000CAA RID: 3242
		CrlSign = 2,
		// Token: 0x04000CAB RID: 3243
		KeyCertSign = 4,
		// Token: 0x04000CAC RID: 3244
		KeyAgreement = 8,
		// Token: 0x04000CAD RID: 3245
		DataEncipherment = 16,
		// Token: 0x04000CAE RID: 3246
		KeyEncipherment = 32,
		// Token: 0x04000CAF RID: 3247
		NonRepudiation = 64,
		// Token: 0x04000CB0 RID: 3248
		DigitalSignature = 128,
		// Token: 0x04000CB1 RID: 3249
		DecipherOnly = 32768
	}
}
