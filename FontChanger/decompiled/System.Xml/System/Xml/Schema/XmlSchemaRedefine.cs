using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020005D7 RID: 1495
	public class XmlSchemaRedefine : XmlSchemaExternal
	{
		// Token: 0x06003BDA RID: 15322 RVA: 0x0014EF63 File Offset: 0x0014D163
		public XmlSchemaRedefine()
		{
			base.Compositor = Compositor.Redefine;
		}

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x06003BDB RID: 15323 RVA: 0x0014EF9E File Offset: 0x0014D19E
		[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
		[XmlElement("annotation", typeof(XmlSchemaAnnotation))]
		[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroup))]
		[XmlElement("complexType", typeof(XmlSchemaComplexType))]
		[XmlElement("group", typeof(XmlSchemaGroup))]
		public XmlSchemaObjectCollection Items
		{
			get
			{
				return this.items;
			}
		}

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x06003BDC RID: 15324 RVA: 0x0014EFA6 File Offset: 0x0014D1A6
		[XmlIgnore]
		public XmlSchemaObjectTable AttributeGroups
		{
			get
			{
				return this.attributeGroups;
			}
		}

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x06003BDD RID: 15325 RVA: 0x0014EFAE File Offset: 0x0014D1AE
		[XmlIgnore]
		public XmlSchemaObjectTable SchemaTypes
		{
			get
			{
				return this.types;
			}
		}

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x06003BDE RID: 15326 RVA: 0x0014EFB6 File Offset: 0x0014D1B6
		[XmlIgnore]
		public XmlSchemaObjectTable Groups
		{
			get
			{
				return this.groups;
			}
		}

		// Token: 0x06003BDF RID: 15327 RVA: 0x0014EFBE File Offset: 0x0014D1BE
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
			this.items.Add(annotation);
		}

		// Token: 0x04002BA3 RID: 11171
		private XmlSchemaObjectCollection items = new XmlSchemaObjectCollection();

		// Token: 0x04002BA4 RID: 11172
		private XmlSchemaObjectTable attributeGroups = new XmlSchemaObjectTable();

		// Token: 0x04002BA5 RID: 11173
		private XmlSchemaObjectTable types = new XmlSchemaObjectTable();

		// Token: 0x04002BA6 RID: 11174
		private XmlSchemaObjectTable groups = new XmlSchemaObjectTable();
	}
}
