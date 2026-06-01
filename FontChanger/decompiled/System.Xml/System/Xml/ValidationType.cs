using System;

namespace System.Xml
{
	// Token: 0x0200005F RID: 95
	public enum ValidationType
	{
		// Token: 0x040006A4 RID: 1700
		None,
		// Token: 0x040006A5 RID: 1701
		[Obsolete("Validation type should be specified as DTD or Schema.")]
		Auto,
		// Token: 0x040006A6 RID: 1702
		DTD,
		// Token: 0x040006A7 RID: 1703
		[Obsolete("XDR Validation through XmlValidatingReader is obsoleted")]
		XDR,
		// Token: 0x040006A8 RID: 1704
		Schema
	}
}
