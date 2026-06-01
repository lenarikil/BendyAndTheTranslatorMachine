using System;

namespace Steamworks
{
	// Token: 0x02000154 RID: 340
	[Serializable]
	public struct UGCFileWriteStreamHandle_t : IEquatable<UGCFileWriteStreamHandle_t>, IComparable<UGCFileWriteStreamHandle_t>
	{
		// Token: 0x06000829 RID: 2089 RVA: 0x0000A5A7 File Offset: 0x000087A7
		public UGCFileWriteStreamHandle_t(ulong value)
		{
			this.m_UGCFileWriteStreamHandle = value;
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0000A5B0 File Offset: 0x000087B0
		public override string ToString()
		{
			return this.m_UGCFileWriteStreamHandle.ToString();
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x0000A5BD File Offset: 0x000087BD
		public override bool Equals(object other)
		{
			return other is UGCFileWriteStreamHandle_t && this == (UGCFileWriteStreamHandle_t)other;
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x0000A5DA File Offset: 0x000087DA
		public override int GetHashCode()
		{
			return this.m_UGCFileWriteStreamHandle.GetHashCode();
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x0000A5E7 File Offset: 0x000087E7
		public static bool operator ==(UGCFileWriteStreamHandle_t x, UGCFileWriteStreamHandle_t y)
		{
			return x.m_UGCFileWriteStreamHandle == y.m_UGCFileWriteStreamHandle;
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x0000A5F7 File Offset: 0x000087F7
		public static bool operator !=(UGCFileWriteStreamHandle_t x, UGCFileWriteStreamHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x0000A603 File Offset: 0x00008803
		public static explicit operator UGCFileWriteStreamHandle_t(ulong value)
		{
			return new UGCFileWriteStreamHandle_t(value);
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x0000A60B File Offset: 0x0000880B
		public static explicit operator ulong(UGCFileWriteStreamHandle_t that)
		{
			return that.m_UGCFileWriteStreamHandle;
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0000A613 File Offset: 0x00008813
		public bool Equals(UGCFileWriteStreamHandle_t other)
		{
			return this.m_UGCFileWriteStreamHandle == other.m_UGCFileWriteStreamHandle;
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0000A623 File Offset: 0x00008823
		public int CompareTo(UGCFileWriteStreamHandle_t other)
		{
			return this.m_UGCFileWriteStreamHandle.CompareTo(other.m_UGCFileWriteStreamHandle);
		}

		// Token: 0x04000798 RID: 1944
		public static readonly UGCFileWriteStreamHandle_t Invalid = new UGCFileWriteStreamHandle_t(ulong.MaxValue);

		// Token: 0x04000799 RID: 1945
		public ulong m_UGCFileWriteStreamHandle;
	}
}
