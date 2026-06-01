using System;

namespace Steamworks
{
	// Token: 0x0200012D RID: 301
	[AttributeUsage(AttributeTargets.Struct, AllowMultiple = false)]
	internal class CallbackIdentityAttribute : Attribute
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x0000872B File Offset: 0x0000692B
		// (set) Token: 0x060006B2 RID: 1714 RVA: 0x00008733 File Offset: 0x00006933
		public int Identity { get; set; }

		// Token: 0x060006B3 RID: 1715 RVA: 0x0000873C File Offset: 0x0000693C
		public CallbackIdentityAttribute(int callbackNum)
		{
			this.Identity = callbackNum;
		}
	}
}
