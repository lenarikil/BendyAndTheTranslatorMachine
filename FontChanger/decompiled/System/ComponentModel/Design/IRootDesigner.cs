using System;

namespace System.ComponentModel.Design
{
	// Token: 0x02000468 RID: 1128
	public interface IRootDesigner : IDesigner, IDisposable
	{
		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06002468 RID: 9320
		ViewTechnology[] SupportedTechnologies { get; }

		// Token: 0x06002469 RID: 9321
		object GetView(ViewTechnology technology);
	}
}
