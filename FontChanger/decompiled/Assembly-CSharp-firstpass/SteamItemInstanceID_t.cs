using System;

namespace Steamworks
{
	// Token: 0x0200014D RID: 333
	[Serializable]
	public struct SteamItemInstanceID_t : IEquatable<SteamItemInstanceID_t>, IComparable<SteamItemInstanceID_t>
	{
		// Token: 0x060007DF RID: 2015 RVA: 0x0000A183 File Offset: 0x00008383
		public SteamItemInstanceID_t(ulong value)
		{
			this.m_SteamItemInstanceID = value;
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x0000A18C File Offset: 0x0000838C
		public override string ToString()
		{
			return this.m_SteamItemInstanceID.ToString();
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x0000A199 File Offset: 0x00008399
		public override bool Equals(object other)
		{
			return other is SteamItemInstanceID_t && this == (SteamItemInstanceID_t)other;
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x0000A1B6 File Offset: 0x000083B6
		public override int GetHashCode()
		{
			return this.m_SteamItemInstanceID.GetHashCode();
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x0000A1C3 File Offset: 0x000083C3
		public static bool operator ==(SteamItemInstanceID_t x, SteamItemInstanceID_t y)
		{
			return x.m_SteamItemInstanceID == y.m_SteamItemInstanceID;
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x0000A1D3 File Offset: 0x000083D3
		public static bool operator !=(SteamItemInstanceID_t x, SteamItemInstanceID_t y)
		{
			return !(x == y);
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x0000A1DF File Offset: 0x000083DF
		public static explicit operator SteamItemInstanceID_t(ulong value)
		{
			return new SteamItemInstanceID_t(value);
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0000A1E7 File Offset: 0x000083E7
		public static explicit operator ulong(SteamItemInstanceID_t that)
		{
			return that.m_SteamItemInstanceID;
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0000A1EF File Offset: 0x000083EF
		public bool Equals(SteamItemInstanceID_t other)
		{
			return this.m_SteamItemInstanceID == other.m_SteamItemInstanceID;
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x0000A1FF File Offset: 0x000083FF
		public int CompareTo(SteamItemInstanceID_t other)
		{
			return this.m_SteamItemInstanceID.CompareTo(other.m_SteamItemInstanceID);
		}

		// Token: 0x0400078C RID: 1932
		public static readonly SteamItemInstanceID_t Invalid = new SteamItemInstanceID_t(ulong.MaxValue);

		// Token: 0x0400078D RID: 1933
		public ulong m_SteamItemInstanceID;
	}
}
