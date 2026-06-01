using System;

namespace System.Net
{
	// Token: 0x0200069F RID: 1695
	public interface IWebProxyScript
	{
		// Token: 0x06003648 RID: 13896
		void Close();

		// Token: 0x06003649 RID: 13897
		bool Load(Uri scriptLocation, string script, Type helperType);

		// Token: 0x0600364A RID: 13898
		string Run(string url, string host);
	}
}
