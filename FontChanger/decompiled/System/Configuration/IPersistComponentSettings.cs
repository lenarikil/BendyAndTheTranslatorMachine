using System;

namespace System.Configuration
{
	// Token: 0x020001B3 RID: 435
	public interface IPersistComponentSettings
	{
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000B80 RID: 2944
		// (set) Token: 0x06000B81 RID: 2945
		bool SaveSettings { get; set; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000B82 RID: 2946
		// (set) Token: 0x06000B83 RID: 2947
		string SettingsKey { get; set; }

		// Token: 0x06000B84 RID: 2948
		void LoadComponentSettings();

		// Token: 0x06000B85 RID: 2949
		void ResetComponentSettings();

		// Token: 0x06000B86 RID: 2950
		void SaveComponentSettings();
	}
}
