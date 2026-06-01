using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	// Token: 0x02000469 RID: 1129
	public interface ISelectionService
	{
		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x0600246A RID: 9322
		object PrimarySelection { get; }

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x0600246B RID: 9323
		int SelectionCount { get; }

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x0600246C RID: 9324
		// (remove) Token: 0x0600246D RID: 9325
		event EventHandler SelectionChanged;

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x0600246E RID: 9326
		// (remove) Token: 0x0600246F RID: 9327
		event EventHandler SelectionChanging;

		// Token: 0x06002470 RID: 9328
		bool GetComponentSelected(object component);

		// Token: 0x06002471 RID: 9329
		ICollection GetSelectedComponents();

		// Token: 0x06002472 RID: 9330
		void SetSelectedComponents(ICollection components);

		// Token: 0x06002473 RID: 9331
		void SetSelectedComponents(ICollection components, SelectionTypes selectionType);
	}
}
