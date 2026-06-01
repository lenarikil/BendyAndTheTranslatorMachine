using System;

namespace System.Net.Cache
{
	// Token: 0x02000788 RID: 1928
	public enum RequestCacheLevel
	{
		// Token: 0x040023EB RID: 9195
		Default,
		// Token: 0x040023EC RID: 9196
		BypassCache,
		// Token: 0x040023ED RID: 9197
		CacheOnly,
		// Token: 0x040023EE RID: 9198
		CacheIfAvailable,
		// Token: 0x040023EF RID: 9199
		Revalidate,
		// Token: 0x040023F0 RID: 9200
		Reload,
		// Token: 0x040023F1 RID: 9201
		NoCacheNoStore
	}
}
