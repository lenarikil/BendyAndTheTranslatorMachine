using System;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x020002D0 RID: 720
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true)]
	public class XmlElementAttribute : Attribute
	{
		// Token: 0x06001BDC RID: 7132 RVA: 0x0009E5D8 File Offset: 0x0009C7D8
		public XmlElementAttribute()
		{
		}

		// Token: 0x06001BDD RID: 7133 RVA: 0x0009E5E7 File Offset: 0x0009C7E7
		public XmlElementAttribute(string elementName)
		{
			this.elementName = elementName;
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x0009E5FD File Offset: 0x0009C7FD
		public XmlElementAttribute(Type type)
		{
			this.type = type;
		}

		// Token: 0x06001BDF RID: 7135 RVA: 0x0009E613 File Offset: 0x0009C813
		public XmlElementAttribute(string elementName, Type type)
		{
			this.elementName = elementName;
			this.type = type;
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06001BE0 RID: 7136 RVA: 0x0009E630 File Offset: 0x0009C830
		// (set) Token: 0x06001BE1 RID: 7137 RVA: 0x0009E638 File Offset: 0x0009C838
		public Type Type
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06001BE2 RID: 7138 RVA: 0x0009E641 File Offset: 0x0009C841
		// (set) Token: 0x06001BE3 RID: 7139 RVA: 0x0009E657 File Offset: 0x0009C857
		public string ElementName
		{
			get
			{
				if (this.elementName != null)
				{
					return this.elementName;
				}
				return string.Empty;
			}
			set
			{
				this.elementName = value;
			}
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06001BE4 RID: 7140 RVA: 0x0009E660 File Offset: 0x0009C860
		// (set) Token: 0x06001BE5 RID: 7141 RVA: 0x0009E668 File Offset: 0x0009C868
		public string Namespace
		{
			get
			{
				return this.ns;
			}
			set
			{
				this.ns = value;
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06001BE6 RID: 7142 RVA: 0x0009E671 File Offset: 0x0009C871
		// (set) Token: 0x06001BE7 RID: 7143 RVA: 0x0009E687 File Offset: 0x0009C887
		public string DataType
		{
			get
			{
				if (this.dataType != null)
				{
					return this.dataType;
				}
				return string.Empty;
			}
			set
			{
				this.dataType = value;
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06001BE8 RID: 7144 RVA: 0x0009E690 File Offset: 0x0009C890
		// (set) Token: 0x06001BE9 RID: 7145 RVA: 0x0009E698 File Offset: 0x0009C898
		public bool IsNullable
		{
			get
			{
				return this.nullable;
			}
			set
			{
				this.nullable = value;
				this.nullableSpecified = true;
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06001BEA RID: 7146 RVA: 0x0009E6A8 File Offset: 0x0009C8A8
		internal bool IsNullableSpecified
		{
			get
			{
				return this.nullableSpecified;
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06001BEB RID: 7147 RVA: 0x0009E6B0 File Offset: 0x0009C8B0
		// (set) Token: 0x06001BEC RID: 7148 RVA: 0x0009E6B8 File Offset: 0x0009C8B8
		public XmlSchemaForm Form
		{
			get
			{
				return this.form;
			}
			set
			{
				this.form = value;
			}
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06001BED RID: 7149 RVA: 0x0009E6C1 File Offset: 0x0009C8C1
		// (set) Token: 0x06001BEE RID: 7150 RVA: 0x0009E6C9 File Offset: 0x0009C8C9
		public int Order
		{
			get
			{
				return this.order;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(Res.GetString("Negative values are prohibited."), "Order");
				}
				this.order = value;
			}
		}

		// Token: 0x040019EB RID: 6635
		private string elementName;

		// Token: 0x040019EC RID: 6636
		private Type type;

		// Token: 0x040019ED RID: 6637
		private string ns;

		// Token: 0x040019EE RID: 6638
		private string dataType;

		// Token: 0x040019EF RID: 6639
		private bool nullable;

		// Token: 0x040019F0 RID: 6640
		private bool nullableSpecified;

		// Token: 0x040019F1 RID: 6641
		private XmlSchemaForm form;

		// Token: 0x040019F2 RID: 6642
		private int order = -1;
	}
}
