using System;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x020002C9 RID: 713
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
	public class XmlAttributeAttribute : Attribute
	{
		// Token: 0x06001B1A RID: 6938 RVA: 0x000021EA File Offset: 0x000003EA
		public XmlAttributeAttribute()
		{
		}

		// Token: 0x06001B1B RID: 6939 RVA: 0x0009B70A File Offset: 0x0009990A
		public XmlAttributeAttribute(string attributeName)
		{
			this.attributeName = attributeName;
		}

		// Token: 0x06001B1C RID: 6940 RVA: 0x0009B719 File Offset: 0x00099919
		public XmlAttributeAttribute(Type type)
		{
			this.type = type;
		}

		// Token: 0x06001B1D RID: 6941 RVA: 0x0009B728 File Offset: 0x00099928
		public XmlAttributeAttribute(string attributeName, Type type)
		{
			this.attributeName = attributeName;
			this.type = type;
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06001B1E RID: 6942 RVA: 0x0009B73E File Offset: 0x0009993E
		// (set) Token: 0x06001B1F RID: 6943 RVA: 0x0009B746 File Offset: 0x00099946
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

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06001B20 RID: 6944 RVA: 0x0009B74F File Offset: 0x0009994F
		// (set) Token: 0x06001B21 RID: 6945 RVA: 0x0009B765 File Offset: 0x00099965
		public string AttributeName
		{
			get
			{
				if (this.attributeName != null)
				{
					return this.attributeName;
				}
				return string.Empty;
			}
			set
			{
				this.attributeName = value;
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06001B22 RID: 6946 RVA: 0x0009B76E File Offset: 0x0009996E
		// (set) Token: 0x06001B23 RID: 6947 RVA: 0x0009B776 File Offset: 0x00099976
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

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06001B24 RID: 6948 RVA: 0x0009B77F File Offset: 0x0009997F
		// (set) Token: 0x06001B25 RID: 6949 RVA: 0x0009B795 File Offset: 0x00099995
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

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06001B26 RID: 6950 RVA: 0x0009B79E File Offset: 0x0009999E
		// (set) Token: 0x06001B27 RID: 6951 RVA: 0x0009B7A6 File Offset: 0x000999A6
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

		// Token: 0x040019C5 RID: 6597
		private string attributeName;

		// Token: 0x040019C6 RID: 6598
		private Type type;

		// Token: 0x040019C7 RID: 6599
		private string ns;

		// Token: 0x040019C8 RID: 6600
		private string dataType;

		// Token: 0x040019C9 RID: 6601
		private XmlSchemaForm form;
	}
}
