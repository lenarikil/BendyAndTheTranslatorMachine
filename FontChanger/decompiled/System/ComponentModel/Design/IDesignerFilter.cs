using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	// Token: 0x0200045B RID: 1115
	public interface IDesignerFilter
	{
		// Token: 0x0600241D RID: 9245
		void PostFilterAttributes(IDictionary attributes);

		// Token: 0x0600241E RID: 9246
		void PostFilterEvents(IDictionary events);

		// Token: 0x0600241F RID: 9247
		void PostFilterProperties(IDictionary properties);

		// Token: 0x06002420 RID: 9248
		void PreFilterAttributes(IDictionary attributes);

		// Token: 0x06002421 RID: 9249
		void PreFilterEvents(IDictionary events);

		// Token: 0x06002422 RID: 9250
		void PreFilterProperties(IDictionary properties);
	}
}
