using System;

namespace System
{
	// Token: 0x02000157 RID: 343
	[Flags]
	public enum UriComponents
	{
		// Token: 0x04000612 RID: 1554
		Scheme = 1,
		// Token: 0x04000613 RID: 1555
		UserInfo = 2,
		// Token: 0x04000614 RID: 1556
		Host = 4,
		// Token: 0x04000615 RID: 1557
		Port = 8,
		// Token: 0x04000616 RID: 1558
		Path = 16,
		// Token: 0x04000617 RID: 1559
		Query = 32,
		// Token: 0x04000618 RID: 1560
		Fragment = 64,
		// Token: 0x04000619 RID: 1561
		StrongPort = 128,
		// Token: 0x0400061A RID: 1562
		NormalizedHost = 256,
		// Token: 0x0400061B RID: 1563
		KeepDelimiter = 1073741824,
		// Token: 0x0400061C RID: 1564
		SerializationInfoString = -2147483648,
		// Token: 0x0400061D RID: 1565
		AbsoluteUri = 127,
		// Token: 0x0400061E RID: 1566
		HostAndPort = 132,
		// Token: 0x0400061F RID: 1567
		StrongAuthority = 134,
		// Token: 0x04000620 RID: 1568
		SchemeAndServer = 13,
		// Token: 0x04000621 RID: 1569
		HttpRequestUrl = 61,
		// Token: 0x04000622 RID: 1570
		PathAndQuery = 48
	}
}
