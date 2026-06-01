using System;

namespace System.Data.SqlTypes
{
	// Token: 0x02000336 RID: 822
	public sealed class TypeNumericSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		// Token: 0x0600263A RID: 9786 RVA: 0x000AA466 File Offset: 0x000A8666
		public TypeNumericSchemaImporterExtension()
			: base("numeric", "System.Data.SqlTypes.SqlDecimal", false)
		{
		}
	}
}
