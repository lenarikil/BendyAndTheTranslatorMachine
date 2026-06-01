using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020005E5 RID: 1509
	public enum XmlSchemaUse
	{
		// Token: 0x04002BDD RID: 11229
		[XmlIgnore]
		None,
		// Token: 0x04002BDE RID: 11230
		[XmlEnum("optional")]
		Optional,
		// Token: 0x04002BDF RID: 11231
		[XmlEnum("prohibited")]
		Prohibited,
		// Token: 0x04002BE0 RID: 11232
		[XmlEnum("required")]
		Required
	}
}
