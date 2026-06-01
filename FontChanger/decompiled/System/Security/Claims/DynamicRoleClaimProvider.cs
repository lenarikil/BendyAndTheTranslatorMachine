using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace System.Security.Claims
{
	// Token: 0x02000292 RID: 658
	public static class DynamicRoleClaimProvider
	{
		// Token: 0x060014C7 RID: 5319 RVA: 0x0005452C File Offset: 0x0005272C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Use ClaimsAuthenticationManager to add claims to a ClaimsIdentity", true)]
		public static void AddDynamicRoleClaims(ClaimsIdentity claimsIdentity, IEnumerable<Claim> claims)
		{
			claimsIdentity.ExternalClaims.Add(claims);
		}
	}
}
