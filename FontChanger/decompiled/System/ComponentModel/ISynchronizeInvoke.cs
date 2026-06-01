using System;

namespace System.ComponentModel
{
	// Token: 0x02000371 RID: 881
	public interface ISynchronizeInvoke
	{
		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001D1C RID: 7452
		bool InvokeRequired { get; }

		// Token: 0x06001D1D RID: 7453
		IAsyncResult BeginInvoke(Delegate method, object[] args);

		// Token: 0x06001D1E RID: 7454
		object EndInvoke(IAsyncResult result);

		// Token: 0x06001D1F RID: 7455
		object Invoke(Delegate method, object[] args);
	}
}
