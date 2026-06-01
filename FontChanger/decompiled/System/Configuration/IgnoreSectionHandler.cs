using System;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x020001B6 RID: 438
	public class IgnoreSectionHandler : IConfigurationSectionHandler
	{
		// Token: 0x06000B8F RID: 2959 RVA: 0x00002F6A File Offset: 0x0000116A
		public virtual object Create(object parent, object configContext, XmlNode section)
		{
			return null;
		}
	}
}
