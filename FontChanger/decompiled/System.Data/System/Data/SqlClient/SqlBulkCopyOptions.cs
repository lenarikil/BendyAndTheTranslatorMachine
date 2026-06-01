using System;

namespace System.Data.SqlClient
{
	// Token: 0x020001AC RID: 428
	[Flags]
	public enum SqlBulkCopyOptions
	{
		// Token: 0x04000D66 RID: 3430
		Default = 0,
		// Token: 0x04000D67 RID: 3431
		KeepIdentity = 1,
		// Token: 0x04000D68 RID: 3432
		CheckConstraints = 2,
		// Token: 0x04000D69 RID: 3433
		TableLock = 4,
		// Token: 0x04000D6A RID: 3434
		KeepNulls = 8,
		// Token: 0x04000D6B RID: 3435
		FireTriggers = 16,
		// Token: 0x04000D6C RID: 3436
		UseInternalTransaction = 32,
		// Token: 0x04000D6D RID: 3437
		AllowEncryptedValueModifications = 64
	}
}
