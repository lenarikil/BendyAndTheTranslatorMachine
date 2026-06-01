using System;
using System.Xml.XPath;

namespace System.Xml.Xsl
{
	// Token: 0x0200034A RID: 842
	public interface IXsltContextVariable
	{
		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x060022CE RID: 8910
		bool IsLocal { get; }

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x060022CF RID: 8911
		bool IsParam { get; }

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x060022D0 RID: 8912
		XPathResultType VariableType { get; }

		// Token: 0x060022D1 RID: 8913
		object Evaluate(XsltContext xsltContext);
	}
}
