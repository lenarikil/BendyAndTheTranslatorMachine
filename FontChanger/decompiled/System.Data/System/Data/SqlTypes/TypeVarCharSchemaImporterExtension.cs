using System;

namespace System.Data.SqlTypes
{
	// Token: 0x0200032E RID: 814
	public sealed class TypeVarCharSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		// Token: 0x06002632 RID: 9778 RVA: 0x000AA3CE File Offset: 0x000A85CE
		public TypeVarCharSchemaImporterExtension()
			: base("varchar", "System.Data.SqlTypes.SqlString", false)
		{
		}
	}
}
