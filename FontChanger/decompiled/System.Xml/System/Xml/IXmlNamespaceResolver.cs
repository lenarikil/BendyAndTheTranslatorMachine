using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x020001E5 RID: 485
	public interface IXmlNamespaceResolver
	{
		// Token: 0x06001327 RID: 4903
		IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope);

		// Token: 0x06001328 RID: 4904
		string LookupNamespace(string prefix);

		// Token: 0x06001329 RID: 4905
		string LookupPrefix(string namespaceName);
	}
}
