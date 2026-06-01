using System;

namespace Steamworks
{
	// Token: 0x02000157 RID: 343
	[Serializable]
	public struct AccountID_t : IEquatable<AccountID_t>, IComparable<AccountID_t>
	{
		// Token: 0x0600084A RID: 2122 RVA: 0x0000A77D File Offset: 0x0000897D
		public AccountID_t(uint value)
		{
			this.m_AccountID = value;
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x0000A786 File Offset: 0x00008986
		public override string ToString()
		{
			return this.m_AccountID.ToString();
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x0000A793 File Offset: 0x00008993
		public override bool Equals(object other)
		{
			return other is AccountID_t && this == (AccountID_t)other;
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x0000A7B0 File Offset: 0x000089B0
		public override int GetHashCode()
		{
			return this.m_AccountID.GetHashCode();
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x0000A7BD File Offset: 0x000089BD
		public static bool operator ==(AccountID_t x, AccountID_t y)
		{
			return x.m_AccountID == y.m_AccountID;
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x0000A7CD File Offset: 0x000089CD
		public static bool operator !=(AccountID_t x, AccountID_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x0000A7D9 File Offset: 0x000089D9
		public static explicit operator AccountID_t(uint value)
		{
			return new AccountID_t(value);
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x0000A7E1 File Offset: 0x000089E1
		public static explicit operator uint(AccountID_t that)
		{
			return that.m_AccountID;
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x0000A7E9 File Offset: 0x000089E9
		public bool Equals(AccountID_t other)
		{
			return this.m_AccountID == other.m_AccountID;
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x0000A7F9 File Offset: 0x000089F9
		public int CompareTo(AccountID_t other)
		{
			return this.m_AccountID.CompareTo(other.m_AccountID);
		}

		// Token: 0x0400079E RID: 1950
		public uint m_AccountID;
	}
}
