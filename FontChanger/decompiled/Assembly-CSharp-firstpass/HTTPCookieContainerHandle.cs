using System;

namespace Steamworks
{
	// Token: 0x02000149 RID: 329
	[Serializable]
	public struct HTTPCookieContainerHandle : IEquatable<HTTPCookieContainerHandle>, IComparable<HTTPCookieContainerHandle>
	{
		// Token: 0x060007B4 RID: 1972 RVA: 0x00009F20 File Offset: 0x00008120
		public HTTPCookieContainerHandle(uint value)
		{
			this.m_HTTPCookieContainerHandle = value;
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00009F29 File Offset: 0x00008129
		public override string ToString()
		{
			return this.m_HTTPCookieContainerHandle.ToString();
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00009F36 File Offset: 0x00008136
		public override bool Equals(object other)
		{
			return other is HTTPCookieContainerHandle && this == (HTTPCookieContainerHandle)other;
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x00009F53 File Offset: 0x00008153
		public override int GetHashCode()
		{
			return this.m_HTTPCookieContainerHandle.GetHashCode();
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00009F60 File Offset: 0x00008160
		public static bool operator ==(HTTPCookieContainerHandle x, HTTPCookieContainerHandle y)
		{
			return x.m_HTTPCookieContainerHandle == y.m_HTTPCookieContainerHandle;
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00009F70 File Offset: 0x00008170
		public static bool operator !=(HTTPCookieContainerHandle x, HTTPCookieContainerHandle y)
		{
			return !(x == y);
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00009F7C File Offset: 0x0000817C
		public static explicit operator HTTPCookieContainerHandle(uint value)
		{
			return new HTTPCookieContainerHandle(value);
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00009F84 File Offset: 0x00008184
		public static explicit operator uint(HTTPCookieContainerHandle that)
		{
			return that.m_HTTPCookieContainerHandle;
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00009F8C File Offset: 0x0000818C
		public bool Equals(HTTPCookieContainerHandle other)
		{
			return this.m_HTTPCookieContainerHandle == other.m_HTTPCookieContainerHandle;
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00009F9C File Offset: 0x0000819C
		public int CompareTo(HTTPCookieContainerHandle other)
		{
			return this.m_HTTPCookieContainerHandle.CompareTo(other.m_HTTPCookieContainerHandle);
		}

		// Token: 0x04000785 RID: 1925
		public static readonly HTTPCookieContainerHandle Invalid = new HTTPCookieContainerHandle(0U);

		// Token: 0x04000786 RID: 1926
		public uint m_HTTPCookieContainerHandle;
	}
}
