using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Xml.Schema;

namespace System.Xml.Serialization.Advanced
{
	// Token: 0x02000320 RID: 800
	public abstract class SchemaImporterExtension
	{
		// Token: 0x060020EF RID: 8431 RVA: 0x0001DA42 File Offset: 0x0001BC42
		public virtual string ImportSchemaType(string name, string ns, XmlSchemaObject context, XmlSchemas schemas, XmlSchemaImporter importer, CodeCompileUnit compileUnit, CodeNamespace mainNamespace, CodeGenerationOptions options, CodeDomProvider codeProvider)
		{
			return null;
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x0001DA42 File Offset: 0x0001BC42
		public virtual string ImportSchemaType(XmlSchemaType type, XmlSchemaObject context, XmlSchemas schemas, XmlSchemaImporter importer, CodeCompileUnit compileUnit, CodeNamespace mainNamespace, CodeGenerationOptions options, CodeDomProvider codeProvider)
		{
			return null;
		}

		// Token: 0x060020F1 RID: 8433 RVA: 0x0001DA42 File Offset: 0x0001BC42
		public virtual string ImportAnyElement(XmlSchemaAny any, bool mixed, XmlSchemas schemas, XmlSchemaImporter importer, CodeCompileUnit compileUnit, CodeNamespace mainNamespace, CodeGenerationOptions options, CodeDomProvider codeProvider)
		{
			return null;
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x0001DA42 File Offset: 0x0001BC42
		public virtual CodeExpression ImportDefaultValue(string value, string type)
		{
			return null;
		}
	}
}
