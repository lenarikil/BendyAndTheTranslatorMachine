using System;

namespace System.ComponentModel
{
	// Token: 0x0200036E RID: 878
	public interface IContainer : IDisposable
	{
		// Token: 0x06001D11 RID: 7441
		void Add(IComponent component);

		// Token: 0x06001D12 RID: 7442
		void Add(IComponent component, string name);

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001D13 RID: 7443
		ComponentCollection Components { get; }

		// Token: 0x06001D14 RID: 7444
		void Remove(IComponent component);
	}
}
