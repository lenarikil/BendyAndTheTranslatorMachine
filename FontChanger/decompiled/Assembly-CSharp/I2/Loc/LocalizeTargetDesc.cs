using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004A6 RID: 1190
	public abstract class LocalizeTargetDesc<T> : ILocalizeTargetDescriptor where T : ILocalizeTarget
	{
		// Token: 0x0600274F RID: 10063 RVA: 0x000F9D29 File Offset: 0x000F7F29
		public override ILocalizeTarget CreateTarget(Localize cmp)
		{
			return ScriptableObject.CreateInstance<T>();
		}

		// Token: 0x06002750 RID: 10064 RVA: 0x000F9D35 File Offset: 0x000F7F35
		public override Type GetTargetType()
		{
			return typeof(T);
		}
	}
}
