using System;
using System.Globalization;

namespace System.Net.Cache
{
	// Token: 0x0200078C RID: 1932
	public class HttpRequestCachePolicy : RequestCachePolicy
	{
		// Token: 0x06003CC8 RID: 15560 RVA: 0x000CEC70 File Offset: 0x000CCE70
		public HttpRequestCachePolicy()
			: this(HttpRequestCacheLevel.Default)
		{
		}

		// Token: 0x06003CC9 RID: 15561 RVA: 0x000CEC7C File Offset: 0x000CCE7C
		public HttpRequestCachePolicy(HttpRequestCacheLevel level)
			: base(HttpRequestCachePolicy.MapLevel(level))
		{
			this.m_Level = level;
		}

		// Token: 0x06003CCA RID: 15562 RVA: 0x000CECC8 File Offset: 0x000CCEC8
		public HttpRequestCachePolicy(HttpCacheAgeControl cacheAgeControl, TimeSpan ageOrFreshOrStale)
			: this(HttpRequestCacheLevel.Default)
		{
			switch (cacheAgeControl)
			{
			case HttpCacheAgeControl.MinFresh:
				this.m_MinFresh = ageOrFreshOrStale;
				return;
			case HttpCacheAgeControl.MaxAge:
				this.m_MaxAge = ageOrFreshOrStale;
				return;
			case HttpCacheAgeControl.MaxStale:
				this.m_MaxStale = ageOrFreshOrStale;
				return;
			}
			throw new ArgumentException(SR.GetString("The specified value is not valid in the '{0}' enumeration.", new object[] { "HttpCacheAgeControl" }), "cacheAgeControl");
		}

		// Token: 0x06003CCB RID: 15563 RVA: 0x000CED30 File Offset: 0x000CCF30
		public HttpRequestCachePolicy(HttpCacheAgeControl cacheAgeControl, TimeSpan maxAge, TimeSpan freshOrStale)
			: this(HttpRequestCacheLevel.Default)
		{
			switch (cacheAgeControl)
			{
			case HttpCacheAgeControl.MinFresh:
				this.m_MinFresh = freshOrStale;
				return;
			case HttpCacheAgeControl.MaxAge:
				this.m_MaxAge = maxAge;
				return;
			case HttpCacheAgeControl.MaxAgeAndMinFresh:
				this.m_MaxAge = maxAge;
				this.m_MinFresh = freshOrStale;
				return;
			case HttpCacheAgeControl.MaxStale:
				this.m_MaxStale = freshOrStale;
				return;
			case HttpCacheAgeControl.MaxAgeAndMaxStale:
				this.m_MaxAge = maxAge;
				this.m_MaxStale = freshOrStale;
				return;
			}
			throw new ArgumentException(SR.GetString("The specified value is not valid in the '{0}' enumeration.", new object[] { "HttpCacheAgeControl" }), "cacheAgeControl");
		}

		// Token: 0x06003CCC RID: 15564 RVA: 0x000CEDBE File Offset: 0x000CCFBE
		public HttpRequestCachePolicy(DateTime cacheSyncDate)
			: this(HttpRequestCacheLevel.Default)
		{
			this.m_LastSyncDateUtc = cacheSyncDate.ToUniversalTime();
		}

		// Token: 0x06003CCD RID: 15565 RVA: 0x000CEDD4 File Offset: 0x000CCFD4
		public HttpRequestCachePolicy(HttpCacheAgeControl cacheAgeControl, TimeSpan maxAge, TimeSpan freshOrStale, DateTime cacheSyncDate)
			: this(cacheAgeControl, maxAge, freshOrStale)
		{
			this.m_LastSyncDateUtc = cacheSyncDate.ToUniversalTime();
		}

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x06003CCE RID: 15566 RVA: 0x000CEDEC File Offset: 0x000CCFEC
		public new HttpRequestCacheLevel Level
		{
			get
			{
				return this.m_Level;
			}
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06003CCF RID: 15567 RVA: 0x000CEDF4 File Offset: 0x000CCFF4
		public DateTime CacheSyncDate
		{
			get
			{
				if (this.m_LastSyncDateUtc == DateTime.MinValue || this.m_LastSyncDateUtc == DateTime.MaxValue)
				{
					return this.m_LastSyncDateUtc;
				}
				return this.m_LastSyncDateUtc.ToLocalTime();
			}
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06003CD0 RID: 15568 RVA: 0x000CEE2C File Offset: 0x000CD02C
		internal DateTime InternalCacheSyncDateUtc
		{
			get
			{
				return this.m_LastSyncDateUtc;
			}
		}

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06003CD1 RID: 15569 RVA: 0x000CEE34 File Offset: 0x000CD034
		public TimeSpan MaxAge
		{
			get
			{
				return this.m_MaxAge;
			}
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06003CD2 RID: 15570 RVA: 0x000CEE3C File Offset: 0x000CD03C
		public TimeSpan MinFresh
		{
			get
			{
				return this.m_MinFresh;
			}
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06003CD3 RID: 15571 RVA: 0x000CEE44 File Offset: 0x000CD044
		public TimeSpan MaxStale
		{
			get
			{
				return this.m_MaxStale;
			}
		}

		// Token: 0x06003CD4 RID: 15572 RVA: 0x000CEE4C File Offset: 0x000CD04C
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"Level:",
				this.m_Level.ToString(),
				(this.m_MaxAge == TimeSpan.MaxValue) ? string.Empty : (" MaxAge:" + this.m_MaxAge.ToString()),
				(this.m_MinFresh == TimeSpan.MinValue) ? string.Empty : (" MinFresh:" + this.m_MinFresh.ToString()),
				(this.m_MaxStale == TimeSpan.MinValue) ? string.Empty : (" MaxStale:" + this.m_MaxStale.ToString()),
				(this.CacheSyncDate == DateTime.MinValue) ? string.Empty : (" CacheSyncDate:" + this.CacheSyncDate.ToString(CultureInfo.CurrentCulture))
			});
		}

		// Token: 0x06003CD5 RID: 15573 RVA: 0x000CEF5E File Offset: 0x000CD15E
		private static RequestCacheLevel MapLevel(HttpRequestCacheLevel level)
		{
			if (level <= HttpRequestCacheLevel.NoCacheNoStore)
			{
				return (RequestCacheLevel)level;
			}
			if (level == HttpRequestCacheLevel.CacheOrNextCacheOnly)
			{
				return RequestCacheLevel.CacheOnly;
			}
			if (level == HttpRequestCacheLevel.Refresh)
			{
				return RequestCacheLevel.Reload;
			}
			throw new ArgumentOutOfRangeException("level");
		}

		// Token: 0x04002404 RID: 9220
		internal static readonly HttpRequestCachePolicy BypassCache = new HttpRequestCachePolicy(HttpRequestCacheLevel.BypassCache);

		// Token: 0x04002405 RID: 9221
		private HttpRequestCacheLevel m_Level;

		// Token: 0x04002406 RID: 9222
		private DateTime m_LastSyncDateUtc = DateTime.MinValue;

		// Token: 0x04002407 RID: 9223
		private TimeSpan m_MaxAge = TimeSpan.MaxValue;

		// Token: 0x04002408 RID: 9224
		private TimeSpan m_MinFresh = TimeSpan.MinValue;

		// Token: 0x04002409 RID: 9225
		private TimeSpan m_MaxStale = TimeSpan.MinValue;
	}
}
