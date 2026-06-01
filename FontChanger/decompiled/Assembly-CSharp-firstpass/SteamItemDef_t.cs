using System;

namespace Steamworks
{
	// Token: 0x0200014C RID: 332
	[Serializable]
	public struct SteamItemDef_t : IEquatable<SteamItemDef_t>, IComparable<SteamItemDef_t>
	{
		// Token: 0x060007D5 RID: 2005 RVA: 0x0000A0F4 File Offset: 0x000082F4
		public SteamItemDef_t(int value)
		{
			this.m_SteamItemDef = value;
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0000A0FD File Offset: 0x000082FD
		public override string ToString()
		{
			return this.m_SteamItemDef.ToString();
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x0000A10A File Offset: 0x0000830A
		public override bool Equals(object other)
		{
			return other is SteamItemDef_t && this == (SteamItemDef_t)other;
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x0000A127 File Offset: 0x00008327
		public override int GetHashCode()
		{
			return this.m_SteamItemDef.GetHashCode();
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x0000A134 File Offset: 0x00008334
		public static bool operator ==(SteamItemDef_t x, SteamItemDef_t y)
		{
			return x.m_SteamItemDef == y.m_SteamItemDef;
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x0000A144 File Offset: 0x00008344
		public static bool operator !=(SteamItemDef_t x, SteamItemDef_t y)
		{
			return !(x == y);
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x0000A150 File Offset: 0x00008350
		public static explicit operator SteamItemDef_t(int value)
		{
			return new SteamItemDef_t(value);
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0000A158 File Offset: 0x00008358
		public static explicit operator int(SteamItemDef_t that)
		{
			return that.m_SteamItemDef;
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x0000A160 File Offset: 0x00008360
		public bool Equals(SteamItemDef_t other)
		{
			return this.m_SteamItemDef == other.m_SteamItemDef;
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x0000A170 File Offset: 0x00008370
		public int CompareTo(SteamItemDef_t other)
		{
			return this.m_SteamItemDef.CompareTo(other.m_SteamItemDef);
		}

		// Token: 0x0400078B RID: 1931
		public int m_SteamItemDef;
	}
}
