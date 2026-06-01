using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000597 RID: 1431
	public class XmlSchemaAppInfo : XmlSchemaObject
	{
		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x060039CD RID: 14797 RVA: 0x0014BED5 File Offset: 0x0014A0D5
		// (set) Token: 0x060039CE RID: 14798 RVA: 0x0014BEDD File Offset: 0x0014A0DD
		[XmlAttribute("source", DataType = "anyURI")]
		public string Source
		{
			get
			{
				return this.source;
			}
			set
			{
				this.source = value;
			}
		}

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x060039CF RID: 14799 RVA: 0x0014BEE6 File Offset: 0x0014A0E6
		// (set) Token: 0x060039D0 RID: 14800 RVA: 0x0014BEEE File Offset: 0x0014A0EE
		[XmlText]
		[XmlAnyElement]
		public XmlNode[] Markup
		{
			get
			{
				return this.markup;
			}
			set
			{
				this.markup = value;
			}
		}

		// Token: 0x04002AD4 RID: 10964
		private string source;

		// Token: 0x04002AD5 RID: 10965
		private XmlNode[] markup;
	}
}
