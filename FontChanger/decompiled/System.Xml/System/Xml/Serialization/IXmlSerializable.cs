using System;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x0200027B RID: 635
	public interface IXmlSerializable
	{
		// Token: 0x0600180D RID: 6157
		XmlSchema GetSchema();

		// Token: 0x0600180E RID: 6158
		void ReadXml(XmlReader reader);

		// Token: 0x0600180F RID: 6159
		void WriteXml(XmlWriter writer);
	}
}
