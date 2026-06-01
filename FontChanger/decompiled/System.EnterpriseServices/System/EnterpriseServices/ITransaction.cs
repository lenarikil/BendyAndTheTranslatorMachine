using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x0200002D RID: 45
	[Guid("0FB15084-AF41-11CE-BD2B-204C4F4F5020")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface ITransaction
	{
		// Token: 0x0600008F RID: 143
		void Abort(ref BOID pboidReason, int fRetaining, int fAsync);

		// Token: 0x06000090 RID: 144
		void Commit(int fRetaining, int grfTC, int grfRM);

		// Token: 0x06000091 RID: 145
		void GetTransactionInfo(out XACTTRANSINFO pinfo);
	}
}
