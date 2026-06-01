using System;

namespace Steamworks
{
	// Token: 0x0200013D RID: 317
	[Serializable]
	public struct HSteamUser : IEquatable<HSteamUser>, IComparable<HSteamUser>
	{
		// Token: 0x06000717 RID: 1815 RVA: 0x00009422 File Offset: 0x00007622
		public HSteamUser(int value)
		{
			this.m_HSteamUser = value;
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x0000942B File Offset: 0x0000762B
		public override string ToString()
		{
			return this.m_HSteamUser.ToString();
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00009438 File Offset: 0x00007638
		public override bool Equals(object other)
		{
			return other is HSteamUser && this == (HSteamUser)other;
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00009455 File Offset: 0x00007655
		public override int GetHashCode()
		{
			return this.m_HSteamUser.GetHashCode();
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00009462 File Offset: 0x00007662
		public static bool operator ==(HSteamUser x, HSteamUser y)
		{
			return x.m_HSteamUser == y.m_HSteamUser;
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00009472 File Offset: 0x00007672
		public static bool operator !=(HSteamUser x, HSteamUser y)
		{
			return !(x == y);
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x0000947E File Offset: 0x0000767E
		public static explicit operator HSteamUser(int value)
		{
			return new HSteamUser(value);
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00009486 File Offset: 0x00007686
		public static explicit operator int(HSteamUser that)
		{
			return that.m_HSteamUser;
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0000948E File Offset: 0x0000768E
		public bool Equals(HSteamUser other)
		{
			return this.m_HSteamUser == other.m_HSteamUser;
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0000949E File Offset: 0x0000769E
		public int CompareTo(HSteamUser other)
		{
			return this.m_HSteamUser.CompareTo(other.m_HSteamUser);
		}

		// Token: 0x04000773 RID: 1907
		public int m_HSteamUser;
	}
}
