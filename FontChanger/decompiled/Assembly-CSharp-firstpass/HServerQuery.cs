using System;

namespace Steamworks
{
	// Token: 0x0200014F RID: 335
	[Serializable]
	public struct HServerQuery : IEquatable<HServerQuery>, IComparable<HServerQuery>
	{
		// Token: 0x060007F4 RID: 2036 RVA: 0x0000A2B3 File Offset: 0x000084B3
		public HServerQuery(int value)
		{
			this.m_HServerQuery = value;
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0000A2BC File Offset: 0x000084BC
		public override string ToString()
		{
			return this.m_HServerQuery.ToString();
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0000A2C9 File Offset: 0x000084C9
		public override bool Equals(object other)
		{
			return other is HServerQuery && this == (HServerQuery)other;
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0000A2E6 File Offset: 0x000084E6
		public override int GetHashCode()
		{
			return this.m_HServerQuery.GetHashCode();
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x0000A2F3 File Offset: 0x000084F3
		public static bool operator ==(HServerQuery x, HServerQuery y)
		{
			return x.m_HServerQuery == y.m_HServerQuery;
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0000A303 File Offset: 0x00008503
		public static bool operator !=(HServerQuery x, HServerQuery y)
		{
			return !(x == y);
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0000A30F File Offset: 0x0000850F
		public static explicit operator HServerQuery(int value)
		{
			return new HServerQuery(value);
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x0000A317 File Offset: 0x00008517
		public static explicit operator int(HServerQuery that)
		{
			return that.m_HServerQuery;
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0000A31F File Offset: 0x0000851F
		public bool Equals(HServerQuery other)
		{
			return this.m_HServerQuery == other.m_HServerQuery;
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0000A32F File Offset: 0x0000852F
		public int CompareTo(HServerQuery other)
		{
			return this.m_HServerQuery.CompareTo(other.m_HServerQuery);
		}

		// Token: 0x04000790 RID: 1936
		public static readonly HServerQuery Invalid = new HServerQuery(-1);

		// Token: 0x04000791 RID: 1937
		public int m_HServerQuery;
	}
}
