using System;

namespace System.ComponentModel
{
	// Token: 0x020003B8 RID: 952
	public interface INestedContainer : IContainer, IDisposable
	{
		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06001F17 RID: 7959
		IComponent Owner { get; }
	}
}
