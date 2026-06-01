using System;
using System.Runtime.InteropServices;

namespace System.Configuration
{
	// Token: 0x020001B2 RID: 434
	[ComVisible(false)]
	public interface IConfigurationSystem
	{
		// Token: 0x06000B7E RID: 2942
		object GetConfig(string configKey);

		// Token: 0x06000B7F RID: 2943
		void Init();
	}
}
