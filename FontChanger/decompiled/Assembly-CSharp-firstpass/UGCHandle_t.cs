using System;

namespace Steamworks
{
	// Token: 0x02000155 RID: 341
	[Serializable]
	public struct UGCHandle_t : IEquatable<UGCHandle_t>, IComparable<UGCHandle_t>
	{
		// Token: 0x06000834 RID: 2100 RVA: 0x0000A644 File Offset: 0x00008844
		public UGCHandle_t(ulong value)
		{
			this.m_UGCHandle = value;
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x0000A64D File Offset: 0x0000884D
		public override string ToString()
		{
			return this.m_UGCHandle.ToString();
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x0000A65A File Offset: 0x0000885A
		public override bool Equals(object other)
		{
			return other is UGCHandle_t && this == (UGCHandle_t)other;
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x0000A677 File Offset: 0x00008877
		public override int GetHashCode()
		{
			return this.m_UGCHandle.GetHashCode();
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x0000A684 File Offset: 0x00008884
		public static bool operator ==(UGCHandle_t x, UGCHandle_t y)
		{
			return x.m_UGCHandle == y.m_UGCHandle;
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x0000A694 File Offset: 0x00008894
		public static bool operator !=(UGCHandle_t x, UGCHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x0000A6A0 File Offset: 0x000088A0
		public static explicit operator UGCHandle_t(ulong value)
		{
			return new UGCHandle_t(value);
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x0000A6A8 File Offset: 0x000088A8
		public static explicit operator ulong(UGCHandle_t that)
		{
			return that.m_UGCHandle;
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x0000A6B0 File Offset: 0x000088B0
		public bool Equals(UGCHandle_t other)
		{
			return this.m_UGCHandle == other.m_UGCHandle;
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x0000A6C0 File Offset: 0x000088C0
		public int CompareTo(UGCHandle_t other)
		{
			return this.m_UGCHandle.CompareTo(other.m_UGCHandle);
		}

		// Token: 0x0400079A RID: 1946
		public static readonly UGCHandle_t Invalid = new UGCHandle_t(ulong.MaxValue);

		// Token: 0x0400079B RID: 1947
		public ulong m_UGCHandle;
	}
}
