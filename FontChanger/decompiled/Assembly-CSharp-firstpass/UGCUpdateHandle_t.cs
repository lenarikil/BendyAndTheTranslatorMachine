using System;

namespace Steamworks
{
	// Token: 0x0200015D RID: 349
	[Serializable]
	public struct UGCUpdateHandle_t : IEquatable<UGCUpdateHandle_t>, IComparable<UGCUpdateHandle_t>
	{
		// Token: 0x0600088B RID: 2187 RVA: 0x0000AB1F File Offset: 0x00008D1F
		public UGCUpdateHandle_t(ulong value)
		{
			this.m_UGCUpdateHandle = value;
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x0000AB28 File Offset: 0x00008D28
		public override string ToString()
		{
			return this.m_UGCUpdateHandle.ToString();
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0000AB35 File Offset: 0x00008D35
		public override bool Equals(object other)
		{
			return other is UGCUpdateHandle_t && this == (UGCUpdateHandle_t)other;
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0000AB52 File Offset: 0x00008D52
		public override int GetHashCode()
		{
			return this.m_UGCUpdateHandle.GetHashCode();
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0000AB5F File Offset: 0x00008D5F
		public static bool operator ==(UGCUpdateHandle_t x, UGCUpdateHandle_t y)
		{
			return x.m_UGCUpdateHandle == y.m_UGCUpdateHandle;
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0000AB6F File Offset: 0x00008D6F
		public static bool operator !=(UGCUpdateHandle_t x, UGCUpdateHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0000AB7B File Offset: 0x00008D7B
		public static explicit operator UGCUpdateHandle_t(ulong value)
		{
			return new UGCUpdateHandle_t(value);
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0000AB83 File Offset: 0x00008D83
		public static explicit operator ulong(UGCUpdateHandle_t that)
		{
			return that.m_UGCUpdateHandle;
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0000AB8B File Offset: 0x00008D8B
		public bool Equals(UGCUpdateHandle_t other)
		{
			return this.m_UGCUpdateHandle == other.m_UGCUpdateHandle;
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0000AB9B File Offset: 0x00008D9B
		public int CompareTo(UGCUpdateHandle_t other)
		{
			return this.m_UGCUpdateHandle.CompareTo(other.m_UGCUpdateHandle);
		}

		// Token: 0x040007A9 RID: 1961
		public static readonly UGCUpdateHandle_t Invalid = new UGCUpdateHandle_t(ulong.MaxValue);

		// Token: 0x040007AA RID: 1962
		public ulong m_UGCUpdateHandle;
	}
}
