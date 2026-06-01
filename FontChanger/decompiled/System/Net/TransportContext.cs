using System;
using System.Collections.Generic;
using System.Security.Authentication.ExtendedProtection;

namespace System.Net
{
	// Token: 0x02000602 RID: 1538
	public abstract class TransportContext
	{
		// Token: 0x060030A7 RID: 12455
		public abstract ChannelBinding GetChannelBinding(ChannelBindingKind kind);

		// Token: 0x060030A8 RID: 12456 RVA: 0x000044FA File Offset: 0x000026FA
		public virtual IEnumerable<TokenBinding> GetTlsTokenBindings()
		{
			throw new NotSupportedException();
		}
	}
}
