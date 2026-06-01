using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace System.Runtime.Serialization.Json
{
	// Token: 0x02000168 RID: 360
	[TypeForwardedFrom("System.ServiceModel.Web, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public interface IXmlJsonWriterInitializer
	{
		// Token: 0x06001301 RID: 4865
		void SetOutput(Stream stream, Encoding encoding, bool ownsStream);
	}
}
