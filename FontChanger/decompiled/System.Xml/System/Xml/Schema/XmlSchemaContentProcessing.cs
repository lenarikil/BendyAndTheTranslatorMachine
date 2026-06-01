using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020005A6 RID: 1446
	public enum XmlSchemaContentProcessing
	{
		// Token: 0x04002B15 RID: 11029
		[XmlIgnore]
		None,
		// Token: 0x04002B16 RID: 11030
		[XmlEnum("skip")]
		Skip,
		// Token: 0x04002B17 RID: 11031
		[XmlEnum("lax")]
		Lax,
		// Token: 0x04002B18 RID: 11032
		[XmlEnum("strict")]
		Strict
	}
}
