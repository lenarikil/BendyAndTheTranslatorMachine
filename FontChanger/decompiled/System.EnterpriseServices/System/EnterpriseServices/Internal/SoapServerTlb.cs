using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices.Internal
{
	// Token: 0x0200006C RID: 108
	[Guid("F6B6768F-F99E-4152-8ED2-0412F78517FB")]
	public sealed class SoapServerTlb : ISoapServerTlb
	{
		// Token: 0x060001A1 RID: 417 RVA: 0x00002078 File Offset: 0x00000278
		[MonoTODO]
		public SoapServerTlb()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void AddServerTlb(string progId, string classId, string interfaceId, string srcTlbPath, string rootWebServer, string inBaseUrl, string inVirtualRoot, string clientActivated, string wellKnown, string discoFile, string operation, out string strAssemblyName, out string typeName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void DeleteServerTlb(string progId, string classId, string interfaceId, string srcTlbPath, string rootWebServer, string baseUrl, string virtualRoot, string operation, string assemblyName, string typeName)
		{
			throw new NotImplementedException();
		}
	}
}
