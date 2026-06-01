using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x02000049 RID: 73
	public interface IXmlBinaryReaderInitializer
	{
		// Token: 0x060002C0 RID: 704
		void SetInput(byte[] buffer, int offset, int count, IXmlDictionary dictionary, XmlDictionaryReaderQuotas quotas, XmlBinaryReaderSession session, OnXmlDictionaryReaderClose onClose);

		// Token: 0x060002C1 RID: 705
		void SetInput(Stream stream, IXmlDictionary dictionary, XmlDictionaryReaderQuotas quotas, XmlBinaryReaderSession session, OnXmlDictionaryReaderClose onClose);
	}
}
