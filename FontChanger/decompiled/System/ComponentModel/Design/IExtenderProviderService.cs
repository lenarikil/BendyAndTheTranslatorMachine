using System;

namespace System.ComponentModel.Design
{
	// Token: 0x02000462 RID: 1122
	public interface IExtenderProviderService
	{
		// Token: 0x0600244E RID: 9294
		void AddExtenderProvider(IExtenderProvider provider);

		// Token: 0x0600244F RID: 9295
		void RemoveExtenderProvider(IExtenderProvider provider);
	}
}
