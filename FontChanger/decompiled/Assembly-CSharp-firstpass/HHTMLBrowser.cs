using System;

namespace Steamworks
{
	// Token: 0x02000148 RID: 328
	[Serializable]
	public struct HHTMLBrowser : IEquatable<HHTMLBrowser>, IComparable<HHTMLBrowser>
	{
		// Token: 0x060007A9 RID: 1961 RVA: 0x00009E84 File Offset: 0x00008084
		public HHTMLBrowser(uint value)
		{
			this.m_HHTMLBrowser = value;
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00009E8D File Offset: 0x0000808D
		public override string ToString()
		{
			return this.m_HHTMLBrowser.ToString();
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00009E9A File Offset: 0x0000809A
		public override bool Equals(object other)
		{
			return other is HHTMLBrowser && this == (HHTMLBrowser)other;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00009EB7 File Offset: 0x000080B7
		public override int GetHashCode()
		{
			return this.m_HHTMLBrowser.GetHashCode();
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00009EC4 File Offset: 0x000080C4
		public static bool operator ==(HHTMLBrowser x, HHTMLBrowser y)
		{
			return x.m_HHTMLBrowser == y.m_HHTMLBrowser;
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00009ED4 File Offset: 0x000080D4
		public static bool operator !=(HHTMLBrowser x, HHTMLBrowser y)
		{
			return !(x == y);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00009EE0 File Offset: 0x000080E0
		public static explicit operator HHTMLBrowser(uint value)
		{
			return new HHTMLBrowser(value);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00009EE8 File Offset: 0x000080E8
		public static explicit operator uint(HHTMLBrowser that)
		{
			return that.m_HHTMLBrowser;
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00009EF0 File Offset: 0x000080F0
		public bool Equals(HHTMLBrowser other)
		{
			return this.m_HHTMLBrowser == other.m_HHTMLBrowser;
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00009F00 File Offset: 0x00008100
		public int CompareTo(HHTMLBrowser other)
		{
			return this.m_HHTMLBrowser.CompareTo(other.m_HHTMLBrowser);
		}

		// Token: 0x04000783 RID: 1923
		public static readonly HHTMLBrowser Invalid = new HHTMLBrowser(0U);

		// Token: 0x04000784 RID: 1924
		public uint m_HHTMLBrowser;
	}
}
