using System;

namespace Steamworks
{
	// Token: 0x0200014A RID: 330
	[Serializable]
	public struct HTTPRequestHandle : IEquatable<HTTPRequestHandle>, IComparable<HTTPRequestHandle>
	{
		// Token: 0x060007BF RID: 1983 RVA: 0x00009FBC File Offset: 0x000081BC
		public HTTPRequestHandle(uint value)
		{
			this.m_HTTPRequestHandle = value;
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00009FC5 File Offset: 0x000081C5
		public override string ToString()
		{
			return this.m_HTTPRequestHandle.ToString();
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00009FD2 File Offset: 0x000081D2
		public override bool Equals(object other)
		{
			return other is HTTPRequestHandle && this == (HTTPRequestHandle)other;
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x00009FEF File Offset: 0x000081EF
		public override int GetHashCode()
		{
			return this.m_HTTPRequestHandle.GetHashCode();
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x00009FFC File Offset: 0x000081FC
		public static bool operator ==(HTTPRequestHandle x, HTTPRequestHandle y)
		{
			return x.m_HTTPRequestHandle == y.m_HTTPRequestHandle;
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x0000A00C File Offset: 0x0000820C
		public static bool operator !=(HTTPRequestHandle x, HTTPRequestHandle y)
		{
			return !(x == y);
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x0000A018 File Offset: 0x00008218
		public static explicit operator HTTPRequestHandle(uint value)
		{
			return new HTTPRequestHandle(value);
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x0000A020 File Offset: 0x00008220
		public static explicit operator uint(HTTPRequestHandle that)
		{
			return that.m_HTTPRequestHandle;
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x0000A028 File Offset: 0x00008228
		public bool Equals(HTTPRequestHandle other)
		{
			return this.m_HTTPRequestHandle == other.m_HTTPRequestHandle;
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x0000A038 File Offset: 0x00008238
		public int CompareTo(HTTPRequestHandle other)
		{
			return this.m_HTTPRequestHandle.CompareTo(other.m_HTTPRequestHandle);
		}

		// Token: 0x04000787 RID: 1927
		public static readonly HTTPRequestHandle Invalid = new HTTPRequestHandle(0U);

		// Token: 0x04000788 RID: 1928
		public uint m_HTTPRequestHandle;
	}
}
