using System;

namespace Steamworks
{
	// Token: 0x02000150 RID: 336
	[Serializable]
	public struct SNetListenSocket_t : IEquatable<SNetListenSocket_t>, IComparable<SNetListenSocket_t>
	{
		// Token: 0x060007FF RID: 2047 RVA: 0x0000A34F File Offset: 0x0000854F
		public SNetListenSocket_t(uint value)
		{
			this.m_SNetListenSocket = value;
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x0000A358 File Offset: 0x00008558
		public override string ToString()
		{
			return this.m_SNetListenSocket.ToString();
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0000A365 File Offset: 0x00008565
		public override bool Equals(object other)
		{
			return other is SNetListenSocket_t && this == (SNetListenSocket_t)other;
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x0000A382 File Offset: 0x00008582
		public override int GetHashCode()
		{
			return this.m_SNetListenSocket.GetHashCode();
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0000A38F File Offset: 0x0000858F
		public static bool operator ==(SNetListenSocket_t x, SNetListenSocket_t y)
		{
			return x.m_SNetListenSocket == y.m_SNetListenSocket;
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x0000A39F File Offset: 0x0000859F
		public static bool operator !=(SNetListenSocket_t x, SNetListenSocket_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x0000A3AB File Offset: 0x000085AB
		public static explicit operator SNetListenSocket_t(uint value)
		{
			return new SNetListenSocket_t(value);
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x0000A3B3 File Offset: 0x000085B3
		public static explicit operator uint(SNetListenSocket_t that)
		{
			return that.m_SNetListenSocket;
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0000A3BB File Offset: 0x000085BB
		public bool Equals(SNetListenSocket_t other)
		{
			return this.m_SNetListenSocket == other.m_SNetListenSocket;
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x0000A3CB File Offset: 0x000085CB
		public int CompareTo(SNetListenSocket_t other)
		{
			return this.m_SNetListenSocket.CompareTo(other.m_SNetListenSocket);
		}

		// Token: 0x04000792 RID: 1938
		public uint m_SNetListenSocket;
	}
}
