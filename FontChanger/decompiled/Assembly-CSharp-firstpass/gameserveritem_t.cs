using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Steamworks
{
	// Token: 0x0200013A RID: 314
	[Serializable]
	[StructLayout(LayoutKind.Sequential, Pack = 4, Size = 372)]
	public class gameserveritem_t
	{
		// Token: 0x060006F0 RID: 1776 RVA: 0x00009024 File Offset: 0x00007224
		public string GetGameDir()
		{
			return Encoding.UTF8.GetString(this.m_szGameDir, 0, Array.IndexOf<byte>(this.m_szGameDir, 0));
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00009043 File Offset: 0x00007243
		public void SetGameDir(string dir)
		{
			this.m_szGameDir = Encoding.UTF8.GetBytes(dir + "\0");
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00009060 File Offset: 0x00007260
		public string GetMap()
		{
			return Encoding.UTF8.GetString(this.m_szMap, 0, Array.IndexOf<byte>(this.m_szMap, 0));
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x0000907F File Offset: 0x0000727F
		public void SetMap(string map)
		{
			this.m_szMap = Encoding.UTF8.GetBytes(map + "\0");
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x0000909C File Offset: 0x0000729C
		public string GetGameDescription()
		{
			return Encoding.UTF8.GetString(this.m_szGameDescription, 0, Array.IndexOf<byte>(this.m_szGameDescription, 0));
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x000090BB File Offset: 0x000072BB
		public void SetGameDescription(string desc)
		{
			this.m_szGameDescription = Encoding.UTF8.GetBytes(desc + "\0");
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x000090D8 File Offset: 0x000072D8
		public string GetServerName()
		{
			if (this.m_szServerName[0] == 0)
			{
				return this.m_NetAdr.GetConnectionAddressString();
			}
			return Encoding.UTF8.GetString(this.m_szServerName, 0, Array.IndexOf<byte>(this.m_szServerName, 0));
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0000910D File Offset: 0x0000730D
		public void SetServerName(string name)
		{
			this.m_szServerName = Encoding.UTF8.GetBytes(name + "\0");
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0000912A File Offset: 0x0000732A
		public string GetGameTags()
		{
			return Encoding.UTF8.GetString(this.m_szGameTags, 0, Array.IndexOf<byte>(this.m_szGameTags, 0));
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00009149 File Offset: 0x00007349
		public void SetGameTags(string tags)
		{
			this.m_szGameTags = Encoding.UTF8.GetBytes(tags + "\0");
		}

		// Token: 0x0400075D RID: 1885
		public servernetadr_t m_NetAdr;

		// Token: 0x0400075E RID: 1886
		public int m_nPing;

		// Token: 0x0400075F RID: 1887
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bHadSuccessfulResponse;

		// Token: 0x04000760 RID: 1888
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bDoNotRefresh;

		// Token: 0x04000761 RID: 1889
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		private byte[] m_szGameDir;

		// Token: 0x04000762 RID: 1890
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		private byte[] m_szMap;

		// Token: 0x04000763 RID: 1891
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		private byte[] m_szGameDescription;

		// Token: 0x04000764 RID: 1892
		public uint m_nAppID;

		// Token: 0x04000765 RID: 1893
		public int m_nPlayers;

		// Token: 0x04000766 RID: 1894
		public int m_nMaxPlayers;

		// Token: 0x04000767 RID: 1895
		public int m_nBotPlayers;

		// Token: 0x04000768 RID: 1896
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bPassword;

		// Token: 0x04000769 RID: 1897
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bSecure;

		// Token: 0x0400076A RID: 1898
		public uint m_ulTimeLastPlayed;

		// Token: 0x0400076B RID: 1899
		public int m_nServerVersion;

		// Token: 0x0400076C RID: 1900
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		private byte[] m_szServerName;

		// Token: 0x0400076D RID: 1901
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		private byte[] m_szGameTags;

		// Token: 0x0400076E RID: 1902
		public CSteamID m_steamID;
	}
}
