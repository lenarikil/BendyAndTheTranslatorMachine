using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000705 RID: 1797
	public abstract class TcpConnectionInformation
	{
		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06003998 RID: 14744
		public abstract IPEndPoint LocalEndPoint { get; }

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06003999 RID: 14745
		public abstract IPEndPoint RemoteEndPoint { get; }

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x0600399A RID: 14746
		public abstract TcpState State { get; }
	}
}
