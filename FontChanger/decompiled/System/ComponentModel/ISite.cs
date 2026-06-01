using System;

namespace System.ComponentModel
{
	// Token: 0x0200036F RID: 879
	public interface ISite : IServiceProvider
	{
		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001D15 RID: 7445
		IComponent Component { get; }

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06001D16 RID: 7446
		IContainer Container { get; }

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06001D17 RID: 7447
		bool DesignMode { get; }

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06001D18 RID: 7448
		// (set) Token: 0x06001D19 RID: 7449
		string Name { get; set; }
	}
}
