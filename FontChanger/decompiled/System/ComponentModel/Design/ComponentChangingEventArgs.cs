using System;

namespace System.ComponentModel.Design
{
	// Token: 0x02000442 RID: 1090
	public sealed class ComponentChangingEventArgs : EventArgs
	{
		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06002396 RID: 9110 RVA: 0x00081143 File Offset: 0x0007F343
		public object Component { get; }

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06002397 RID: 9111 RVA: 0x0008114B File Offset: 0x0007F34B
		public MemberDescriptor Member { get; }

		// Token: 0x06002398 RID: 9112 RVA: 0x00081153 File Offset: 0x0007F353
		public ComponentChangingEventArgs(object component, MemberDescriptor member)
		{
			this.Component = component;
			this.Member = member;
		}
	}
}
