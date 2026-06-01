using System;

namespace System.ComponentModel
{
	// Token: 0x020003BD RID: 957
	public interface ITypedList
	{
		// Token: 0x06001F22 RID: 7970
		string GetListName(PropertyDescriptor[] listAccessors);

		// Token: 0x06001F23 RID: 7971
		PropertyDescriptorCollection GetItemProperties(PropertyDescriptor[] listAccessors);
	}
}
