using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x02000025 RID: 37
	[Guid("6619a740-8154-43be-a186-0319578e02db")]
	public interface IRemoteDispatch
	{
		// Token: 0x06000079 RID: 121
		[AutoComplete]
		string RemoteDispatchAutoDone(string s);

		// Token: 0x0600007A RID: 122
		[AutoComplete(false)]
		string RemoteDispatchNotAutoDone(string s);
	}
}
