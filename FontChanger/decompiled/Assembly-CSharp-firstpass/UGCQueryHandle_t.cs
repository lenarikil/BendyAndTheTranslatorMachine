using System;

namespace Steamworks
{
	// Token: 0x0200015C RID: 348
	[Serializable]
	public struct UGCQueryHandle_t : IEquatable<UGCQueryHandle_t>, IComparable<UGCQueryHandle_t>
	{
		// Token: 0x06000880 RID: 2176 RVA: 0x0000AA82 File Offset: 0x00008C82
		public UGCQueryHandle_t(ulong value)
		{
			this.m_UGCQueryHandle = value;
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0000AA8B File Offset: 0x00008C8B
		public override string ToString()
		{
			return this.m_UGCQueryHandle.ToString();
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x0000AA98 File Offset: 0x00008C98
		public override bool Equals(object other)
		{
			return other is UGCQueryHandle_t && this == (UGCQueryHandle_t)other;
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0000AAB5 File Offset: 0x00008CB5
		public override int GetHashCode()
		{
			return this.m_UGCQueryHandle.GetHashCode();
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0000AAC2 File Offset: 0x00008CC2
		public static bool operator ==(UGCQueryHandle_t x, UGCQueryHandle_t y)
		{
			return x.m_UGCQueryHandle == y.m_UGCQueryHandle;
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0000AAD2 File Offset: 0x00008CD2
		public static bool operator !=(UGCQueryHandle_t x, UGCQueryHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0000AADE File Offset: 0x00008CDE
		public static explicit operator UGCQueryHandle_t(ulong value)
		{
			return new UGCQueryHandle_t(value);
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0000AAE6 File Offset: 0x00008CE6
		public static explicit operator ulong(UGCQueryHandle_t that)
		{
			return that.m_UGCQueryHandle;
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x0000AAEE File Offset: 0x00008CEE
		public bool Equals(UGCQueryHandle_t other)
		{
			return this.m_UGCQueryHandle == other.m_UGCQueryHandle;
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0000AAFE File Offset: 0x00008CFE
		public int CompareTo(UGCQueryHandle_t other)
		{
			return this.m_UGCQueryHandle.CompareTo(other.m_UGCQueryHandle);
		}

		// Token: 0x040007A7 RID: 1959
		public static readonly UGCQueryHandle_t Invalid = new UGCQueryHandle_t(ulong.MaxValue);

		// Token: 0x040007A8 RID: 1960
		public ulong m_UGCQueryHandle;
	}
}
