using System;
using System.Xml.XPath;

namespace System.Xml.Xsl
{
	// Token: 0x0200034B RID: 843
	public abstract class XsltContext : XmlNamespaceManager
	{
		// Token: 0x060022D2 RID: 8914 RVA: 0x000DA738 File Offset: 0x000D8938
		protected XsltContext(NameTable table)
			: base(table)
		{
		}

		// Token: 0x060022D3 RID: 8915 RVA: 0x000DA741 File Offset: 0x000D8941
		protected XsltContext()
			: base(new NameTable())
		{
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x00035911 File Offset: 0x00033B11
		internal XsltContext(bool dummy)
		{
		}

		// Token: 0x060022D5 RID: 8917
		public abstract IXsltContextVariable ResolveVariable(string prefix, string name);

		// Token: 0x060022D6 RID: 8918
		public abstract IXsltContextFunction ResolveFunction(string prefix, string name, XPathResultType[] ArgTypes);

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x060022D7 RID: 8919
		public abstract bool Whitespace { get; }

		// Token: 0x060022D8 RID: 8920
		public abstract bool PreserveWhitespace(XPathNavigator node);

		// Token: 0x060022D9 RID: 8921
		public abstract int CompareDocument(string baseUri, string nextbaseUri);
	}
}
