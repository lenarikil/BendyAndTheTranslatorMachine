using System;

namespace System.Net
{
	// Token: 0x0200065B RID: 1627
	public interface IWebProxy
	{
		// Token: 0x0600335D RID: 13149
		Uri GetProxy(Uri destination);

		// Token: 0x0600335E RID: 13150
		bool IsBypassed(Uri host);

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x0600335F RID: 13151
		// (set) Token: 0x06003360 RID: 13152
		ICredentials Credentials { get; set; }
	}
}
