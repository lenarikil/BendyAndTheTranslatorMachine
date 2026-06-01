using System;
using System.IO;
using System.Text;

namespace System.Xml
{
	// Token: 0x0200009C RID: 156
	public interface IXmlTextWriterInitializer
	{
		// Token: 0x0600084C RID: 2124
		void SetOutput(Stream stream, Encoding encoding, bool ownsStream);
	}
}
