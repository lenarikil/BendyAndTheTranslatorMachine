using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000420 RID: 1056
	// (Invoke) Token: 0x06002259 RID: 8793
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate void RunWorkerCompletedEventHandler(object sender, RunWorkerCompletedEventArgs e);
}
