using System;
using System.Configuration;

namespace System.Transactions.Configuration
{
	// Token: 0x0200002D RID: 45
	public class DefaultSettingsSection : ConfigurationSection
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000DD RID: 221 RVA: 0x000033AE File Offset: 0x000015AE
		// (set) Token: 0x060000DE RID: 222 RVA: 0x000033C0 File Offset: 0x000015C0
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "10675199.02:48:05.4775807")]
		[ConfigurationProperty("timeout", DefaultValue = "00:01:00")]
		public TimeSpan Timeout
		{
			get
			{
				return (TimeSpan)base["timeout"];
			}
			set
			{
				base["timeout"] = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000DF RID: 223 RVA: 0x000033D3 File Offset: 0x000015D3
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x000033E5 File Offset: 0x000015E5
		[ConfigurationProperty("distributedTransactionManagerName", DefaultValue = "")]
		public string DistributedTransactionManagerName
		{
			get
			{
				return base["distributedTransactionManagerName"] as string;
			}
			set
			{
				base["distributedTransactionManagerName"] = value;
			}
		}
	}
}
