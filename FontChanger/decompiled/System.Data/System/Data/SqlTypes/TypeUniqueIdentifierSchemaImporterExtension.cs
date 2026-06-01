using System;

namespace System.Data.SqlTypes
{
	// Token: 0x02000342 RID: 834
	public sealed class TypeUniqueIdentifierSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		// Token: 0x06002646 RID: 9798 RVA: 0x000AA53F File Offset: 0x000A873F
		public TypeUniqueIdentifierSchemaImporterExtension()
			: base("uniqueidentifier", "System.Data.SqlTypes.SqlGuid")
		{
		}
	}
}
