using System;

namespace System.ComponentModel
{
	// Token: 0x020003C6 RID: 966
	public abstract class License : IDisposable
	{
		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06001F46 RID: 8006
		public abstract string LicenseKey { get; }

		// Token: 0x06001F47 RID: 8007
		public abstract void Dispose();
	}
}
