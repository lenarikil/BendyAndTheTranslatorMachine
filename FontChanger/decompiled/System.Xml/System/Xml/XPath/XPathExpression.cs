using System;
using System.Collections;
using MS.Internal.Xml.XPath;

namespace System.Xml.XPath
{
	// Token: 0x02000256 RID: 598
	public abstract class XPathExpression
	{
		// Token: 0x060015ED RID: 5613 RVA: 0x0000216B File Offset: 0x0000036B
		internal XPathExpression()
		{
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x060015EE RID: 5614
		public abstract string Expression { get; }

		// Token: 0x060015EF RID: 5615
		public abstract void AddSort(object expr, IComparer comparer);

		// Token: 0x060015F0 RID: 5616
		public abstract void AddSort(object expr, XmlSortOrder order, XmlCaseOrder caseOrder, string lang, XmlDataType dataType);

		// Token: 0x060015F1 RID: 5617
		public abstract XPathExpression Clone();

		// Token: 0x060015F2 RID: 5618
		public abstract void SetContext(XmlNamespaceManager nsManager);

		// Token: 0x060015F3 RID: 5619
		public abstract void SetContext(IXmlNamespaceResolver nsResolver);

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x060015F4 RID: 5620
		public abstract XPathResultType ReturnType { get; }

		// Token: 0x060015F5 RID: 5621 RVA: 0x000855D3 File Offset: 0x000837D3
		public static XPathExpression Compile(string xpath)
		{
			return XPathExpression.Compile(xpath, null);
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x000855DC File Offset: 0x000837DC
		public static XPathExpression Compile(string xpath, IXmlNamespaceResolver nsResolver)
		{
			bool flag;
			CompiledXpathExpr compiledXpathExpr = new CompiledXpathExpr(new QueryBuilder().Build(xpath, out flag), xpath, flag);
			if (nsResolver != null)
			{
				compiledXpathExpr.SetContext(nsResolver);
			}
			return compiledXpathExpr;
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x00085609 File Offset: 0x00083809
		private void PrintQuery(XmlWriter w)
		{
			((CompiledXpathExpr)this).QueryTree.PrintQuery(w);
		}
	}
}
