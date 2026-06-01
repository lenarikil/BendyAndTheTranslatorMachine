using System;

namespace System.ComponentModel
{
	// Token: 0x02000380 RID: 896
	public abstract class ComponentEditor
	{
		// Token: 0x06001D74 RID: 7540 RVA: 0x00068F9F File Offset: 0x0006719F
		public bool EditComponent(object component)
		{
			return this.EditComponent(null, component);
		}

		// Token: 0x06001D75 RID: 7541
		public abstract bool EditComponent(ITypeDescriptorContext context, object component);
	}
}
