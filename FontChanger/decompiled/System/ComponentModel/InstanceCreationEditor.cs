using System;

namespace System.ComponentModel
{
	// Token: 0x020003BF RID: 959
	public abstract class InstanceCreationEditor
	{
		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06001F29 RID: 7977 RVA: 0x0006CD0C File Offset: 0x0006AF0C
		public virtual string Text
		{
			get
			{
				return "(New...)";
			}
		}

		// Token: 0x06001F2A RID: 7978
		public abstract object CreateInstance(ITypeDescriptorContext context, Type instanceType);
	}
}
