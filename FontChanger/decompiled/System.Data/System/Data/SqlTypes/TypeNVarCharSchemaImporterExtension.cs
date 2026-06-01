using System;

namespace System.Data.SqlTypes
{
	// Token: 0x0200032F RID: 815
	public sealed class TypeNVarCharSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		// Token: 0x06002633 RID: 9779 RVA: 0x000AA3E1 File Offset: 0x000A85E1
		public TypeNVarCharSchemaImporterExtension()
			: base("nvarchar", "System.Data.SqlTypes.SqlString", false)
		{
		}
	}
}
