using System;
using System.Security.Principal;

namespace System.Net
{
	// Token: 0x0200068A RID: 1674
	public class HttpListenerBasicIdentity : GenericIdentity
	{
		// Token: 0x060034DC RID: 13532 RVA: 0x000B8FB1 File Offset: 0x000B71B1
		public HttpListenerBasicIdentity(string username, string password)
			: base(username, "Basic")
		{
			this.password = password;
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x060034DD RID: 13533 RVA: 0x000B8FC6 File Offset: 0x000B71C6
		public virtual string Password
		{
			get
			{
				return this.password;
			}
		}

		// Token: 0x04001EDF RID: 7903
		private string password;
	}
}
