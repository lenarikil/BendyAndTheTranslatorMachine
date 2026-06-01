using System;

namespace System.ComponentModel.Design
{
	// Token: 0x02000470 RID: 1136
	[Flags]
	public enum SelectionTypes
	{
		// Token: 0x040010DB RID: 4315
		Auto = 1,
		// Token: 0x040010DC RID: 4316
		[Obsolete("This value has been deprecated. Use SelectionTypes.Auto instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		Normal = 1,
		// Token: 0x040010DD RID: 4317
		Replace = 2,
		// Token: 0x040010DE RID: 4318
		[Obsolete("This value has been deprecated.  It is no longer supported. http://go.microsoft.com/fwlink/?linkid=14202")]
		MouseDown = 4,
		// Token: 0x040010DF RID: 4319
		[Obsolete("This value has been deprecated.  It is no longer supported. http://go.microsoft.com/fwlink/?linkid=14202")]
		MouseUp = 8,
		// Token: 0x040010E0 RID: 4320
		[Obsolete("This value has been deprecated. Use SelectionTypes.Primary instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		Click = 16,
		// Token: 0x040010E1 RID: 4321
		Primary = 16,
		// Token: 0x040010E2 RID: 4322
		Toggle = 32,
		// Token: 0x040010E3 RID: 4323
		Add = 64,
		// Token: 0x040010E4 RID: 4324
		Remove = 128,
		// Token: 0x040010E5 RID: 4325
		[Obsolete("This value has been deprecated. Use Enum class methods to determine valid values, or use a type converter. http://go.microsoft.com/fwlink/?linkid=14202")]
		Valid = 31
	}
}
