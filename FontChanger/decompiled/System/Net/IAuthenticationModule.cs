using System;

namespace System.Net
{
	// Token: 0x020005D4 RID: 1492
	public interface IAuthenticationModule
	{
		// Token: 0x06003024 RID: 12324
		Authorization Authenticate(string challenge, WebRequest request, ICredentials credentials);

		// Token: 0x06003025 RID: 12325
		Authorization PreAuthenticate(WebRequest request, ICredentials credentials);

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x06003026 RID: 12326
		bool CanPreAuthenticate { get; }

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x06003027 RID: 12327
		string AuthenticationType { get; }
	}
}
