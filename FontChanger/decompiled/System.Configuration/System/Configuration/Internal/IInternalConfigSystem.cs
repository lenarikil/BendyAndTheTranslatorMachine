using System;
using System.Runtime.InteropServices;

namespace System.Configuration.Internal
{
	// Token: 0x02000085 RID: 133
	[ComVisible(false)]
	public interface IInternalConfigSystem
	{
		// Token: 0x0600047E RID: 1150
		object GetSection(string configKey);

		// Token: 0x0600047F RID: 1151
		void RefreshConfig(string sectionName);

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000480 RID: 1152
		bool SupportsUserConfig { get; }
	}
}
