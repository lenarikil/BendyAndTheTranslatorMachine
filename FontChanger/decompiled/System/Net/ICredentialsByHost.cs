using System;

namespace System.Net
{
	// Token: 0x020005D7 RID: 1495
	public interface ICredentialsByHost
	{
		// Token: 0x0600302A RID: 12330
		NetworkCredential GetCredential(string host, int port, string authenticationType);
	}
}
