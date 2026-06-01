using System;

namespace System.Net.Cache
{
	// Token: 0x0200078A RID: 1930
	public enum HttpRequestCacheLevel
	{
		// Token: 0x040023F4 RID: 9204
		Default,
		// Token: 0x040023F5 RID: 9205
		BypassCache,
		// Token: 0x040023F6 RID: 9206
		CacheOnly,
		// Token: 0x040023F7 RID: 9207
		CacheIfAvailable,
		// Token: 0x040023F8 RID: 9208
		Revalidate,
		// Token: 0x040023F9 RID: 9209
		Reload,
		// Token: 0x040023FA RID: 9210
		NoCacheNoStore,
		// Token: 0x040023FB RID: 9211
		CacheOrNextCacheOnly,
		// Token: 0x040023FC RID: 9212
		Refresh
	}
}
