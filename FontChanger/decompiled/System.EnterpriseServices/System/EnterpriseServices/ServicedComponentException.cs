using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x02000049 RID: 73
	[ComVisible(false)]
	[Serializable]
	public sealed class ServicedComponentException : SystemException
	{
		// Token: 0x0600013A RID: 314 RVA: 0x000025B5 File Offset: 0x000007B5
		public ServicedComponentException()
		{
		}

		// Token: 0x0600013B RID: 315 RVA: 0x000024D4 File Offset: 0x000006D4
		public ServicedComponentException(string message)
			: base(message)
		{
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000024EA File Offset: 0x000006EA
		public ServicedComponentException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
