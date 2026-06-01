using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020005A5 RID: 1445
	public abstract class XmlSchemaContentModel : XmlSchemaAnnotated
	{
		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x06003A7F RID: 14975
		// (set) Token: 0x06003A80 RID: 14976
		[XmlIgnore]
		public abstract XmlSchemaContent Content { get; set; }
	}
}
