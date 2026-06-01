using System;

namespace System.Net.Sockets
{
	// Token: 0x020007A7 RID: 1959
	public struct IPPacketInformation
	{
		// Token: 0x06003E9F RID: 16031 RVA: 0x000D672A File Offset: 0x000D492A
		internal IPPacketInformation(IPAddress address, int networkInterface)
		{
			this.address = address;
			this.networkInterface = networkInterface;
		}

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x06003EA0 RID: 16032 RVA: 0x000D673A File Offset: 0x000D493A
		public IPAddress Address
		{
			get
			{
				return this.address;
			}
		}

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x06003EA1 RID: 16033 RVA: 0x000D6742 File Offset: 0x000D4942
		public int Interface
		{
			get
			{
				return this.networkInterface;
			}
		}

		// Token: 0x06003EA2 RID: 16034 RVA: 0x000D674A File Offset: 0x000D494A
		public static bool operator ==(IPPacketInformation packetInformation1, IPPacketInformation packetInformation2)
		{
			return packetInformation1.Equals(packetInformation2);
		}

		// Token: 0x06003EA3 RID: 16035 RVA: 0x000D675F File Offset: 0x000D495F
		public static bool operator !=(IPPacketInformation packetInformation1, IPPacketInformation packetInformation2)
		{
			return !packetInformation1.Equals(packetInformation2);
		}

		// Token: 0x06003EA4 RID: 16036 RVA: 0x000D6778 File Offset: 0x000D4978
		public override bool Equals(object comparand)
		{
			if (comparand == null)
			{
				return false;
			}
			if (!(comparand is IPPacketInformation))
			{
				return false;
			}
			IPPacketInformation ippacketInformation = (IPPacketInformation)comparand;
			return this.address.Equals(ippacketInformation.address) && this.networkInterface == ippacketInformation.networkInterface;
		}

		// Token: 0x06003EA5 RID: 16037 RVA: 0x000D67BF File Offset: 0x000D49BF
		public override int GetHashCode()
		{
			return this.address.GetHashCode() + this.networkInterface.GetHashCode();
		}

		// Token: 0x040024D4 RID: 9428
		private IPAddress address;

		// Token: 0x040024D5 RID: 9429
		private int networkInterface;
	}
}
