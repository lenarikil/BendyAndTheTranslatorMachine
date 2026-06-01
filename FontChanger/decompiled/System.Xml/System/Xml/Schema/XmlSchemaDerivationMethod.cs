using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020005A9 RID: 1449
	[Flags]
	public enum XmlSchemaDerivationMethod
	{
		// Token: 0x04002B1F RID: 11039
		[XmlEnum("")]
		Empty = 0,
		// Token: 0x04002B20 RID: 11040
		[XmlEnum("substitution")]
		Substitution = 1,
		// Token: 0x04002B21 RID: 11041
		[XmlEnum("extension")]
		Extension = 2,
		// Token: 0x04002B22 RID: 11042
		[XmlEnum("restriction")]
		Restriction = 4,
		// Token: 0x04002B23 RID: 11043
		[XmlEnum("list")]
		List = 8,
		// Token: 0x04002B24 RID: 11044
		[XmlEnum("union")]
		Union = 16,
		// Token: 0x04002B25 RID: 11045
		[XmlEnum("#all")]
		All = 255,
		// Token: 0x04002B26 RID: 11046
		[XmlIgnore]
		None = 256
	}
}
