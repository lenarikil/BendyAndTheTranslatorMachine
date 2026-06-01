using System;
using System.Configuration.Provider;

namespace System.Configuration
{
	// Token: 0x020001D3 RID: 467
	public abstract class SettingsProvider : ProviderBase
	{
		// Token: 0x06000C48 RID: 3144
		public abstract SettingsPropertyValueCollection GetPropertyValues(SettingsContext context, SettingsPropertyCollection collection);

		// Token: 0x06000C49 RID: 3145
		public abstract void SetPropertyValues(SettingsContext context, SettingsPropertyValueCollection collection);

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000C4A RID: 3146
		// (set) Token: 0x06000C4B RID: 3147
		public abstract string ApplicationName { get; set; }
	}
}
