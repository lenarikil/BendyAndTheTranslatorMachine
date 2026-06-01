using System;
using System.IO;
using System.Text;

namespace System.Xml
{
	// Token: 0x02000082 RID: 130
	public interface IXmlMtomWriterInitializer
	{
		// Token: 0x060006E9 RID: 1769
		void SetOutput(Stream stream, Encoding encoding, int maxSizeInBytes, string startInfo, string boundary, string startUri, bool writeMessageHeaders, bool ownsStream);
	}
}
