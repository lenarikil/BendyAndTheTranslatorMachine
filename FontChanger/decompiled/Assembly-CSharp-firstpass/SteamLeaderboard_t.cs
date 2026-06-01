using System;

namespace Steamworks
{
	// Token: 0x02000160 RID: 352
	[Serializable]
	public struct SteamLeaderboard_t : IEquatable<SteamLeaderboard_t>, IComparable<SteamLeaderboard_t>
	{
		// Token: 0x060008AB RID: 2219 RVA: 0x0000ACE8 File Offset: 0x00008EE8
		public SteamLeaderboard_t(ulong value)
		{
			this.m_SteamLeaderboard = value;
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0000ACF1 File Offset: 0x00008EF1
		public override string ToString()
		{
			return this.m_SteamLeaderboard.ToString();
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x0000ACFE File Offset: 0x00008EFE
		public override bool Equals(object other)
		{
			return other is SteamLeaderboard_t && this == (SteamLeaderboard_t)other;
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0000AD1B File Offset: 0x00008F1B
		public override int GetHashCode()
		{
			return this.m_SteamLeaderboard.GetHashCode();
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x0000AD28 File Offset: 0x00008F28
		public static bool operator ==(SteamLeaderboard_t x, SteamLeaderboard_t y)
		{
			return x.m_SteamLeaderboard == y.m_SteamLeaderboard;
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x0000AD38 File Offset: 0x00008F38
		public static bool operator !=(SteamLeaderboard_t x, SteamLeaderboard_t y)
		{
			return !(x == y);
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0000AD44 File Offset: 0x00008F44
		public static explicit operator SteamLeaderboard_t(ulong value)
		{
			return new SteamLeaderboard_t(value);
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x0000AD4C File Offset: 0x00008F4C
		public static explicit operator ulong(SteamLeaderboard_t that)
		{
			return that.m_SteamLeaderboard;
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x0000AD54 File Offset: 0x00008F54
		public bool Equals(SteamLeaderboard_t other)
		{
			return this.m_SteamLeaderboard == other.m_SteamLeaderboard;
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x0000AD64 File Offset: 0x00008F64
		public int CompareTo(SteamLeaderboard_t other)
		{
			return this.m_SteamLeaderboard.CompareTo(other.m_SteamLeaderboard);
		}

		// Token: 0x040007AE RID: 1966
		public ulong m_SteamLeaderboard;
	}
}
