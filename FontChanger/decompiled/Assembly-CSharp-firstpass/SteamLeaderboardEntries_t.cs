using System;

namespace Steamworks
{
	// Token: 0x0200015F RID: 351
	[Serializable]
	public struct SteamLeaderboardEntries_t : IEquatable<SteamLeaderboardEntries_t>, IComparable<SteamLeaderboardEntries_t>
	{
		// Token: 0x060008A1 RID: 2209 RVA: 0x0000AC59 File Offset: 0x00008E59
		public SteamLeaderboardEntries_t(ulong value)
		{
			this.m_SteamLeaderboardEntries = value;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x0000AC62 File Offset: 0x00008E62
		public override string ToString()
		{
			return this.m_SteamLeaderboardEntries.ToString();
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0000AC6F File Offset: 0x00008E6F
		public override bool Equals(object other)
		{
			return other is SteamLeaderboardEntries_t && this == (SteamLeaderboardEntries_t)other;
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x0000AC8C File Offset: 0x00008E8C
		public override int GetHashCode()
		{
			return this.m_SteamLeaderboardEntries.GetHashCode();
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0000AC99 File Offset: 0x00008E99
		public static bool operator ==(SteamLeaderboardEntries_t x, SteamLeaderboardEntries_t y)
		{
			return x.m_SteamLeaderboardEntries == y.m_SteamLeaderboardEntries;
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0000ACA9 File Offset: 0x00008EA9
		public static bool operator !=(SteamLeaderboardEntries_t x, SteamLeaderboardEntries_t y)
		{
			return !(x == y);
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0000ACB5 File Offset: 0x00008EB5
		public static explicit operator SteamLeaderboardEntries_t(ulong value)
		{
			return new SteamLeaderboardEntries_t(value);
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0000ACBD File Offset: 0x00008EBD
		public static explicit operator ulong(SteamLeaderboardEntries_t that)
		{
			return that.m_SteamLeaderboardEntries;
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0000ACC5 File Offset: 0x00008EC5
		public bool Equals(SteamLeaderboardEntries_t other)
		{
			return this.m_SteamLeaderboardEntries == other.m_SteamLeaderboardEntries;
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0000ACD5 File Offset: 0x00008ED5
		public int CompareTo(SteamLeaderboardEntries_t other)
		{
			return this.m_SteamLeaderboardEntries.CompareTo(other.m_SteamLeaderboardEntries);
		}

		// Token: 0x040007AD RID: 1965
		public ulong m_SteamLeaderboardEntries;
	}
}
