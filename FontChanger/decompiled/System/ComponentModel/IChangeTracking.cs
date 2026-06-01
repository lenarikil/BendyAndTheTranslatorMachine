using System;

namespace System.ComponentModel
{
	// Token: 0x020003FC RID: 1020
	public interface IChangeTracking
	{
		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06002139 RID: 8505
		bool IsChanged { get; }

		// Token: 0x0600213A RID: 8506
		void AcceptChanges();
	}
}
