using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices.Internal
{
	// Token: 0x0200006D RID: 109
	[Guid("CAA817CC-0C04-4d22-A05C-2B7E162F4E8F")]
	public sealed class SoapServerVRoot : ISoapServerVRoot
	{
		// Token: 0x060001A4 RID: 420 RVA: 0x00002078 File Offset: 0x00000278
		[MonoTODO]
		public SoapServerVRoot()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void CreateVirtualRootEx(string rootWebServer, string inBaseUrl, string inVirtualRoot, string homePage, string discoFile, string secureSockets, string authentication, string operation, out string baseUrl, out string virtualRoot, out string physicalPath)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void DeleteVirtualRootEx(string rootWebServer, string inBaseUrl, string inVirtualRoot)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void GetVirtualRootStatus(string RootWebServer, string inBaseUrl, string inVirtualRoot, out string Exists, out string SSL, out string WindowsAuth, out string Anonymous, out string HomePage, out string DiscoFile, out string PhysicalPath, out string BaseUrl, out string VirtualRoot)
		{
			throw new NotImplementedException();
		}
	}
}
