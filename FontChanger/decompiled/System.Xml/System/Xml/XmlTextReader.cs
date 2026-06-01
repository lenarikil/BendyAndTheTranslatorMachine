using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Security.Permissions;
using System.Text;

namespace System.Xml
{
	// Token: 0x020000BB RID: 187
	[EditorBrowsable(EditorBrowsableState.Never)]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class XmlTextReader : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x06000744 RID: 1860 RVA: 0x000268C5 File Offset: 0x00024AC5
		protected XmlTextReader()
		{
			this.impl = new XmlTextReaderImpl();
			this.impl.OuterReader = this;
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x000268E4 File Offset: 0x00024AE4
		protected XmlTextReader(XmlNameTable nt)
		{
			this.impl = new XmlTextReaderImpl(nt);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00026904 File Offset: 0x00024B04
		public XmlTextReader(Stream input)
		{
			this.impl = new XmlTextReaderImpl(input);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00026924 File Offset: 0x00024B24
		public XmlTextReader(string url, Stream input)
		{
			this.impl = new XmlTextReaderImpl(url, input);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00026945 File Offset: 0x00024B45
		public XmlTextReader(Stream input, XmlNameTable nt)
		{
			this.impl = new XmlTextReaderImpl(input, nt);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x00026966 File Offset: 0x00024B66
		public XmlTextReader(string url, Stream input, XmlNameTable nt)
		{
			this.impl = new XmlTextReaderImpl(url, input, nt);
			this.impl.OuterReader = this;
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x00026988 File Offset: 0x00024B88
		public XmlTextReader(TextReader input)
		{
			this.impl = new XmlTextReaderImpl(input);
			this.impl.OuterReader = this;
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x000269A8 File Offset: 0x00024BA8
		public XmlTextReader(string url, TextReader input)
		{
			this.impl = new XmlTextReaderImpl(url, input);
			this.impl.OuterReader = this;
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x000269C9 File Offset: 0x00024BC9
		public XmlTextReader(TextReader input, XmlNameTable nt)
		{
			this.impl = new XmlTextReaderImpl(input, nt);
			this.impl.OuterReader = this;
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x000269EA File Offset: 0x00024BEA
		public XmlTextReader(string url, TextReader input, XmlNameTable nt)
		{
			this.impl = new XmlTextReaderImpl(url, input, nt);
			this.impl.OuterReader = this;
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00026A0C File Offset: 0x00024C0C
		public XmlTextReader(Stream xmlFragment, XmlNodeType fragType, XmlParserContext context)
		{
			this.impl = new XmlTextReaderImpl(xmlFragment, fragType, context);
			this.impl.OuterReader = this;
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00026A2E File Offset: 0x00024C2E
		public XmlTextReader(string xmlFragment, XmlNodeType fragType, XmlParserContext context)
		{
			this.impl = new XmlTextReaderImpl(xmlFragment, fragType, context);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00026A50 File Offset: 0x00024C50
		public XmlTextReader(string url)
		{
			this.impl = new XmlTextReaderImpl(url, new NameTable());
			this.impl.OuterReader = this;
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00026A75 File Offset: 0x00024C75
		public XmlTextReader(string url, XmlNameTable nt)
		{
			this.impl = new XmlTextReaderImpl(url, nt);
			this.impl.OuterReader = this;
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x00026A96 File Offset: 0x00024C96
		public override XmlNodeType NodeType
		{
			get
			{
				return this.impl.NodeType;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x00026AA3 File Offset: 0x00024CA3
		public override string Name
		{
			get
			{
				return this.impl.Name;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x00026AB0 File Offset: 0x00024CB0
		public override string LocalName
		{
			get
			{
				return this.impl.LocalName;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x00026ABD File Offset: 0x00024CBD
		public override string NamespaceURI
		{
			get
			{
				return this.impl.NamespaceURI;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x00026ACA File Offset: 0x00024CCA
		public override string Prefix
		{
			get
			{
				return this.impl.Prefix;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x00026AD7 File Offset: 0x00024CD7
		public override bool HasValue
		{
			get
			{
				return this.impl.HasValue;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x00026AE4 File Offset: 0x00024CE4
		public override string Value
		{
			get
			{
				return this.impl.Value;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x00026AF1 File Offset: 0x00024CF1
		public override int Depth
		{
			get
			{
				return this.impl.Depth;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x00026AFE File Offset: 0x00024CFE
		public override string BaseURI
		{
			get
			{
				return this.impl.BaseURI;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x00026B0B File Offset: 0x00024D0B
		public override bool IsEmptyElement
		{
			get
			{
				return this.impl.IsEmptyElement;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x00026B18 File Offset: 0x00024D18
		public override bool IsDefault
		{
			get
			{
				return this.impl.IsDefault;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x00026B25 File Offset: 0x00024D25
		public override char QuoteChar
		{
			get
			{
				return this.impl.QuoteChar;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x00026B32 File Offset: 0x00024D32
		public override XmlSpace XmlSpace
		{
			get
			{
				return this.impl.XmlSpace;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600075F RID: 1887 RVA: 0x00026B3F File Offset: 0x00024D3F
		public override string XmlLang
		{
			get
			{
				return this.impl.XmlLang;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x00026B4C File Offset: 0x00024D4C
		public override int AttributeCount
		{
			get
			{
				return this.impl.AttributeCount;
			}
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00026B59 File Offset: 0x00024D59
		public override string GetAttribute(string name)
		{
			return this.impl.GetAttribute(name);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00026B67 File Offset: 0x00024D67
		public override string GetAttribute(string localName, string namespaceURI)
		{
			return this.impl.GetAttribute(localName, namespaceURI);
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00026B76 File Offset: 0x00024D76
		public override string GetAttribute(int i)
		{
			return this.impl.GetAttribute(i);
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00026B84 File Offset: 0x00024D84
		public override bool MoveToAttribute(string name)
		{
			return this.impl.MoveToAttribute(name);
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00026B92 File Offset: 0x00024D92
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			return this.impl.MoveToAttribute(localName, namespaceURI);
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00026BA1 File Offset: 0x00024DA1
		public override void MoveToAttribute(int i)
		{
			this.impl.MoveToAttribute(i);
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00026BAF File Offset: 0x00024DAF
		public override bool MoveToFirstAttribute()
		{
			return this.impl.MoveToFirstAttribute();
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00026BBC File Offset: 0x00024DBC
		public override bool MoveToNextAttribute()
		{
			return this.impl.MoveToNextAttribute();
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00026BC9 File Offset: 0x00024DC9
		public override bool MoveToElement()
		{
			return this.impl.MoveToElement();
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00026BD6 File Offset: 0x00024DD6
		public override bool ReadAttributeValue()
		{
			return this.impl.ReadAttributeValue();
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00026BE3 File Offset: 0x00024DE3
		public override bool Read()
		{
			return this.impl.Read();
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x00026BF0 File Offset: 0x00024DF0
		public override bool EOF
		{
			get
			{
				return this.impl.EOF;
			}
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00026BFD File Offset: 0x00024DFD
		public override void Close()
		{
			this.impl.Close();
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x00026C0A File Offset: 0x00024E0A
		public override ReadState ReadState
		{
			get
			{
				return this.impl.ReadState;
			}
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00026C17 File Offset: 0x00024E17
		public override void Skip()
		{
			this.impl.Skip();
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x00026C24 File Offset: 0x00024E24
		public override XmlNameTable NameTable
		{
			get
			{
				return this.impl.NameTable;
			}
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00026C34 File Offset: 0x00024E34
		public override string LookupNamespace(string prefix)
		{
			string text = this.impl.LookupNamespace(prefix);
			if (text != null && text.Length == 0)
			{
				text = null;
			}
			return text;
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x0001222F File Offset: 0x0001042F
		public override bool CanResolveEntity
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00026C5C File Offset: 0x00024E5C
		public override void ResolveEntity()
		{
			this.impl.ResolveEntity();
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x0001222F File Offset: 0x0001042F
		public override bool CanReadBinaryContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00026C69 File Offset: 0x00024E69
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			return this.impl.ReadContentAsBase64(buffer, index, count);
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00026C79 File Offset: 0x00024E79
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			return this.impl.ReadElementContentAsBase64(buffer, index, count);
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00026C89 File Offset: 0x00024E89
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			return this.impl.ReadContentAsBinHex(buffer, index, count);
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00026C99 File Offset: 0x00024E99
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			return this.impl.ReadElementContentAsBinHex(buffer, index, count);
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x0000D1C5 File Offset: 0x0000B3C5
		public override bool CanReadValueChunk
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00026CA9 File Offset: 0x00024EA9
		public override string ReadString()
		{
			this.impl.MoveOffEntityReference();
			return base.ReadString();
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x0001222F File Offset: 0x0001042F
		public bool HasLineInfo()
		{
			return true;
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x00026CBC File Offset: 0x00024EBC
		public int LineNumber
		{
			get
			{
				return this.impl.LineNumber;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x00026CC9 File Offset: 0x00024EC9
		public int LinePosition
		{
			get
			{
				return this.impl.LinePosition;
			}
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00026CD6 File Offset: 0x00024ED6
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.impl.GetNamespacesInScope(scope);
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00026CE4 File Offset: 0x00024EE4
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this.impl.LookupNamespace(prefix);
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00026CF2 File Offset: 0x00024EF2
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this.impl.LookupPrefix(namespaceName);
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00026CD6 File Offset: 0x00024ED6
		public IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.impl.GetNamespacesInScope(scope);
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x00026D00 File Offset: 0x00024F00
		// (set) Token: 0x06000783 RID: 1923 RVA: 0x00026D0D File Offset: 0x00024F0D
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

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x00026D1B File Offset: 0x00024F1B
		// (set) Token: 0x06000785 RID: 1925 RVA: 0x00026D28 File Offset: 0x00024F28
		public bool Normalization
		{
			get
			{
				return this.impl.Normalization;
			}
			set
			{
				this.impl.Normalization = value;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x00026D36 File Offset: 0x00024F36
		public Encoding Encoding
		{
			get
			{
				return this.impl.Encoding;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x00026D43 File Offset: 0x00024F43
		// (set) Token: 0x06000788 RID: 1928 RVA: 0x00026D50 File Offset: 0x00024F50
		public WhitespaceHandling WhitespaceHandling
		{
			get
			{
				return this.impl.WhitespaceHandling;
			}
			set
			{
				this.impl.WhitespaceHandling = value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x00026D5E File Offset: 0x00024F5E
		// (set) Token: 0x0600078A RID: 1930 RVA: 0x00026D6E File Offset: 0x00024F6E
		[Obsolete("Use DtdProcessing property instead.")]
		public bool ProhibitDtd
		{
			get
			{
				return this.impl.DtdProcessing == DtdProcessing.Prohibit;
			}
			set
			{
				this.impl.DtdProcessing = (value ? DtdProcessing.Prohibit : DtdProcessing.Parse);
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x00026D82 File Offset: 0x00024F82
		// (set) Token: 0x0600078C RID: 1932 RVA: 0x00026D8F File Offset: 0x00024F8F
		public DtdProcessing DtdProcessing
		{
			get
			{
				return this.impl.DtdProcessing;
			}
			set
			{
				this.impl.DtdProcessing = value;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x00026D9D File Offset: 0x00024F9D
		// (set) Token: 0x0600078E RID: 1934 RVA: 0x00026DAA File Offset: 0x00024FAA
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

		// Token: 0x1700011A RID: 282
		// (set) Token: 0x0600078F RID: 1935 RVA: 0x00026DB8 File Offset: 0x00024FB8
		public XmlResolver XmlResolver
		{
			set
			{
				this.impl.XmlResolver = value;
			}
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00026DC6 File Offset: 0x00024FC6
		public void ResetState()
		{
			this.impl.ResetState();
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00026DD3 File Offset: 0x00024FD3
		public TextReader GetRemainder()
		{
			return this.impl.GetRemainder();
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00026DE0 File Offset: 0x00024FE0
		public int ReadChars(char[] buffer, int index, int count)
		{
			return this.impl.ReadChars(buffer, index, count);
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00026DF0 File Offset: 0x00024FF0
		public int ReadBase64(byte[] array, int offset, int len)
		{
			return this.impl.ReadBase64(array, offset, len);
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00026E00 File Offset: 0x00025000
		public int ReadBinHex(byte[] array, int offset, int len)
		{
			return this.impl.ReadBinHex(array, offset, len);
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x00026E10 File Offset: 0x00025010
		internal XmlTextReaderImpl Impl
		{
			get
			{
				return this.impl;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x00026E18 File Offset: 0x00025018
		internal override XmlNamespaceManager NamespaceManager
		{
			get
			{
				return this.impl.NamespaceManager;
			}
		}

		// Token: 0x1700011D RID: 285
		// (set) Token: 0x06000797 RID: 1943 RVA: 0x00026E25 File Offset: 0x00025025
		internal bool XmlValidatingReaderCompatibilityMode
		{
			set
			{
				this.impl.XmlValidatingReaderCompatibilityMode = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x00026E33 File Offset: 0x00025033
		internal override IDtdInfo DtdInfo
		{
			get
			{
				return this.impl.DtdInfo;
			}
		}

		// Token: 0x04000917 RID: 2327
		private XmlTextReaderImpl impl;
	}
}
