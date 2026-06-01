using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	// Token: 0x02000460 RID: 1120
	public interface IEventBindingService
	{
		// Token: 0x06002445 RID: 9285
		string CreateUniqueMethodName(IComponent component, EventDescriptor e);

		// Token: 0x06002446 RID: 9286
		ICollection GetCompatibleMethods(EventDescriptor e);

		// Token: 0x06002447 RID: 9287
		EventDescriptor GetEvent(PropertyDescriptor property);

		// Token: 0x06002448 RID: 9288
		PropertyDescriptorCollection GetEventProperties(EventDescriptorCollection events);

		// Token: 0x06002449 RID: 9289
		PropertyDescriptor GetEventProperty(EventDescriptor e);

		// Token: 0x0600244A RID: 9290
		bool ShowCode();

		// Token: 0x0600244B RID: 9291
		bool ShowCode(int lineNumber);

		// Token: 0x0600244C RID: 9292
		bool ShowCode(IComponent component, EventDescriptor e);
	}
}
