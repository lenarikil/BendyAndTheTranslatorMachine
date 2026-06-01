using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000414 RID: 1044
	// (Invoke) Token: 0x060021B9 RID: 8633
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate void DoWorkEventHandler(object sender, DoWorkEventArgs e);
}
