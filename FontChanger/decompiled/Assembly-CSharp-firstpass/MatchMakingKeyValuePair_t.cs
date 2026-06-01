using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000126 RID: 294
	public struct MatchMakingKeyValuePair_t
	{
		// Token: 0x0600068E RID: 1678 RVA: 0x00007FC3 File Offset: 0x000061C3
		private MatchMakingKeyValuePair_t(string strKey, string strValue)
		{
			this.m_szKey = strKey;
			this.m_szValue = strValue;
		}

		// Token: 0x04000722 RID: 1826
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string m_szKey;

		// Token: 0x04000723 RID: 1827
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string m_szValue;
	}
}
