using System;

namespace System.ComponentModel
{
	// Token: 0x0200038F RID: 911
	public abstract class ContainerFilterService
	{
		// Token: 0x06001DEF RID: 7663 RVA: 0x00003914 File Offset: 0x00001B14
		public virtual ComponentCollection FilterComponents(ComponentCollection components)
		{
			return components;
		}
	}
}
