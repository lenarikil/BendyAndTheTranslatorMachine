using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	// Token: 0x0200046C RID: 1132
	public interface ITypeDescriptorFilterService
	{
		// Token: 0x0600247C RID: 9340
		bool FilterAttributes(IComponent component, IDictionary attributes);

		// Token: 0x0600247D RID: 9341
		bool FilterEvents(IComponent component, IDictionary events);

		// Token: 0x0600247E RID: 9342
		bool FilterProperties(IComponent component, IDictionary properties);
	}
}
