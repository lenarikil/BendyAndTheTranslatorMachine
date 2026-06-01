using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x0200002A RID: 42
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("8165B19E-8D3A-4d0b-80C8-97DE310DB583")]
	public interface IServicedComponentInfo
	{
		// Token: 0x06000088 RID: 136
		void GetComponentInfo(ref int infoMask, out string[] infoArray);
	}
}
