using System;
using System.Runtime.InteropServices;

namespace System.Configuration.Internal
{
	// Token: 0x02000084 RID: 132
	[ComVisible(false)]
	public interface IInternalConfigSettingsFactory
	{
		// Token: 0x0600047C RID: 1148
		void CompleteInit();

		// Token: 0x0600047D RID: 1149
		void SetConfigurationSystem(IInternalConfigSystem internalConfigSystem, bool initComplete);
	}
}
