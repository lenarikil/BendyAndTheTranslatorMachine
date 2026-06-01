using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices.Internal
{
	// Token: 0x02000069 RID: 105
	[Guid("d8013eef-730b-45e2-ba24-874b7242c425")]
	public class Publish : IComSoapPublisher
	{
		// Token: 0x0600018D RID: 397 RVA: 0x00002078 File Offset: 0x00000278
		[MonoTODO]
		public Publish()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void CreateMailBox(string RootMailServer, string MailBox, out string SmtpName, out string Domain, out string PhysicalPath, out string Error)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void CreateVirtualRoot(string Operation, string FullUrl, out string BaseUrl, out string VirtualRoot, out string PhysicalPath, out string Error)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void DeleteMailBox(string RootMailServer, string MailBox, out string Error)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void DeleteVirtualRoot(string RootWebServer, string FullUrl, out string Error)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void GacInstall(string AssemblyPath)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void GacRemove(string AssemblyPath)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void GetAssemblyNameForCache(string TypeLibPath, out string CachePath)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public static string GetClientPhysicalPath(bool CreateDir)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public string GetTypeNameFromProgId(string AssemblyPath, string ProgId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public static void ParseUrl(string FullUrl, out string BaseUrl, out string VirtualRoot)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void ProcessClientTlb(string ProgId, string SrcTlbPath, string PhysicalPath, string VRoot, string BaseUrl, string Mode, string Transport, out string AssemblyName, out string TypeName, out string Error)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void ProcessServerTlb(string ProgId, string SrcTlbPath, string PhysicalPath, string Operation, out string strAssemblyName, out string TypeName, out string Error)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void RegisterAssembly(string AssemblyPath)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void UnRegisterAssembly(string AssemblyPath)
		{
			throw new NotImplementedException();
		}
	}
}
