using System;

namespace Steamworks
{
	// Token: 0x02000147 RID: 327
	[Serializable]
	public struct FriendsGroupID_t : IEquatable<FriendsGroupID_t>, IComparable<FriendsGroupID_t>
	{
		// Token: 0x0600079E RID: 1950 RVA: 0x00009DE8 File Offset: 0x00007FE8
		public FriendsGroupID_t(short value)
		{
			this.m_FriendsGroupID = value;
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00009DF1 File Offset: 0x00007FF1
		public override string ToString()
		{
			return this.m_FriendsGroupID.ToString();
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00009DFE File Offset: 0x00007FFE
		public override bool Equals(object other)
		{
			return other is FriendsGroupID_t && this == (FriendsGroupID_t)other;
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00009E1B File Offset: 0x0000801B
		public override int GetHashCode()
		{
			return this.m_FriendsGroupID.GetHashCode();
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x00009E28 File Offset: 0x00008028
		public static bool operator ==(FriendsGroupID_t x, FriendsGroupID_t y)
		{
			return x.m_FriendsGroupID == y.m_FriendsGroupID;
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x00009E38 File Offset: 0x00008038
		public static bool operator !=(FriendsGroupID_t x, FriendsGroupID_t y)
		{
			return !(x == y);
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x00009E44 File Offset: 0x00008044
		public static explicit operator FriendsGroupID_t(short value)
		{
			return new FriendsGroupID_t(value);
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00009E4C File Offset: 0x0000804C
		public static explicit operator short(FriendsGroupID_t that)
		{
			return that.m_FriendsGroupID;
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00009E54 File Offset: 0x00008054
		public bool Equals(FriendsGroupID_t other)
		{
			return this.m_FriendsGroupID == other.m_FriendsGroupID;
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x00009E64 File Offset: 0x00008064
		public int CompareTo(FriendsGroupID_t other)
		{
			return this.m_FriendsGroupID.CompareTo(other.m_FriendsGroupID);
		}

		// Token: 0x04000781 RID: 1921
		public static readonly FriendsGroupID_t Invalid = new FriendsGroupID_t(-1);

		// Token: 0x04000782 RID: 1922
		public short m_FriendsGroupID;
	}
}
