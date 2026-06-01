using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x0200070C RID: 1804
	public enum NetBiosNodeType
	{
		// Token: 0x040021FB RID: 8699
		Unknown,
		// Token: 0x040021FC RID: 8700
		Broadcast,
		// Token: 0x040021FD RID: 8701
		Peer2Peer,
		// Token: 0x040021FE RID: 8702
		Mixed = 4,
		// Token: 0x040021FF RID: 8703
		Hybrid = 8
	}
}
