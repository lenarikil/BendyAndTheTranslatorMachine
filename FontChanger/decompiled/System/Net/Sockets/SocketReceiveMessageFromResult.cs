using System;

namespace System.Net.Sockets
{
	// Token: 0x020007C6 RID: 1990
	public struct SocketReceiveMessageFromResult
	{
		// Token: 0x04002615 RID: 9749
		public int ReceivedBytes;

		// Token: 0x04002616 RID: 9750
		public SocketFlags SocketFlags;

		// Token: 0x04002617 RID: 9751
		public EndPoint RemoteEndPoint;

		// Token: 0x04002618 RID: 9752
		public IPPacketInformation PacketInformation;
	}
}
