using System;
using System.IO;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000060 RID: 96
	public class XmlDsigC14NTransform : Transform
	{
		// Token: 0x0600032E RID: 814 RVA: 0x0000F678 File Offset: 0x0000D878
		public XmlDsigC14NTransform()
		{
			base.Algorithm = "http://www.w3.org/TR/2001/REC-xml-c14n-20010315";
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0000F6E4 File Offset: 0x0000D8E4
		public XmlDsigC14NTransform(bool includeComments)
		{
			this._includeComments = includeComments;
			base.Algorithm = (includeComments ? "http://www.w3.org/TR/2001/REC-xml-c14n-20010315#WithComments" : "http://www.w3.org/TR/2001/REC-xml-c14n-20010315");
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000330 RID: 816 RVA: 0x0000F75F File Offset: 0x0000D95F
		public override Type[] InputTypes
		{
			get
			{
				return this._inputTypes;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000331 RID: 817 RVA: 0x0000F767 File Offset: 0x0000D967
		public override Type[] OutputTypes
		{
			get
			{
				return this._outputTypes;
			}
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000F76F File Offset: 0x0000D96F
		public override void LoadInnerXml(XmlNodeList nodeList)
		{
			if (nodeList != null && nodeList.Count > 0)
			{
				throw new CryptographicException("Unknown transform has been encountered.");
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000F43E File Offset: 0x0000D63E
		protected override XmlNodeList GetInnerXml()
		{
			return null;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000F788 File Offset: 0x0000D988
		public override void LoadInput(object obj)
		{
			XmlResolver xmlResolver = (base.ResolverSet ? this._xmlResolver : new XmlSecureResolver(new XmlUrlResolver(), base.BaseURI));
			if (obj is Stream)
			{
				this._cXml = new CanonicalXml((Stream)obj, this._includeComments, xmlResolver, base.BaseURI);
				return;
			}
			if (obj is XmlDocument)
			{
				this._cXml = new CanonicalXml((XmlDocument)obj, xmlResolver, this._includeComments);
				return;
			}
			if (obj is XmlNodeList)
			{
				this._cXml = new CanonicalXml((XmlNodeList)obj, xmlResolver, this._includeComments);
				return;
			}
			throw new ArgumentException("Type of input object is invalid.", "obj");
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000F82E File Offset: 0x0000DA2E
		public override object GetOutput()
		{
			return new MemoryStream(this._cXml.GetBytes());
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000F840 File Offset: 0x0000DA40
		public override object GetOutput(Type type)
		{
			if (type != typeof(Stream) && !type.IsSubclassOf(typeof(Stream)))
			{
				throw new ArgumentException("The input type was invalid for this transform.", "type");
			}
			return new MemoryStream(this._cXml.GetBytes());
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000F891 File Offset: 0x0000DA91
		public override byte[] GetDigestedOutput(HashAlgorithm hash)
		{
			return this._cXml.GetDigestedBytes(hash);
		}

		// Token: 0x0400023F RID: 575
		private Type[] _inputTypes = new Type[]
		{
			typeof(Stream),
			typeof(XmlDocument),
			typeof(XmlNodeList)
		};

		// Token: 0x04000240 RID: 576
		private Type[] _outputTypes = new Type[] { typeof(Stream) };

		// Token: 0x04000241 RID: 577
		private CanonicalXml _cXml;

		// Token: 0x04000242 RID: 578
		private bool _includeComments;
	}
}
