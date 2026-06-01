using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200041B RID: 1051
	// (Invoke) Token: 0x060021F2 RID: 8690
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate void ProgressChangedEventHandler(object sender, ProgressChangedEventArgs e);
}
