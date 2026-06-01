using System;

namespace System.Data.SqlClient
{
	// Token: 0x02000213 RID: 531
	public enum SqlNotificationInfo
	{
		// Token: 0x040010AB RID: 4267
		Truncate,
		// Token: 0x040010AC RID: 4268
		Insert,
		// Token: 0x040010AD RID: 4269
		Update,
		// Token: 0x040010AE RID: 4270
		Delete,
		// Token: 0x040010AF RID: 4271
		Drop,
		// Token: 0x040010B0 RID: 4272
		Alter,
		// Token: 0x040010B1 RID: 4273
		Restart,
		// Token: 0x040010B2 RID: 4274
		Error,
		// Token: 0x040010B3 RID: 4275
		Query,
		// Token: 0x040010B4 RID: 4276
		Invalid,
		// Token: 0x040010B5 RID: 4277
		Options,
		// Token: 0x040010B6 RID: 4278
		Isolation,
		// Token: 0x040010B7 RID: 4279
		Expired,
		// Token: 0x040010B8 RID: 4280
		Resource,
		// Token: 0x040010B9 RID: 4281
		PreviousFire,
		// Token: 0x040010BA RID: 4282
		TemplateLimit,
		// Token: 0x040010BB RID: 4283
		Merge,
		// Token: 0x040010BC RID: 4284
		Unknown = -1,
		// Token: 0x040010BD RID: 4285
		AlreadyChanged = -2
	}
}
