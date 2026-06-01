using System;

namespace System.Data.Common
{
	// Token: 0x020003C0 RID: 960
	[Flags]
	public enum SupportedJoinOperators
	{
		// Token: 0x04001BE3 RID: 7139
		None = 0,
		// Token: 0x04001BE4 RID: 7140
		Inner = 1,
		// Token: 0x04001BE5 RID: 7141
		LeftOuter = 2,
		// Token: 0x04001BE6 RID: 7142
		RightOuter = 4,
		// Token: 0x04001BE7 RID: 7143
		FullOuter = 8
	}
}
