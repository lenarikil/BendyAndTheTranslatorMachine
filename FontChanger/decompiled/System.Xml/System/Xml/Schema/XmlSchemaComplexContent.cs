using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020005A0 RID: 1440
	public class XmlSchemaComplexContent : XmlSchemaContentModel
	{
		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06003A3B RID: 14907 RVA: 0x0014C88B File Offset: 0x0014AA8B
		// (set) Token: 0x06003A3C RID: 14908 RVA: 0x0014C893 File Offset: 0x0014AA93
		[XmlAttribute("mixed")]
		public bool IsMixed
		{
			get
			{
				return this.isMixed;
			}
			set
			{
				this.isMixed = value;
				this.hasMixedAttribute = true;
			}
		}

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06003A3D RID: 14909 RVA: 0x0014C8A3 File Offset: 0x0014AAA3
		// (set) Token: 0x06003A3E RID: 14910 RVA: 0x0014C8AB File Offset: 0x0014AAAB
		[XmlElement("restriction", typeof(XmlSchemaComplexContentRestriction))]
		[XmlElement("extension", typeof(XmlSchemaComplexContentExtension))]
		public override XmlSchemaContent Content
		{
			get
			{
				return this.content;
			}
			set
			{
				this.content = value;
			}
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06003A3F RID: 14911 RVA: 0x0014C8B4 File Offset: 0x0014AAB4
		[XmlIgnore]
		internal bool HasMixedAttribute
		{
			get
			{
				return this.hasMixedAttribute;
			}
		}

		// Token: 0x04002AF8 RID: 11000
		private XmlSchemaContent content;

		// Token: 0x04002AF9 RID: 11001
		private bool isMixed;

		// Token: 0x04002AFA RID: 11002
		private bool hasMixedAttribute;
	}
}
