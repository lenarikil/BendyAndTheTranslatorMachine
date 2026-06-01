using System;
using System.IO;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000063 RID: 99
	public class XmlDsigExcC14NTransform : Transform
	{
		// Token: 0x06000346 RID: 838 RVA: 0x0000FDE2 File Offset: 0x0000DFE2
		public XmlDsigExcC14NTransform()
			: this(false, null)
		{
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0000FDEC File Offset: 0x0000DFEC
		public XmlDsigExcC14NTransform(bool includeComments)
			: this(includeComments, null)
		{
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0000FDF6 File Offset: 0x0000DFF6
		public XmlDsigExcC14NTransform(string inclusiveNamespacesPrefixList)
			: this(false, inclusiveNamespacesPrefixList)
		{
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000FE00 File Offset: 0x0000E000
		public XmlDsigExcC14NTransform(bool includeComments, string inclusiveNamespacesPrefixList)
		{
			this._includeComments = includeComments;
			this._inclusiveNamespacesPrefixList = inclusiveNamespacesPrefixList;
			base.Algorithm = (includeComments ? "http://www.w3.org/2001/10/xml-exc-c14n#WithComments" : "http://www.w3.org/2001/10/xml-exc-c14n#");
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600034A RID: 842 RVA: 0x0000FE82 File Offset: 0x0000E082
		// (set) Token: 0x0600034B RID: 843 RVA: 0x0000FE8A File Offset: 0x0000E08A
		public string InclusiveNamespacesPrefixList
		{
			get
			{
				return this._inclusiveNamespacesPrefixList;
			}
			set
			{
				this._inclusiveNamespacesPrefixList = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600034C RID: 844 RVA: 0x0000FE93 File Offset: 0x0000E093
		public override Type[] InputTypes
		{
			get
			{
				return this._inputTypes;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600034D RID: 845 RVA: 0x0000FE9B File Offset: 0x0000E09B
		public override Type[] OutputTypes
		{
			get
			{
				return this._outputTypes;
			}
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000FEA4 File Offset: 0x0000E0A4
		public override void LoadInnerXml(XmlNodeList nodeList)
		{
			if (nodeList != null)
			{
				foreach (object obj in nodeList)
				{
					XmlElement xmlElement = ((XmlNode)obj) as XmlElement;
					if (xmlElement != null)
					{
						if (!xmlElement.LocalName.Equals("InclusiveNamespaces") || !xmlElement.NamespaceURI.Equals("http://www.w3.org/2001/10/xml-exc-c14n#") || !Utils.HasAttribute(xmlElement, "PrefixList", "http://www.w3.org/2000/09/xmldsig#"))
						{
							throw new CryptographicException("Unknown transform has been encountered.");
						}
						if (!Utils.VerifyAttributes(xmlElement, "PrefixList"))
						{
							throw new CryptographicException("Unknown transform has been encountered.");
						}
						this.InclusiveNamespacesPrefixList = Utils.GetAttribute(xmlElement, "PrefixList", "http://www.w3.org/2000/09/xmldsig#");
						break;
					}
				}
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000FF78 File Offset: 0x0000E178
		public override void LoadInput(object obj)
		{
			XmlResolver xmlResolver = (base.ResolverSet ? this._xmlResolver : new XmlSecureResolver(new XmlUrlResolver(), base.BaseURI));
			if (obj is Stream)
			{
				this._excCanonicalXml = new ExcCanonicalXml((Stream)obj, this._includeComments, this._inclusiveNamespacesPrefixList, xmlResolver, base.BaseURI);
				return;
			}
			if (obj is XmlDocument)
			{
				this._excCanonicalXml = new ExcCanonicalXml((XmlDocument)obj, this._includeComments, this._inclusiveNamespacesPrefixList, xmlResolver);
				return;
			}
			if (obj is XmlNodeList)
			{
				this._excCanonicalXml = new ExcCanonicalXml((XmlNodeList)obj, this._includeComments, this._inclusiveNamespacesPrefixList, xmlResolver);
				return;
			}
			throw new ArgumentException("Type of input object is invalid.", "obj");
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00010030 File Offset: 0x0000E230
		protected override XmlNodeList GetInnerXml()
		{
			if (this.InclusiveNamespacesPrefixList == null)
			{
				return null;
			}
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement xmlElement = xmlDocument.CreateElement("Transform", "http://www.w3.org/2000/09/xmldsig#");
			if (!string.IsNullOrEmpty(base.Algorithm))
			{
				xmlElement.SetAttribute("Algorithm", base.Algorithm);
			}
			XmlElement xmlElement2 = xmlDocument.CreateElement("InclusiveNamespaces", "http://www.w3.org/2001/10/xml-exc-c14n#");
			xmlElement2.SetAttribute("PrefixList", this.InclusiveNamespacesPrefixList);
			xmlElement.AppendChild(xmlElement2);
			return xmlElement.ChildNodes;
		}

		// Token: 0x06000351 RID: 849 RVA: 0x000100AA File Offset: 0x0000E2AA
		public override object GetOutput()
		{
			return new MemoryStream(this._excCanonicalXml.GetBytes());
		}

		// Token: 0x06000352 RID: 850 RVA: 0x000100BC File Offset: 0x0000E2BC
		public override object GetOutput(Type type)
		{
			if (type != typeof(Stream) && !type.IsSubclassOf(typeof(Stream)))
			{
				throw new ArgumentException("The input type was invalid for this transform.", "type");
			}
			return new MemoryStream(this._excCanonicalXml.GetBytes());
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0001010D File Offset: 0x0000E30D
		public override byte[] GetDigestedOutput(HashAlgorithm hash)
		{
			return this._excCanonicalXml.GetDigestedBytes(hash);
		}

		// Token: 0x0400024A RID: 586
		private Type[] _inputTypes = new Type[]
		{
			typeof(Stream),
			typeof(XmlDocument),
			typeof(XmlNodeList)
		};

		// Token: 0x0400024B RID: 587
		private Type[] _outputTypes = new Type[] { typeof(Stream) };

		// Token: 0x0400024C RID: 588
		private bool _includeComments;

		// Token: 0x0400024D RID: 589
		private string _inclusiveNamespacesPrefixList;

		// Token: 0x0400024E RID: 590
		private ExcCanonicalXml _excCanonicalXml;
	}
}
