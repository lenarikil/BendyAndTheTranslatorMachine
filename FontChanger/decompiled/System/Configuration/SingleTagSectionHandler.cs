using System;
using System.Collections;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x020001D9 RID: 473
	public class SingleTagSectionHandler : IConfigurationSectionHandler
	{
		// Token: 0x06000C58 RID: 3160 RVA: 0x00032770 File Offset: 0x00030970
		public virtual object Create(object parent, object context, XmlNode section)
		{
			Hashtable hashtable;
			if (parent == null)
			{
				hashtable = new Hashtable();
			}
			else
			{
				hashtable = (Hashtable)parent;
			}
			if (section.HasChildNodes)
			{
				throw new ConfigurationException("Child Nodes not allowed.");
			}
			XmlAttributeCollection attributes = section.Attributes;
			for (int i = 0; i < attributes.Count; i++)
			{
				hashtable.Add(attributes[i].Name, attributes[i].Value);
			}
			return hashtable;
		}
	}
}
