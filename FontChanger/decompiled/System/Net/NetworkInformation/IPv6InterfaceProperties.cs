using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006EB RID: 1771
	public abstract class IPv6InterfaceProperties
	{
		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x060038E5 RID: 14565
		public abstract int Index { get; }

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x060038E6 RID: 14566
		public abstract int Mtu { get; }

		// Token: 0x060038E7 RID: 14567 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual long GetScopeId(ScopeLevel scopeLevel)
		{
			throw new NotImplementedException();
		}
	}
}
