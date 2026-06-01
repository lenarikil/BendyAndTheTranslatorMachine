using System;

namespace System.Net.Cache
{
	// Token: 0x02000789 RID: 1929
	public class RequestCachePolicy
	{
		// Token: 0x06003CC4 RID: 15556 RVA: 0x000CEC20 File Offset: 0x000CCE20
		public RequestCachePolicy()
			: this(RequestCacheLevel.Default)
		{
		}

		// Token: 0x06003CC5 RID: 15557 RVA: 0x000CEC29 File Offset: 0x000CCE29
		public RequestCachePolicy(RequestCacheLevel level)
		{
			if (level < RequestCacheLevel.Default || level > RequestCacheLevel.NoCacheNoStore)
			{
				throw new ArgumentOutOfRangeException("level");
			}
			this.m_Level = level;
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06003CC6 RID: 15558 RVA: 0x000CEC4B File Offset: 0x000CCE4B
		public RequestCacheLevel Level
		{
			get
			{
				return this.m_Level;
			}
		}

		// Token: 0x06003CC7 RID: 15559 RVA: 0x000CEC53 File Offset: 0x000CCE53
		public override string ToString()
		{
			return "Level:" + this.m_Level.ToString();
		}

		// Token: 0x040023F2 RID: 9202
		private RequestCacheLevel m_Level;
	}
}
