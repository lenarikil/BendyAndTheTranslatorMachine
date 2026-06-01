using System;

namespace System.ComponentModel
{
	// Token: 0x020003FE RID: 1022
	public interface IRevertibleChangeTracking : IChangeTracking
	{
		// Token: 0x0600213E RID: 8510
		void RejectChanges();
	}
}
