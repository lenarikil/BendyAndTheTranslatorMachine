using System;
using System.Collections;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000487 RID: 1159
	public interface IDesignerLoaderService
	{
		// Token: 0x0600251B RID: 9499
		void AddLoadDependency();

		// Token: 0x0600251C RID: 9500
		void DependentLoadComplete(bool successful, ICollection errorCollection);

		// Token: 0x0600251D RID: 9501
		bool Reload();
	}
}
