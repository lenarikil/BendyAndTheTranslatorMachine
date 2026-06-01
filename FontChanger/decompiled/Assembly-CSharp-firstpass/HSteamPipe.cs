using System;

namespace Steamworks
{
	// Token: 0x0200013C RID: 316
	[Serializable]
	public struct HSteamPipe : IEquatable<HSteamPipe>, IComparable<HSteamPipe>
	{
		// Token: 0x0600070D RID: 1805 RVA: 0x00009393 File Offset: 0x00007593
		public HSteamPipe(int value)
		{
			this.m_HSteamPipe = value;
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x0000939C File Offset: 0x0000759C
		public override string ToString()
		{
			return this.m_HSteamPipe.ToString();
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x000093A9 File Offset: 0x000075A9
		public override bool Equals(object other)
		{
			return other is HSteamPipe && this == (HSteamPipe)other;
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x000093C6 File Offset: 0x000075C6
		public override int GetHashCode()
		{
			return this.m_HSteamPipe.GetHashCode();
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x000093D3 File Offset: 0x000075D3
		public static bool operator ==(HSteamPipe x, HSteamPipe y)
		{
			return x.m_HSteamPipe == y.m_HSteamPipe;
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x000093E3 File Offset: 0x000075E3
		public static bool operator !=(HSteamPipe x, HSteamPipe y)
		{
			return !(x == y);
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x000093EF File Offset: 0x000075EF
		public static explicit operator HSteamPipe(int value)
		{
			return new HSteamPipe(value);
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x000093F7 File Offset: 0x000075F7
		public static explicit operator int(HSteamPipe that)
		{
			return that.m_HSteamPipe;
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x000093FF File Offset: 0x000075FF
		public bool Equals(HSteamPipe other)
		{
			return this.m_HSteamPipe == other.m_HSteamPipe;
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x0000940F File Offset: 0x0000760F
		public int CompareTo(HSteamPipe other)
		{
			return this.m_HSteamPipe.CompareTo(other.m_HSteamPipe);
		}

		// Token: 0x04000772 RID: 1906
		public int m_HSteamPipe;
	}
}
