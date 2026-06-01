using System;

namespace System.ComponentModel.Design
{
	// Token: 0x02000464 RID: 1124
	public interface IInheritanceService
	{
		// Token: 0x06002457 RID: 9303
		void AddInheritedComponents(IComponent component, IContainer container);

		// Token: 0x06002458 RID: 9304
		InheritanceAttribute GetInheritanceAttribute(IComponent component);
	}
}
