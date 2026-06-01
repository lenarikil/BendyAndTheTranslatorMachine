using System;
using System.Xml.XPath;

namespace System.Xml.Xsl
{
	// Token: 0x02000349 RID: 841
	public interface IXsltContextFunction
	{
		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x060022C9 RID: 8905
		int Minargs { get; }

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x060022CA RID: 8906
		int Maxargs { get; }

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x060022CB RID: 8907
		XPathResultType ReturnType { get; }

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x060022CC RID: 8908
		XPathResultType[] ArgTypes { get; }

		// Token: 0x060022CD RID: 8909
		object Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext);
	}
}
