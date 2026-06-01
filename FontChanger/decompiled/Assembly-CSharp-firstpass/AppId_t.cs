using System;

namespace Steamworks
{
	// Token: 0x02000158 RID: 344
	[Serializable]
	public struct AppId_t : IEquatable<AppId_t>, IComparable<AppId_t>
	{
		// Token: 0x06000854 RID: 2132 RVA: 0x0000A80C File Offset: 0x00008A0C
		public AppId_t(uint value)
		{
			this.m_AppId = value;
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x0000A815 File Offset: 0x00008A15
		public override string ToString()
		{
			return this.m_AppId.ToString();
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x0000A822 File Offset: 0x00008A22
		public override bool Equals(object other)
		{
			return other is AppId_t && this == (AppId_t)other;
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x0000A83F File Offset: 0x00008A3F
		public override int GetHashCode()
		{
			return this.m_AppId.GetHashCode();
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x0000A84C File Offset: 0x00008A4C
		public static bool operator ==(AppId_t x, AppId_t y)
		{
			return x.m_AppId == y.m_AppId;
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x0000A85C File Offset: 0x00008A5C
		public static bool operator !=(AppId_t x, AppId_t y)
		{
			return !(x == y);
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x0000A868 File Offset: 0x00008A68
		public static explicit operator AppId_t(uint value)
		{
			return new AppId_t(value);
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x0000A870 File Offset: 0x00008A70
		public static explicit operator uint(AppId_t that)
		{
			return that.m_AppId;
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x0000A878 File Offset: 0x00008A78
		public bool Equals(AppId_t other)
		{
			return this.m_AppId == other.m_AppId;
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x0000A888 File Offset: 0x00008A88
		public int CompareTo(AppId_t other)
		{
			return this.m_AppId.CompareTo(other.m_AppId);
		}

		// Token: 0x0400079F RID: 1951
		public static readonly AppId_t Invalid = new AppId_t(622650U);

		// Token: 0x040007A0 RID: 1952
		public uint m_AppId;
	}
}
