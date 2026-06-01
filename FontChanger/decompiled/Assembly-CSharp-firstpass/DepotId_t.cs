using System;

namespace Steamworks
{
	// Token: 0x02000159 RID: 345
	[Serializable]
	public struct DepotId_t : IEquatable<DepotId_t>, IComparable<DepotId_t>
	{
		// Token: 0x0600085F RID: 2143 RVA: 0x0000A8AC File Offset: 0x00008AAC
		public DepotId_t(uint value)
		{
			this.m_DepotId = value;
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x0000A8B5 File Offset: 0x00008AB5
		public override string ToString()
		{
			return this.m_DepotId.ToString();
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x0000A8C2 File Offset: 0x00008AC2
		public override bool Equals(object other)
		{
			return other is DepotId_t && this == (DepotId_t)other;
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x0000A8DF File Offset: 0x00008ADF
		public override int GetHashCode()
		{
			return this.m_DepotId.GetHashCode();
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0000A8EC File Offset: 0x00008AEC
		public static bool operator ==(DepotId_t x, DepotId_t y)
		{
			return x.m_DepotId == y.m_DepotId;
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x0000A8FC File Offset: 0x00008AFC
		public static bool operator !=(DepotId_t x, DepotId_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x0000A908 File Offset: 0x00008B08
		public static explicit operator DepotId_t(uint value)
		{
			return new DepotId_t(value);
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x0000A910 File Offset: 0x00008B10
		public static explicit operator uint(DepotId_t that)
		{
			return that.m_DepotId;
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x0000A918 File Offset: 0x00008B18
		public bool Equals(DepotId_t other)
		{
			return this.m_DepotId == other.m_DepotId;
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0000A928 File Offset: 0x00008B28
		public int CompareTo(DepotId_t other)
		{
			return this.m_DepotId.CompareTo(other.m_DepotId);
		}

		// Token: 0x040007A1 RID: 1953
		public static readonly DepotId_t Invalid = new DepotId_t(0U);

		// Token: 0x040007A2 RID: 1954
		public uint m_DepotId;
	}
}
