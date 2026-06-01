using System;
using System.Collections.Specialized;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x020001BA RID: 442
	public class NameValueSectionHandler : IConfigurationSectionHandler
	{
		// Token: 0x06000BA3 RID: 2979 RVA: 0x000314B4 File Offset: 0x0002F6B4
		public object Create(object parent, object context, XmlNode section)
		{
			return ConfigHelper.GetNameValueCollection(parent as NameValueCollection, section, this.KeyAttributeName, this.ValueAttributeName);
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000BA4 RID: 2980 RVA: 0x000311EF File Offset: 0x0002F3EF
		protected virtual string KeyAttributeName
		{
			get
			{
				return "key";
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x000311F6 File Offset: 0x0002F3F6
		protected virtual string ValueAttributeName
		{
			get
			{
				return "value";
			}
		}
	}
}
