using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004BC RID: 1212
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
	public class I2RuntimeInitialize : RuntimeInitializeOnLoadMethodAttribute
	{
		// Token: 0x060027DE RID: 10206 RVA: 0x000FB3C6 File Offset: 0x000F95C6
		public I2RuntimeInitialize()
			: base(RuntimeInitializeLoadType.BeforeSceneLoad)
		{
		}
	}
}
