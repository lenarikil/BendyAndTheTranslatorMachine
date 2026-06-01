using System;
using System.Collections;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000485 RID: 1157
	public interface IDesignerLoaderHost : IDesignerHost, IServiceContainer, IServiceProvider
	{
		// Token: 0x06002515 RID: 9493
		void EndLoad(string baseClassName, bool successful, ICollection errorCollection);

		// Token: 0x06002516 RID: 9494
		void Reload();
	}
}
