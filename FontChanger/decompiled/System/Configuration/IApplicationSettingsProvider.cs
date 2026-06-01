using System;

namespace System.Configuration
{
	// Token: 0x020001AF RID: 431
	public interface IApplicationSettingsProvider
	{
		// Token: 0x06000B78 RID: 2936
		SettingsPropertyValue GetPreviousVersion(SettingsContext context, SettingsProperty property);

		// Token: 0x06000B79 RID: 2937
		void Reset(SettingsContext context);

		// Token: 0x06000B7A RID: 2938
		void Upgrade(SettingsContext context, SettingsPropertyCollection properties);
	}
}
