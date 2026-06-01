using System;

namespace System.Net
{
	// Token: 0x020005D6 RID: 1494
	public interface ICredentials
	{
		// Token: 0x06003029 RID: 12329
		NetworkCredential GetCredential(Uri uri, string authType);
	}
}
