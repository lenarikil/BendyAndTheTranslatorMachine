using System;
using System.Net;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;

namespace Microsoft.Win32
{
	// Token: 0x0200011E RID: 286
	public class IntranetZoneCredentialPolicy : ICredentialPolicy
	{
		// Token: 0x060006C3 RID: 1731 RVA: 0x0000219B File Offset: 0x0000039B
		[SecurityPermission(SecurityAction.Demand, ControlPolicy = true)]
		public IntranetZoneCredentialPolicy()
		{
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x0001367F File Offset: 0x0001187F
		public virtual bool ShouldSendCredential(Uri challengeUri, WebRequest request, NetworkCredential credential, IAuthenticationModule authModule)
		{
			return Zone.CreateFromUrl(challengeUri.AbsoluteUri).SecurityZone == SecurityZone.Intranet;
		}
	}
}
