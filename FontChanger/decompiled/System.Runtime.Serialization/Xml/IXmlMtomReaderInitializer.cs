using System;
using System.IO;
using System.Text;

namespace System.Xml
{
	// Token: 0x0200006D RID: 109
	public interface IXmlMtomReaderInitializer
	{
		// Token: 0x060005DD RID: 1501
		void SetInput(byte[] buffer, int offset, int count, Encoding[] encodings, string contentType, XmlDictionaryReaderQuotas quotas, int maxBufferSize, OnXmlDictionaryReaderClose onClose);

		// Token: 0x060005DE RID: 1502
		void SetInput(Stream stream, Encoding[] encodings, string contentType, XmlDictionaryReaderQuotas quotas, int maxBufferSize, OnXmlDictionaryReaderClose onClose);
	}
}
