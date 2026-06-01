using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace System.Xml.XPath
{
	// Token: 0x02000008 RID: 8
	public static class Extensions
	{
		// Token: 0x0600004C RID: 76 RVA: 0x00003353 File Offset: 0x00001553
		public static XPathNavigator CreateNavigator(this XNode node)
		{
			return node.CreateNavigator(null);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0000335C File Offset: 0x0000155C
		public static XPathNavigator CreateNavigator(this XNode node, XmlNameTable nameTable)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (node is XDocumentType)
			{
				throw new ArgumentException(global::SR.Format("This XPathNavigator cannot be created on a node of type {0}.", XmlNodeType.DocumentType));
			}
			XText xtext = node as XText;
			if (xtext != null)
			{
				if (xtext.GetParent() is XDocument)
				{
					throw new ArgumentException(global::SR.Format("This XPathNavigator cannot be created on a node of type {0}.", XmlNodeType.Whitespace));
				}
				node = Extensions.CalibrateText(xtext);
			}
			return new XNodeNavigator(node, nameTable);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000033D3 File Offset: 0x000015D3
		public static object XPathEvaluate(this XNode node, string expression)
		{
			return node.XPathEvaluate(expression, null);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000033E0 File Offset: 0x000015E0
		public static object XPathEvaluate(this XNode node, string expression, IXmlNamespaceResolver resolver)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			return default(XPathEvaluator).Evaluate<object>(node, expression, resolver);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000340C File Offset: 0x0000160C
		public static XElement XPathSelectElement(this XNode node, string expression)
		{
			return node.XPathSelectElement(expression, null);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003416 File Offset: 0x00001616
		public static XElement XPathSelectElement(this XNode node, string expression, IXmlNamespaceResolver resolver)
		{
			return node.XPathSelectElements(expression, resolver).FirstOrDefault<XElement>();
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003425 File Offset: 0x00001625
		public static IEnumerable<XElement> XPathSelectElements(this XNode node, string expression)
		{
			return node.XPathSelectElements(expression, null);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003430 File Offset: 0x00001630
		public static IEnumerable<XElement> XPathSelectElements(this XNode node, string expression, IXmlNamespaceResolver resolver)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			return (IEnumerable<XElement>)default(XPathEvaluator).Evaluate<XElement>(node, expression, resolver);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003464 File Offset: 0x00001664
		private static XText CalibrateText(XText n)
		{
			XContainer parent = n.GetParent();
			if (parent == null)
			{
				return n;
			}
			foreach (XNode xnode in parent.Nodes())
			{
				XText xtext = xnode as XText;
				if (xtext != null && xnode == n)
				{
					return xtext;
				}
			}
			return null;
		}
	}
}
