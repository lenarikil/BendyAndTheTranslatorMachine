using System;
using System.IO;
using System.Text;

namespace System.Xml
{
	// Token: 0x02000099 RID: 153
	public interface IXmlTextReaderInitializer
	{
		// Token: 0x06000829 RID: 2089
		void SetInput(byte[] buffer, int offset, int count, Encoding encoding, XmlDictionaryReaderQuotas quotas, OnXmlDictionaryReaderClose onClose);

		// Token: 0x0600082A RID: 2090
		void SetInput(Stream stream, Encoding encoding, XmlDictionaryReaderQuotas quotas, OnXmlDictionaryReaderClose onClose);
	}
}
