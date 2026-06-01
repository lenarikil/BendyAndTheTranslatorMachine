using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	// Token: 0x0200046B RID: 1131
	public interface ITreeDesigner : IDesigner, IDisposable
	{
		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x0600247A RID: 9338
		ICollection Children { get; }

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x0600247B RID: 9339
		IDesigner Parent { get; }
	}
}
