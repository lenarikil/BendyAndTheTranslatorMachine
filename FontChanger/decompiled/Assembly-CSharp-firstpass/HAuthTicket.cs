using System;

namespace Steamworks
{
	// Token: 0x02000142 RID: 322
	[Serializable]
	public struct HAuthTicket : IEquatable<HAuthTicket>, IComparable<HAuthTicket>
	{
		// Token: 0x0600076B RID: 1899 RVA: 0x00009B10 File Offset: 0x00007D10
		public HAuthTicket(uint value)
		{
			this.m_HAuthTicket = value;
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00009B19 File Offset: 0x00007D19
		public override string ToString()
		{
			return this.m_HAuthTicket.ToString();
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00009B26 File Offset: 0x00007D26
		public override bool Equals(object other)
		{
			return other is HAuthTicket && this == (HAuthTicket)other;
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00009B43 File Offset: 0x00007D43
		public override int GetHashCode()
		{
			return this.m_HAuthTicket.GetHashCode();
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00009B50 File Offset: 0x00007D50
		public static bool operator ==(HAuthTicket x, HAuthTicket y)
		{
			return x.m_HAuthTicket == y.m_HAuthTicket;
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00009B60 File Offset: 0x00007D60
		public static bool operator !=(HAuthTicket x, HAuthTicket y)
		{
			return !(x == y);
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00009B6C File Offset: 0x00007D6C
		public static explicit operator HAuthTicket(uint value)
		{
			return new HAuthTicket(value);
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00009B74 File Offset: 0x00007D74
		public static explicit operator uint(HAuthTicket that)
		{
			return that.m_HAuthTicket;
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00009B7C File Offset: 0x00007D7C
		public bool Equals(HAuthTicket other)
		{
			return this.m_HAuthTicket == other.m_HAuthTicket;
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00009B8C File Offset: 0x00007D8C
		public int CompareTo(HAuthTicket other)
		{
			return this.m_HAuthTicket.CompareTo(other.m_HAuthTicket);
		}

		// Token: 0x0400077B RID: 1915
		public static readonly HAuthTicket Invalid = new HAuthTicket(0U);

		// Token: 0x0400077C RID: 1916
		public uint m_HAuthTicket;
	}
}
