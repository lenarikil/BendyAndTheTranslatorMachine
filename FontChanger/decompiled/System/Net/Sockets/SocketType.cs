using System;

namespace System.Net.Sockets
{
	// Token: 0x020007B9 RID: 1977
	public enum SocketType
	{
		// Token: 0x040025B0 RID: 9648
		Stream = 1,
		// Token: 0x040025B1 RID: 9649
		Dgram,
		// Token: 0x040025B2 RID: 9650
		Raw,
		// Token: 0x040025B3 RID: 9651
		Rdm,
		// Token: 0x040025B4 RID: 9652
		Seqpacket,
		// Token: 0x040025B5 RID: 9653
		Unknown = -1
	}
}
