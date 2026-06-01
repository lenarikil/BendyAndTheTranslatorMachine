using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020005BD RID: 1469
	public enum XmlSchemaForm
	{
		// Token: 0x04002B5F RID: 11103
		[XmlIgnore]
		None,
		// Token: 0x04002B60 RID: 11104
		[XmlEnum("qualified")]
		Qualified,
		// Token: 0x04002B61 RID: 11105
		[XmlEnum("unqualified")]
		Unqualified
	}
}
