using System;

namespace Steamworks
{
	// Token: 0x02000151 RID: 337
	[Serializable]
	public struct SNetSocket_t : IEquatable<SNetSocket_t>, IComparable<SNetSocket_t>
	{
		// Token: 0x06000809 RID: 2057 RVA: 0x0000A3DE File Offset: 0x000085DE
		public SNetSocket_t(uint value)
		{
			this.m_SNetSocket = value;
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x0000A3E7 File Offset: 0x000085E7
		public override string ToString()
		{
			return this.m_SNetSocket.ToString();
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x0000A3F4 File Offset: 0x000085F4
		public override bool Equals(object other)
		{
			return other is SNetSocket_t && this == (SNetSocket_t)other;
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x0000A411 File Offset: 0x00008611
		public override int GetHashCode()
		{
			return this.m_SNetSocket.GetHashCode();
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0000A41E File Offset: 0x0000861E
		public static bool operator ==(SNetSocket_t x, SNetSocket_t y)
		{
			return x.m_SNetSocket == y.m_SNetSocket;
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x0000A42E File Offset: 0x0000862E
		public static bool operator !=(SNetSocket_t x, SNetSocket_t y)
		{
			return !(x == y);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0000A43A File Offset: 0x0000863A
		public static explicit operator SNetSocket_t(uint value)
		{
			return new SNetSocket_t(value);
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0000A442 File Offset: 0x00008642
		public static explicit operator uint(SNetSocket_t that)
		{
			return that.m_SNetSocket;
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x0000A44A File Offset: 0x0000864A
		public bool Equals(SNetSocket_t other)
		{
			return this.m_SNetSocket == other.m_SNetSocket;
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x0000A45A File Offset: 0x0000865A
		public int CompareTo(SNetSocket_t other)
		{
			return this.m_SNetSocket.CompareTo(other.m_SNetSocket);
		}

		// Token: 0x04000793 RID: 1939
		public uint m_SNetSocket;
	}
}
