using System;

namespace System.Net.Cache
{
	// Token: 0x0200078B RID: 1931
	public enum HttpCacheAgeControl
	{
		// Token: 0x040023FE RID: 9214
		None,
		// Token: 0x040023FF RID: 9215
		MinFresh,
		// Token: 0x04002400 RID: 9216
		MaxAge,
		// Token: 0x04002401 RID: 9217
		MaxStale = 4,
		// Token: 0x04002402 RID: 9218
		MaxAgeAndMinFresh = 3,
		// Token: 0x04002403 RID: 9219
		MaxAgeAndMaxStale = 6
	}
}
