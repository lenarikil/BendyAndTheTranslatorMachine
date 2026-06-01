using System;

namespace System.ComponentModel.Design
{
	// Token: 0x0200047A RID: 1146
	public abstract class TypeDescriptionProviderService
	{
		// Token: 0x060024B7 RID: 9399
		public abstract TypeDescriptionProvider GetProvider(object instance);

		// Token: 0x060024B8 RID: 9400
		public abstract TypeDescriptionProvider GetProvider(Type type);
	}
}
