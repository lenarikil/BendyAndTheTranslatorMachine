using System;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x020001B1 RID: 433
	public interface IConfigurationSectionHandler
	{
		// Token: 0x06000B7D RID: 2941
		object Create(object parent, object configContext, XmlNode section);
	}
}
