using System;

namespace Steamworks
{
	// Token: 0x0200015B RID: 347
	[Serializable]
	public struct SteamAPICall_t : IEquatable<SteamAPICall_t>, IComparable<SteamAPICall_t>
	{
		// Token: 0x06000875 RID: 2165 RVA: 0x0000A9E5 File Offset: 0x00008BE5
		public SteamAPICall_t(ulong value)
		{
			this.m_SteamAPICall = value;
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x0000A9EE File Offset: 0x00008BEE
		public override string ToString()
		{
			return this.m_SteamAPICall.ToString();
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x0000A9FB File Offset: 0x00008BFB
		public override bool Equals(object other)
		{
			return other is SteamAPICall_t && this == (SteamAPICall_t)other;
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x0000AA18 File Offset: 0x00008C18
		public override int GetHashCode()
		{
			return this.m_SteamAPICall.GetHashCode();
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0000AA25 File Offset: 0x00008C25
		public static bool operator ==(SteamAPICall_t x, SteamAPICall_t y)
		{
			return x.m_SteamAPICall == y.m_SteamAPICall;
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0000AA35 File Offset: 0x00008C35
		public static bool operator !=(SteamAPICall_t x, SteamAPICall_t y)
		{
			return !(x == y);
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0000AA41 File Offset: 0x00008C41
		public static explicit operator SteamAPICall_t(ulong value)
		{
			return new SteamAPICall_t(value);
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0000AA49 File Offset: 0x00008C49
		public static explicit operator ulong(SteamAPICall_t that)
		{
			return that.m_SteamAPICall;
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0000AA51 File Offset: 0x00008C51
		public bool Equals(SteamAPICall_t other)
		{
			return this.m_SteamAPICall == other.m_SteamAPICall;
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0000AA61 File Offset: 0x00008C61
		public int CompareTo(SteamAPICall_t other)
		{
			return this.m_SteamAPICall.CompareTo(other.m_SteamAPICall);
		}

		// Token: 0x040007A5 RID: 1957
		public static readonly SteamAPICall_t Invalid = new SteamAPICall_t(0UL);

		// Token: 0x040007A6 RID: 1958
		public ulong m_SteamAPICall;
	}
}
