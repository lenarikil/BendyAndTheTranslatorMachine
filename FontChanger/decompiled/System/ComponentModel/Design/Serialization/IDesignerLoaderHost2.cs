using System;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000486 RID: 1158
	public interface IDesignerLoaderHost2 : IDesignerLoaderHost, IDesignerHost, IServiceContainer, IServiceProvider
	{
		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06002517 RID: 9495
		// (set) Token: 0x06002518 RID: 9496
		bool IgnoreErrorsDuringReload { get; set; }

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06002519 RID: 9497
		// (set) Token: 0x0600251A RID: 9498
		bool CanReloadWithErrors { get; set; }
	}
}
