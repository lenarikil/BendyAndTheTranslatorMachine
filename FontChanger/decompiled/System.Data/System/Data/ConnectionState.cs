using System;

namespace System.Data
{
	// Token: 0x020000A8 RID: 168
	[Flags]
	public enum ConnectionState
	{
		// Token: 0x04000777 RID: 1911
		Closed = 0,
		// Token: 0x04000778 RID: 1912
		Open = 1,
		// Token: 0x04000779 RID: 1913
		Connecting = 2,
		// Token: 0x0400077A RID: 1914
		Executing = 4,
		// Token: 0x0400077B RID: 1915
		Fetching = 8,
		// Token: 0x0400077C RID: 1916
		Broken = 16
	}
}
