using System;

namespace Steamworks
{
	// Token: 0x02000140 RID: 320
	[Serializable]
	public struct CGameID : IEquatable<CGameID>, IComparable<CGameID>
	{
		// Token: 0x06000729 RID: 1833 RVA: 0x000094B1 File Offset: 0x000076B1
		public CGameID(ulong GameID)
		{
			this.m_GameID = GameID;
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x000094BA File Offset: 0x000076BA
		public CGameID(AppId_t nAppID)
		{
			this.m_GameID = 0UL;
			this.SetAppID(nAppID);
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x000094CB File Offset: 0x000076CB
		public CGameID(AppId_t nAppID, uint nModID)
		{
			this.m_GameID = 0UL;
			this.SetAppID(nAppID);
			this.SetType(CGameID.EGameIDType.k_EGameIDTypeGameMod);
			this.SetModID(nModID);
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x000094EA File Offset: 0x000076EA
		public bool IsSteamApp()
		{
			return this.Type() == CGameID.EGameIDType.k_EGameIDTypeApp;
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x000094F5 File Offset: 0x000076F5
		public bool IsMod()
		{
			return this.Type() == CGameID.EGameIDType.k_EGameIDTypeGameMod;
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00009500 File Offset: 0x00007700
		public bool IsShortcut()
		{
			return this.Type() == CGameID.EGameIDType.k_EGameIDTypeShortcut;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x0000950B File Offset: 0x0000770B
		public bool IsP2PFile()
		{
			return this.Type() == CGameID.EGameIDType.k_EGameIDTypeP2P;
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x00009516 File Offset: 0x00007716
		public AppId_t AppID()
		{
			return new AppId_t((uint)(this.m_GameID & 16777215UL));
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x0000952B File Offset: 0x0000772B
		public CGameID.EGameIDType Type()
		{
			return (CGameID.EGameIDType)((this.m_GameID >> 24) & 255UL);
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x0000953E File Offset: 0x0000773E
		public uint ModID()
		{
			return (uint)((this.m_GameID >> 32) & (ulong)(-1));
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00009550 File Offset: 0x00007750
		public bool IsValid()
		{
			switch (this.Type())
			{
			case CGameID.EGameIDType.k_EGameIDTypeApp:
				return this.AppID() != AppId_t.Invalid;
			case CGameID.EGameIDType.k_EGameIDTypeGameMod:
				return this.AppID() != AppId_t.Invalid && (this.ModID() & 2147483648U) > 0U;
			case CGameID.EGameIDType.k_EGameIDTypeShortcut:
				return (this.ModID() & 2147483648U) > 0U;
			case CGameID.EGameIDType.k_EGameIDTypeP2P:
				return this.AppID() == AppId_t.Invalid && (this.ModID() & 2147483648U) > 0U;
			default:
				return false;
			}
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x000095E6 File Offset: 0x000077E6
		public void Reset()
		{
			this.m_GameID = 0UL;
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x000095F0 File Offset: 0x000077F0
		public void Set(ulong GameID)
		{
			this.m_GameID = GameID;
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x000095F9 File Offset: 0x000077F9
		private void SetAppID(AppId_t other)
		{
			this.m_GameID = (this.m_GameID & 18446744073692774400UL) | ((ulong)(uint)other & 16777215UL);
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x0000961D File Offset: 0x0000781D
		private void SetType(CGameID.EGameIDType other)
		{
			this.m_GameID = (this.m_GameID & 18446744069431361535UL) | (ulong)((ulong)((long)other & 255L) << 24);
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00009642 File Offset: 0x00007842
		private void SetModID(uint other)
		{
			this.m_GameID = (this.m_GameID & (ulong)(-1)) | (((ulong)other & (ulong)(-1)) << 32);
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0000965C File Offset: 0x0000785C
		public override string ToString()
		{
			return this.m_GameID.ToString();
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00009669 File Offset: 0x00007869
		public override bool Equals(object other)
		{
			return other is CGameID && this == (CGameID)other;
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00009686 File Offset: 0x00007886
		public override int GetHashCode()
		{
			return this.m_GameID.GetHashCode();
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00009693 File Offset: 0x00007893
		public static bool operator ==(CGameID x, CGameID y)
		{
			return x.m_GameID == y.m_GameID;
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x000096A3 File Offset: 0x000078A3
		public static bool operator !=(CGameID x, CGameID y)
		{
			return !(x == y);
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x000096AF File Offset: 0x000078AF
		public static explicit operator CGameID(ulong value)
		{
			return new CGameID(value);
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x000096B7 File Offset: 0x000078B7
		public static explicit operator ulong(CGameID that)
		{
			return that.m_GameID;
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x000096BF File Offset: 0x000078BF
		public bool Equals(CGameID other)
		{
			return this.m_GameID == other.m_GameID;
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x000096CF File Offset: 0x000078CF
		public int CompareTo(CGameID other)
		{
			return this.m_GameID.CompareTo(other.m_GameID);
		}

		// Token: 0x04000774 RID: 1908
		public ulong m_GameID;

		// Token: 0x02000185 RID: 389
		public enum EGameIDType
		{
			// Token: 0x040007C9 RID: 1993
			k_EGameIDTypeApp,
			// Token: 0x040007CA RID: 1994
			k_EGameIDTypeGameMod,
			// Token: 0x040007CB RID: 1995
			k_EGameIDTypeShortcut,
			// Token: 0x040007CC RID: 1996
			k_EGameIDTypeP2P
		}
	}
}
