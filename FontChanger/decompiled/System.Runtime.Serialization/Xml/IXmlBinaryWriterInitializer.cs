using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x0200004D RID: 77
	public interface IXmlBinaryWriterInitializer
	{
		// Token: 0x0600031B RID: 795
		void SetOutput(Stream stream, IXmlDictionary dictionary, XmlBinaryWriterSession session, bool ownsStream);
	}
}
