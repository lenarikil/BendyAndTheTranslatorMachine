using System;
using System.Configuration.Provider;

namespace System.Configuration
{
	// Token: 0x020001D5 RID: 469
	public class SettingsProviderCollection : ProviderCollection
	{
		// Token: 0x06000C50 RID: 3152 RVA: 0x00032714 File Offset: 0x00030914
		public override void Add(ProviderBase provider)
		{
			if (!(provider is SettingsProvider))
			{
				throw new ArgumentException("SettingsProvider is expected");
			}
			if (string.IsNullOrEmpty(provider.Name))
			{
				throw new ArgumentException("Provider name cannot be null or empty");
			}
			base.Add(provider);
		}

		// Token: 0x1700021F RID: 543
		public SettingsProvider this[string name]
		{
			get
			{
				return (SettingsProvider)base[name];
			}
		}
	}
}
