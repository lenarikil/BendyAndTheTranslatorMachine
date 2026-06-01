using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020005BF RID: 1471
	public abstract class XmlSchemaGroupBase : XmlSchemaParticle
	{
		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x06003B2D RID: 15149
		[XmlIgnore]
		public abstract XmlSchemaObjectCollection Items { get; }

		// Token: 0x06003B2E RID: 15150
		internal abstract void SetItems(XmlSchemaObjectCollection newItems);
	}
}
