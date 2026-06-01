using System;

namespace System.EnterpriseServices
{
	// Token: 0x0200003F RID: 63
	public sealed class ResourcePool
	{
		// Token: 0x060000DB RID: 219 RVA: 0x000021E0 File Offset: 0x000003E0
		[MonoTODO]
		public ResourcePool(ResourcePool.TransactionEndDelegate cb)
		{
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public object GetResource()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public bool PutResource(object resource)
		{
			throw new NotImplementedException();
		}

		// Token: 0x02000040 RID: 64
		// (Invoke) Token: 0x060000DF RID: 223
		public delegate void TransactionEndDelegate(object resource);
	}
}
