using System;
using System.ComponentModel;

namespace System.Drawing.Design
{
	// Token: 0x02000121 RID: 289
	public interface IPropertyValueUIService
	{
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000D72 RID: 3442
		// (remove) Token: 0x06000D73 RID: 3443
		event EventHandler PropertyUIValueItemsChanged;

		// Token: 0x06000D74 RID: 3444
		void AddPropertyValueUIHandler(PropertyValueUIHandler newHandler);

		// Token: 0x06000D75 RID: 3445
		PropertyValueUIItem[] GetPropertyUIValueItems(ITypeDescriptorContext context, PropertyDescriptor propDesc);

		// Token: 0x06000D76 RID: 3446
		void NotifyPropertyValueUIItemsChanged();

		// Token: 0x06000D77 RID: 3447
		void RemovePropertyValueUIHandler(PropertyValueUIHandler newHandler);
	}
}
