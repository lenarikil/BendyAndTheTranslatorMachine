using System;
using System.Configuration.Provider;

namespace System.Configuration
{
	// Token: 0x0200005E RID: 94
	public class ProtectedConfigurationProviderCollection : ProviderCollection
	{
		// Token: 0x170000E5 RID: 229
		[MonoTODO]
		public ProtectedConfigurationProvider this[string name]
		{
			get
			{
				return (ProtectedConfigurationProvider)base[name];
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00008B40 File Offset: 0x00006D40
		[MonoTODO]
		public override void Add(ProviderBase provider)
		{
			base.Add(provider);
		}
	}
}
