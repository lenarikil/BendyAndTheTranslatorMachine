using System;
using System.Configuration.Provider;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x0200005D RID: 93
	public abstract class ProtectedConfigurationProvider : ProviderBase
	{
		// Token: 0x0600030D RID: 781
		public abstract XmlNode Decrypt(XmlNode encryptedNode);

		// Token: 0x0600030E RID: 782
		public abstract XmlNode Encrypt(XmlNode node);
	}
}
