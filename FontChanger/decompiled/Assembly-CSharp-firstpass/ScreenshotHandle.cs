using System;

namespace Steamworks
{
	// Token: 0x02000156 RID: 342
	[Serializable]
	public struct ScreenshotHandle : IEquatable<ScreenshotHandle>, IComparable<ScreenshotHandle>
	{
		// Token: 0x0600083F RID: 2111 RVA: 0x0000A6E1 File Offset: 0x000088E1
		public ScreenshotHandle(uint value)
		{
			this.m_ScreenshotHandle = value;
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0000A6EA File Offset: 0x000088EA
		public override string ToString()
		{
			return this.m_ScreenshotHandle.ToString();
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x0000A6F7 File Offset: 0x000088F7
		public override bool Equals(object other)
		{
			return other is ScreenshotHandle && this == (ScreenshotHandle)other;
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0000A714 File Offset: 0x00008914
		public override int GetHashCode()
		{
			return this.m_ScreenshotHandle.GetHashCode();
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x0000A721 File Offset: 0x00008921
		public static bool operator ==(ScreenshotHandle x, ScreenshotHandle y)
		{
			return x.m_ScreenshotHandle == y.m_ScreenshotHandle;
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0000A731 File Offset: 0x00008931
		public static bool operator !=(ScreenshotHandle x, ScreenshotHandle y)
		{
			return !(x == y);
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x0000A73D File Offset: 0x0000893D
		public static explicit operator ScreenshotHandle(uint value)
		{
			return new ScreenshotHandle(value);
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x0000A745 File Offset: 0x00008945
		public static explicit operator uint(ScreenshotHandle that)
		{
			return that.m_ScreenshotHandle;
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x0000A74D File Offset: 0x0000894D
		public bool Equals(ScreenshotHandle other)
		{
			return this.m_ScreenshotHandle == other.m_ScreenshotHandle;
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x0000A75D File Offset: 0x0000895D
		public int CompareTo(ScreenshotHandle other)
		{
			return this.m_ScreenshotHandle.CompareTo(other.m_ScreenshotHandle);
		}

		// Token: 0x0400079C RID: 1948
		public static readonly ScreenshotHandle Invalid = new ScreenshotHandle(0U);

		// Token: 0x0400079D RID: 1949
		public uint m_ScreenshotHandle;
	}
}
