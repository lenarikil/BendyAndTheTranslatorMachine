using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices.Internal
{
	// Token: 0x02000063 RID: 99
	[Guid("d8013ef1-730b-45e2-ba24-874b7242c425")]
	public class IISVirtualRoot : IComSoapIISVRoot
	{
		// Token: 0x0600017F RID: 383 RVA: 0x00002078 File Offset: 0x00000278
		[MonoTODO]
		public IISVirtualRoot()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void Create(string RootWeb, string inPhysicalDirectory, string VirtualDirectory, out string Error)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public void Delete(string RootWeb, string PhysicalDirectory, string VirtualDirectory, out string Error)
		{
			throw new NotImplementedException();
		}
	}
}
