using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x0200013F RID: 319
	[Obsolete("Use XmlReader created by XmlReader.Create() method using appropriate XmlReaderSettings instead. https://go.microsoft.com/fwlink/?linkid=14202")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class XmlValidatingReader : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x06000B4F RID: 2895 RVA: 0x0004CDA6 File Offset: 0x0004AFA6
		public XmlValidatingReader(XmlReader reader)
		{
			this.impl = new XmlValidatingReaderImpl(reader);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0004CDC6 File Offset: 0x0004AFC6
		public XmlValidatingReader(string xmlFragment, XmlNodeType fragType, XmlParserContext context)
		{
			if (xmlFragment == null)
			{
				throw new ArgumentNullException("xmlFragment");
			}
			this.impl = new XmlValidatingReaderImpl(xmlFragment, fragType, context);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0004CDF6 File Offset: 0x0004AFF6
		public XmlValidatingReader(Stream xmlFragment, XmlNodeType fragType, XmlParserContext context)
		{
			if (xmlFragment == null)
			{
				throw new ArgumentNullException("xmlFragment");
			}
			this.impl = new XmlValidatingReaderImpl(xmlFragment, fragType, context);
			this.impl.OuterReader = this;
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000B52 RID: 2898 RVA: 0x0004CE26 File Offset: 0x0004B026
		public override XmlNodeType NodeType
		{
			get
			{
				return this.impl.NodeType;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x0004CE33 File Offset: 0x0004B033
		public override string Name
		{
			get
			{
				return this.impl.Name;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000B54 RID: 2900 RVA: 0x0004CE40 File Offset: 0x0004B040
		public override string LocalName
		{
			get
			{
				return this.impl.LocalName;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000B55 RID: 2901 RVA: 0x0004CE4D File Offset: 0x0004B04D
		public override string NamespaceURI
		{
			get
			{
				return this.impl.NamespaceURI;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000B56 RID: 2902 RVA: 0x0004CE5A File Offset: 0x0004B05A
		public override string Prefix
		{
			get
			{
				return this.impl.Prefix;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x0004CE67 File Offset: 0x0004B067
		public override bool HasValue
		{
			get
			{
				return this.impl.HasValue;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000B58 RID: 2904 RVA: 0x0004CE74 File Offset: 0x0004B074
		public override string Value
		{
			get
			{
				return this.impl.Value;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000B59 RID: 2905 RVA: 0x0004CE81 File Offset: 0x0004B081
		public override int Depth
		{
			get
			{
				return this.impl.Depth;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000B5A RID: 2906 RVA: 0x0004CE8E File Offset: 0x0004B08E
		public override string BaseURI
		{
			get
			{
				return this.impl.BaseURI;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x0004CE9B File Offset: 0x0004B09B
		public override bool IsEmptyElement
		{
			get
			{
				return this.impl.IsEmptyElement;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000B5C RID: 2908 RVA: 0x0004CEA8 File Offset: 0x0004B0A8
		public override bool IsDefault
		{
			get
			{
				return this.impl.IsDefault;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x0004CEB5 File Offset: 0x0004B0B5
		public override char QuoteChar
		{
			get
			{
				return this.impl.QuoteChar;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000B5E RID: 2910 RVA: 0x0004CEC2 File Offset: 0x0004B0C2
		public override XmlSpace XmlSpace
		{
			get
			{
				return this.impl.XmlSpace;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x0004CECF File Offset: 0x0004B0CF
		public override string XmlLang
		{
			get
			{
				return this.impl.XmlLang;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000B60 RID: 2912 RVA: 0x0004CEDC File Offset: 0x0004B0DC
		public override int AttributeCount
		{
			get
			{
				return this.impl.AttributeCount;
			}
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x0004CEE9 File Offset: 0x0004B0E9
		public override string GetAttribute(string name)
		{
			return this.impl.GetAttribute(name);
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0004CEF7 File Offset: 0x0004B0F7
		public override string GetAttribute(string localName, string namespaceURI)
		{
			return this.impl.GetAttribute(localName, namespaceURI);
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0004CF06 File Offset: 0x0004B106
		public override string GetAttribute(int i)
		{
			return this.impl.GetAttribute(i);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0004CF14 File Offset: 0x0004B114
		public override bool MoveToAttribute(string name)
		{
			return this.impl.MoveToAttribute(name);
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0004CF22 File Offset: 0x0004B122
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			return this.impl.MoveToAttribute(localName, namespaceURI);
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x0004CF31 File Offset: 0x0004B131
		public override void MoveToAttribute(int i)
		{
			this.impl.MoveToAttribute(i);
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x0004CF3F File Offset: 0x0004B13F
		public override bool MoveToFirstAttribute()
		{
			return this.impl.MoveToFirstAttribute();
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0004CF4C File Offset: 0x0004B14C
		public override bool MoveToNextAttribute()
		{
			return this.impl.MoveToNextAttribute();
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0004CF59 File Offset: 0x0004B159
		public override bool MoveToElement()
		{
			return this.impl.MoveToElement();
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x0004CF66 File Offset: 0x0004B166
		public override bool ReadAttributeValue()
		{
			return this.impl.ReadAttributeValue();
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x0004CF73 File Offset: 0x0004B173
		public override bool Read()
		{
			return this.impl.Read();
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x0004CF80 File Offset: 0x0004B180
		public override bool EOF
		{
			get
			{
				return this.impl.EOF;
			}
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x0004CF8D File Offset: 0x0004B18D
		public override void Close()
		{
			this.impl.Close();
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x0004CF9A File Offset: 0x0004B19A
		public override ReadState ReadState
		{
			get
			{
				return this.impl.ReadState;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000B6F RID: 2927 RVA: 0x0004CFA7 File Offset: 0x0004B1A7
		public override XmlNameTable NameTable
		{
			get
			{
				return this.impl.NameTable;
			}
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0004CFB4 File Offset: 0x0004B1B4
		public override string LookupNamespace(string prefix)
		{
			string text = this.impl.LookupNamespace(prefix);
			if (text != null && text.Length == 0)
			{
				text = null;
			}
			return text;
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000B71 RID: 2929 RVA: 0x0001222F File Offset: 0x0001042F
		public override bool CanResolveEntity
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x0004CFDC File Offset: 0x0004B1DC
		public override void ResolveEntity()
		{
			this.impl.ResolveEntity();
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x0001222F File Offset: 0x0001042F
		public override bool CanReadBinaryContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0004CFE9 File Offset: 0x0004B1E9
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			return this.impl.ReadContentAsBase64(buffer, index, count);
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x0004CFF9 File Offset: 0x0004B1F9
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			return this.impl.ReadElementContentAsBase64(buffer, index, count);
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x0004D009 File Offset: 0x0004B209
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			return this.impl.ReadContentAsBinHex(buffer, index, count);
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x0004D019 File Offset: 0x0004B219
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			return this.impl.ReadElementContentAsBinHex(buffer, index, count);
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x0004D029 File Offset: 0x0004B229
		public override string ReadString()
		{
			this.impl.MoveOffEntityReference();
			return base.ReadString();
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x0001222F File Offset: 0x0001042F
		public bool HasLineInfo()
		{
			return true;
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000B7A RID: 2938 RVA: 0x0004D03C File Offset: 0x0004B23C
		public int LineNumber
		{
			get
			{
				return this.impl.LineNumber;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000B7B RID: 2939 RVA: 0x0004D049 File Offset: 0x0004B249
		public int LinePosition
		{
			get
			{
				return this.impl.LinePosition;
			}
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x0004D056 File Offset: 0x0004B256
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.impl.GetNamespacesInScope(scope);
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x0004D064 File Offset: 0x0004B264
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this.impl.LookupNamespace(prefix);
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x0004D072 File Offset: 0x0004B272
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this.impl.LookupPrefix(namespaceName);
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000B7F RID: 2943 RVA: 0x0004D080 File Offset: 0x0004B280
		// (remove) Token: 0x06000B80 RID: 2944 RVA: 0x0004D08E File Offset: 0x0004B28E
		public event ValidationEventHandler ValidationEventHandler
		{
			add
			{
				this.impl.ValidationEventHandler += value;
			}
			remove
			{
				this.impl.ValidationEventHandler -= value;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x0004D09C File Offset: 0x0004B29C
		public object SchemaType
		{
			get
			{
				return this.impl.SchemaType;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000B82 RID: 2946 RVA: 0x0004D0A9 File Offset: 0x0004B2A9
		public XmlReader Reader
		{
			get
			{
				return this.impl.Reader;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x0004D0B6 File Offset: 0x0004B2B6
		// (set) Token: 0x06000B84 RID: 2948 RVA: 0x0004D0C3 File Offset: 0x0004B2C3
		public ValidationType ValidationType
		{
			get
			{
				return this.impl.ValidationType;
			}
			set
			{
				this.impl.ValidationType = value;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x0004D0D1 File Offset: 0x0004B2D1
		public XmlSchemaCollection Schemas
		{
			get
			{
				return this.impl.Schemas;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000B86 RID: 2950 RVA: 0x0004D0DE File Offset: 0x0004B2DE
		// (set) Token: 0x06000B87 RID: 2951 RVA: 0x0004D0EB File Offset: 0x0004B2EB
		public EntityHandling EntityHandling
		{
			get
			{
				return this.impl.EntityHandling;
			}
			set
			{
				this.impl.EntityHandling = value;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (set) Token: 0x06000B88 RID: 2952 RVA: 0x0004D0F9 File Offset: 0x0004B2F9
		public XmlResolver XmlResolver
		{
			set
			{
				this.impl.XmlResolver = value;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x0004D107 File Offset: 0x0004B307
		// (set) Token: 0x06000B8A RID: 2954 RVA: 0x0004D114 File Offset: 0x0004B314
		public bool Namespaces
		{
			get
			{
				return this.impl.Namespaces;
			}
			set
			{
				this.impl.Namespaces = value;
			}
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0004D122 File Offset: 0x0004B322
		public object ReadTypedValue()
		{
			return this.impl.ReadTypedValue();
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000B8C RID: 2956 RVA: 0x0004D12F File Offset: 0x0004B32F
		public Encoding Encoding
		{
			get
			{
				return this.impl.Encoding;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000B8D RID: 2957 RVA: 0x0004D13C File Offset: 0x0004B33C
		internal XmlValidatingReaderImpl Impl
		{
			get
			{
				return this.impl;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x0004D144 File Offset: 0x0004B344
		internal override IDtdInfo DtdInfo
		{
			get
			{
				return this.impl.DtdInfo;
			}
		}

		// Token: 0x04000D23 RID: 3363
		private XmlValidatingReaderImpl impl;
	}
}
