using System;

namespace Steamworks
{
	// Token: 0x0200013B RID: 315
	[Serializable]
	public struct servernetadr_t
	{
		// Token: 0x060006FB RID: 1787 RVA: 0x0000916E File Offset: 0x0000736E
		public void Init(uint ip, ushort usQueryPort, ushort usConnectionPort)
		{
			this.m_unIP = ip;
			this.m_usQueryPort = usQueryPort;
			this.m_usConnectionPort = usConnectionPort;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00009185 File Offset: 0x00007385
		public ushort GetQueryPort()
		{
			return this.m_usQueryPort;
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0000918D File Offset: 0x0000738D
		public void SetQueryPort(ushort usPort)
		{
			this.m_usQueryPort = usPort;
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00009196 File Offset: 0x00007396
		public ushort GetConnectionPort()
		{
			return this.m_usConnectionPort;
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0000919E File Offset: 0x0000739E
		public void SetConnectionPort(ushort usPort)
		{
			this.m_usConnectionPort = usPort;
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x000091A7 File Offset: 0x000073A7
		public uint GetIP()
		{
			return this.m_unIP;
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x000091AF File Offset: 0x000073AF
		public void SetIP(uint unIP)
		{
			this.m_unIP = unIP;
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x000091B8 File Offset: 0x000073B8
		public string GetConnectionAddressString()
		{
			return servernetadr_t.ToString(this.m_unIP, this.m_usConnectionPort);
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x000091CB File Offset: 0x000073CB
		public string GetQueryAddressString()
		{
			return servernetadr_t.ToString(this.m_unIP, this.m_usQueryPort);
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x000091E0 File Offset: 0x000073E0
		public static string ToString(uint unIP, ushort usPort)
		{
			return string.Format("{0}.{1}.{2}.{3}:{4}", new object[]
			{
				(ulong)(unIP >> 24) & 255UL,
				(ulong)(unIP >> 16) & 255UL,
				(ulong)(unIP >> 8) & 255UL,
				(ulong)unIP & 255UL,
				usPort
			});
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00009252 File Offset: 0x00007452
		public static bool operator <(servernetadr_t x, servernetadr_t y)
		{
			return x.m_unIP < y.m_unIP || (x.m_unIP == y.m_unIP && x.m_usQueryPort < y.m_usQueryPort);
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00009282 File Offset: 0x00007482
		public static bool operator >(servernetadr_t x, servernetadr_t y)
		{
			return x.m_unIP > y.m_unIP || (x.m_unIP == y.m_unIP && x.m_usQueryPort > y.m_usQueryPort);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x000092B2 File Offset: 0x000074B2
		public override bool Equals(object other)
		{
			return other is servernetadr_t && this == (servernetadr_t)other;
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x000092CF File Offset: 0x000074CF
		public override int GetHashCode()
		{
			return this.m_unIP.GetHashCode() + this.m_usQueryPort.GetHashCode() + this.m_usConnectionPort.GetHashCode();
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x000092F4 File Offset: 0x000074F4
		public static bool operator ==(servernetadr_t x, servernetadr_t y)
		{
			return x.m_unIP == y.m_unIP && x.m_usQueryPort == y.m_usQueryPort && x.m_usConnectionPort == y.m_usConnectionPort;
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00009322 File Offset: 0x00007522
		public static bool operator !=(servernetadr_t x, servernetadr_t y)
		{
			return !(x == y);
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0000932E File Offset: 0x0000752E
		public bool Equals(servernetadr_t other)
		{
			return this.m_unIP == other.m_unIP && this.m_usQueryPort == other.m_usQueryPort && this.m_usConnectionPort == other.m_usConnectionPort;
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x0000935C File Offset: 0x0000755C
		public int CompareTo(servernetadr_t other)
		{
			return this.m_unIP.CompareTo(other.m_unIP) + this.m_usQueryPort.CompareTo(other.m_usQueryPort) + this.m_usConnectionPort.CompareTo(other.m_usConnectionPort);
		}

		// Token: 0x0400076F RID: 1903
		private ushort m_usConnectionPort;

		// Token: 0x04000770 RID: 1904
		private ushort m_usQueryPort;

		// Token: 0x04000771 RID: 1905
		private uint m_unIP;
	}
}
