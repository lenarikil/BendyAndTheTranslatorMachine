using System;

namespace System.ComponentModel
{
	// Token: 0x020003BC RID: 956
	public interface ITypeDescriptorContext : IServiceProvider
	{
		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001F1D RID: 7965
		IContainer Container { get; }

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001F1E RID: 7966
		object Instance { get; }

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06001F1F RID: 7967
		PropertyDescriptor PropertyDescriptor { get; }

		// Token: 0x06001F20 RID: 7968
		bool OnComponentChanging();

		// Token: 0x06001F21 RID: 7969
		void OnComponentChanged();
	}
}
