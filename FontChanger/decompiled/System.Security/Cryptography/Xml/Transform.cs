using System;
using System.Collections;
using System.IO;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x0200005B RID: 91
	public abstract class Transform
	{
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000D062 File Offset: 0x0000B262
		// (set) Token: 0x060002BB RID: 699 RVA: 0x0000D06A File Offset: 0x0000B26A
		internal string BaseURI
		{
			get
			{
				return this._baseUri;
			}
			set
			{
				this._baseUri = value;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060002BC RID: 700 RVA: 0x0000D073 File Offset: 0x0000B273
		// (set) Token: 0x060002BD RID: 701 RVA: 0x0000D07B File Offset: 0x0000B27B
		internal SignedXml SignedXml
		{
			get
			{
				return this._signedXml;
			}
			set
			{
				this._signedXml = value;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000D084 File Offset: 0x0000B284
		// (set) Token: 0x060002BF RID: 703 RVA: 0x0000D08C File Offset: 0x0000B28C
		internal Reference Reference
		{
			get
			{
				return this._reference;
			}
			set
			{
				this._reference = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x0000D095 File Offset: 0x0000B295
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x0000D09D File Offset: 0x0000B29D
		public string Algorithm
		{
			get
			{
				return this._algorithm;
			}
			set
			{
				this._algorithm = value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000D0B6 File Offset: 0x0000B2B6
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x0000D0A6 File Offset: 0x0000B2A6
		public XmlResolver Resolver
		{
			internal get
			{
				return this._xmlResolver;
			}
			set
			{
				this._xmlResolver = value;
				this._bResolverSet = true;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x0000D0BE File Offset: 0x0000B2BE
		internal bool ResolverSet
		{
			get
			{
				return this._bResolverSet;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002C6 RID: 710
		public abstract Type[] InputTypes { get; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002C7 RID: 711
		public abstract Type[] OutputTypes { get; }

		// Token: 0x060002C8 RID: 712 RVA: 0x0000D0C8 File Offset: 0x0000B2C8
		internal bool AcceptsType(Type inputType)
		{
			if (this.InputTypes != null)
			{
				for (int i = 0; i < this.InputTypes.Length; i++)
				{
					if (inputType == this.InputTypes[i] || inputType.IsSubclassOf(this.InputTypes[i]))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000D114 File Offset: 0x0000B314
		public XmlElement GetXml()
		{
			return this.GetXml(new XmlDocument
			{
				PreserveWhitespace = true
			});
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000D135 File Offset: 0x0000B335
		internal XmlElement GetXml(XmlDocument document)
		{
			return this.GetXml(document, "Transform");
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000D144 File Offset: 0x0000B344
		internal XmlElement GetXml(XmlDocument document, string name)
		{
			XmlElement xmlElement = document.CreateElement(name, "http://www.w3.org/2000/09/xmldsig#");
			if (!string.IsNullOrEmpty(this.Algorithm))
			{
				xmlElement.SetAttribute("Algorithm", this.Algorithm);
			}
			XmlNodeList innerXml = this.GetInnerXml();
			if (innerXml != null)
			{
				foreach (object obj in innerXml)
				{
					XmlNode xmlNode = (XmlNode)obj;
					xmlElement.AppendChild(document.ImportNode(xmlNode, true));
				}
			}
			return xmlElement;
		}

		// Token: 0x060002CC RID: 716
		public abstract void LoadInnerXml(XmlNodeList nodeList);

		// Token: 0x060002CD RID: 717
		protected abstract XmlNodeList GetInnerXml();

		// Token: 0x060002CE RID: 718
		public abstract void LoadInput(object obj);

		// Token: 0x060002CF RID: 719
		public abstract object GetOutput();

		// Token: 0x060002D0 RID: 720
		public abstract object GetOutput(Type type);

		// Token: 0x060002D1 RID: 721 RVA: 0x0000D1DC File Offset: 0x0000B3DC
		public virtual byte[] GetDigestedOutput(HashAlgorithm hash)
		{
			return hash.ComputeHash((Stream)this.GetOutput(typeof(Stream)));
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x0000D1FC File Offset: 0x0000B3FC
		// (set) Token: 0x060002D3 RID: 723 RVA: 0x0000D23C File Offset: 0x0000B43C
		public XmlElement Context
		{
			get
			{
				if (this._context != null)
				{
					return this._context;
				}
				Reference reference = this.Reference;
				SignedXml signedXml = ((reference == null) ? this.SignedXml : reference.SignedXml);
				if (signedXml == null)
				{
					return null;
				}
				return signedXml._context;
			}
			set
			{
				this._context = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x0000D248 File Offset: 0x0000B448
		public Hashtable PropagatedNamespaces
		{
			get
			{
				if (this._propagatedNamespaces != null)
				{
					return this._propagatedNamespaces;
				}
				Reference reference = this.Reference;
				SignedXml signedXml = ((reference == null) ? this.SignedXml : reference.SignedXml);
				if (reference != null && (reference.ReferenceTargetType != ReferenceTargetType.UriReference || string.IsNullOrEmpty(reference.Uri) || reference.Uri[0] != '#'))
				{
					this._propagatedNamespaces = new Hashtable(0);
					return this._propagatedNamespaces;
				}
				CanonicalXmlNodeList canonicalXmlNodeList = null;
				if (reference != null)
				{
					canonicalXmlNodeList = reference._namespaces;
				}
				else if (((signedXml != null) ? signedXml._context : null) != null)
				{
					canonicalXmlNodeList = Utils.GetPropagatedAttributes(signedXml._context);
				}
				if (canonicalXmlNodeList == null)
				{
					this._propagatedNamespaces = new Hashtable(0);
					return this._propagatedNamespaces;
				}
				this._propagatedNamespaces = new Hashtable(canonicalXmlNodeList.Count);
				foreach (object obj in canonicalXmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					string text = ((xmlNode.Prefix.Length > 0) ? (xmlNode.Prefix + ":" + xmlNode.LocalName) : xmlNode.LocalName);
					if (!this._propagatedNamespaces.Contains(text))
					{
						this._propagatedNamespaces.Add(text, xmlNode.Value);
					}
				}
				return this._propagatedNamespaces;
			}
		}

		// Token: 0x04000225 RID: 549
		private string _algorithm;

		// Token: 0x04000226 RID: 550
		private string _baseUri;

		// Token: 0x04000227 RID: 551
		internal XmlResolver _xmlResolver;

		// Token: 0x04000228 RID: 552
		private bool _bResolverSet;

		// Token: 0x04000229 RID: 553
		private SignedXml _signedXml;

		// Token: 0x0400022A RID: 554
		private Reference _reference;

		// Token: 0x0400022B RID: 555
		private Hashtable _propagatedNamespaces;

		// Token: 0x0400022C RID: 556
		private XmlElement _context;
	}
}
