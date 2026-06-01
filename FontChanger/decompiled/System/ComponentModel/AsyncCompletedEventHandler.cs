using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000409 RID: 1033
	// (Invoke) Token: 0x06002160 RID: 8544
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate void AsyncCompletedEventHandler(object sender, AsyncCompletedEventArgs e);
}
