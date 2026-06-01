using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006F8 RID: 1784
	public abstract class NetworkInterface
	{
		// Token: 0x06003958 RID: 14680 RVA: 0x000C8807 File Offset: 0x000C6A07
		public static NetworkInterface[] GetAllNetworkInterfaces()
		{
			return SystemNetworkInterface.GetNetworkInterfaces();
		}

		// Token: 0x06003959 RID: 14681 RVA: 0x000C880E File Offset: 0x000C6A0E
		public static bool GetIsNetworkAvailable()
		{
			return SystemNetworkInterface.InternalGetIsNetworkAvailable();
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x0600395A RID: 14682 RVA: 0x000C8815 File Offset: 0x000C6A15
		public static int LoopbackInterfaceIndex
		{
			get
			{
				return SystemNetworkInterface.InternalLoopbackInterfaceIndex;
			}
		}

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x0600395B RID: 14683 RVA: 0x000C881C File Offset: 0x000C6A1C
		public static int IPv6LoopbackInterfaceIndex
		{
			get
			{
				return SystemNetworkInterface.InternalIPv6LoopbackInterfaceIndex;
			}
		}

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x0600395C RID: 14684 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual string Id
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x0600395D RID: 14685 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual string Name
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x0600395E RID: 14686 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual string Description
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600395F RID: 14687 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual IPInterfaceProperties GetIPProperties()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06003960 RID: 14688 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual IPv4InterfaceStatistics GetIPv4Statistics()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06003961 RID: 14689 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual IPInterfaceStatistics GetIPStatistics()
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06003962 RID: 14690 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual OperationalStatus OperationalStatus
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06003963 RID: 14691 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual long Speed
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06003964 RID: 14692 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual bool IsReceiveOnly
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06003965 RID: 14693 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual bool SupportsMulticast
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06003966 RID: 14694 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual PhysicalAddress GetPhysicalAddress()
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06003967 RID: 14695 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual NetworkInterfaceType NetworkInterfaceType
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06003968 RID: 14696 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual bool Supports(NetworkInterfaceComponent networkInterfaceComponent)
		{
			throw new NotImplementedException();
		}
	}
}
