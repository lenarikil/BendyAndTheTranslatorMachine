using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000187 RID: 391
	[Flags]
	public enum ADVF
	{
		// Token: 0x040006F1 RID: 1777
		ADVF_NODATA = 1,
		// Token: 0x040006F2 RID: 1778
		ADVF_PRIMEFIRST = 2,
		// Token: 0x040006F3 RID: 1779
		ADVF_ONLYONCE = 4,
		// Token: 0x040006F4 RID: 1780
		ADVFCACHE_NOHANDLER = 8,
		// Token: 0x040006F5 RID: 1781
		ADVFCACHE_FORCEBUILTIN = 16,
		// Token: 0x040006F6 RID: 1782
		ADVFCACHE_ONSAVE = 32,
		// Token: 0x040006F7 RID: 1783
		ADVF_DATAONSTOP = 64
	}
}
