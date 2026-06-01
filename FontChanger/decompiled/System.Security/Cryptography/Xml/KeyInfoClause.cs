using System;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000041 RID: 65
	public abstract class KeyInfoClause
	{
		// Token: 0x060001AD RID: 429
		public abstract XmlElement GetXml();

		// Token: 0x060001AE RID: 430 RVA: 0x000081F4 File Offset: 0x000063F4
		internal virtual XmlElement GetXml(XmlDocument xmlDocument)
		{
			XmlElement xml = this.GetXml();
			return (XmlElement)xmlDocument.ImportNode(xml, true);
		}

		// Token: 0x060001AF RID: 431
		public abstract void LoadXml(XmlElement element);
	}
}
