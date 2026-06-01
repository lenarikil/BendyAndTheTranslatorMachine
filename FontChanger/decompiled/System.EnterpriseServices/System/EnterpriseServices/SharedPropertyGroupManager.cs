using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x0200004C RID: 76
	[ComVisible(false)]
	public sealed class SharedPropertyGroupManager : IEnumerable
	{
		// Token: 0x06000148 RID: 328 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public SharedPropertyGroup CreatePropertyGroup(string name, ref PropertyLockMode dwIsoMode, ref PropertyReleaseMode dwRelMode, out bool fExist)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public IEnumerator GetEnumerator()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public SharedPropertyGroup Group(string name)
		{
			throw new NotImplementedException();
		}
	}
}
