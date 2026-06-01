using System;

namespace Steamworks
{
	// Token: 0x0200014B RID: 331
	[Serializable]
	public struct SteamInventoryResult_t : IEquatable<SteamInventoryResult_t>, IComparable<SteamInventoryResult_t>
	{
		// Token: 0x060007CA RID: 1994 RVA: 0x0000A058 File Offset: 0x00008258
		public SteamInventoryResult_t(int value)
		{
			this.m_SteamInventoryResult = value;
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x0000A061 File Offset: 0x00008261
		public override string ToString()
		{
			return this.m_SteamInventoryResult.ToString();
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x0000A06E File Offset: 0x0000826E
		public override bool Equals(object other)
		{
			return other is SteamInventoryResult_t && this == (SteamInventoryResult_t)other;
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x0000A08B File Offset: 0x0000828B
		public override int GetHashCode()
		{
			return this.m_SteamInventoryResult.GetHashCode();
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x0000A098 File Offset: 0x00008298
		public static bool operator ==(SteamInventoryResult_t x, SteamInventoryResult_t y)
		{
			return x.m_SteamInventoryResult == y.m_SteamInventoryResult;
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x0000A0A8 File Offset: 0x000082A8
		public static bool operator !=(SteamInventoryResult_t x, SteamInventoryResult_t y)
		{
			return !(x == y);
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x0000A0B4 File Offset: 0x000082B4
		public static explicit operator SteamInventoryResult_t(int value)
		{
			return new SteamInventoryResult_t(value);
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x0000A0BC File Offset: 0x000082BC
		public static explicit operator int(SteamInventoryResult_t that)
		{
			return that.m_SteamInventoryResult;
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x0000A0C4 File Offset: 0x000082C4
		public bool Equals(SteamInventoryResult_t other)
		{
			return this.m_SteamInventoryResult == other.m_SteamInventoryResult;
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x0000A0D4 File Offset: 0x000082D4
		public int CompareTo(SteamInventoryResult_t other)
		{
			return this.m_SteamInventoryResult.CompareTo(other.m_SteamInventoryResult);
		}

		// Token: 0x04000789 RID: 1929
		public static readonly SteamInventoryResult_t Invalid = new SteamInventoryResult_t(-1);

		// Token: 0x0400078A RID: 1930
		public int m_SteamInventoryResult;
	}
}
