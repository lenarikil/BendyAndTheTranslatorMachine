using System;

namespace System
{
	// Token: 0x0200014B RID: 331
	[Flags]
	public enum GenericUriParserOptions
	{
		// Token: 0x04000581 RID: 1409
		Default = 0,
		// Token: 0x04000582 RID: 1410
		GenericAuthority = 1,
		// Token: 0x04000583 RID: 1411
		AllowEmptyAuthority = 2,
		// Token: 0x04000584 RID: 1412
		NoUserInfo = 4,
		// Token: 0x04000585 RID: 1413
		NoPort = 8,
		// Token: 0x04000586 RID: 1414
		NoQuery = 16,
		// Token: 0x04000587 RID: 1415
		NoFragment = 32,
		// Token: 0x04000588 RID: 1416
		DontConvertPathBackslashes = 64,
		// Token: 0x04000589 RID: 1417
		DontCompressPath = 128,
		// Token: 0x0400058A RID: 1418
		DontUnescapePathDotsAndSlashes = 256,
		// Token: 0x0400058B RID: 1419
		Idn = 512,
		// Token: 0x0400058C RID: 1420
		IriParsing = 1024
	}
}
