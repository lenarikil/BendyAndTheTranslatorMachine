using System;

namespace System.ComponentModel.Design
{
	// Token: 0x02000459 RID: 1113
	public interface IDesigner : IDisposable
	{
		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x0600240F RID: 9231
		IComponent Component { get; }

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06002410 RID: 9232
		DesignerVerbCollection Verbs { get; }

		// Token: 0x06002411 RID: 9233
		void DoDefaultAction();

		// Token: 0x06002412 RID: 9234
		void Initialize(IComponent component);
	}
}
