using System;

namespace System.Net
{
	// Token: 0x0200069D RID: 1693
	public interface ICredentialPolicy
	{
		// Token: 0x06003641 RID: 13889
		bool ShouldSendCredential(Uri challengeUri, WebRequest request, NetworkCredential credential, IAuthenticationModule authenticationModule);
	}
}
