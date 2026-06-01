using System;

namespace I2.Loc
{
	// Token: 0x020004A5 RID: 1189
	public abstract class ILocalizeTargetDescriptor
	{
		// Token: 0x0600274B RID: 10059
		public abstract bool CanLocalize(Localize cmp);

		// Token: 0x0600274C RID: 10060
		public abstract ILocalizeTarget CreateTarget(Localize cmp);

		// Token: 0x0600274D RID: 10061
		public abstract Type GetTargetType();

		// Token: 0x04001F5F RID: 8031
		public string Name;

		// Token: 0x04001F60 RID: 8032
		public int Priority;
	}
}
