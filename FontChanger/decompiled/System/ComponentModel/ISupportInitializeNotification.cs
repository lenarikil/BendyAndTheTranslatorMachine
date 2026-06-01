using System;

namespace System.ComponentModel
{
	// Token: 0x020003BB RID: 955
	public interface ISupportInitializeNotification : ISupportInitialize
	{
		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001F1A RID: 7962
		bool IsInitialized { get; }

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06001F1B RID: 7963
		// (remove) Token: 0x06001F1C RID: 7964
		event EventHandler Initialized;
	}
}
