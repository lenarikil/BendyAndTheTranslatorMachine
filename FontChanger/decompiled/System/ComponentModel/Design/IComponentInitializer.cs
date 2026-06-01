using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	// Token: 0x02000458 RID: 1112
	public interface IComponentInitializer
	{
		// Token: 0x0600240D RID: 9229
		void InitializeExistingComponent(IDictionary defaultValues);

		// Token: 0x0600240E RID: 9230
		void InitializeNewComponent(IDictionary defaultValues);
	}
}
