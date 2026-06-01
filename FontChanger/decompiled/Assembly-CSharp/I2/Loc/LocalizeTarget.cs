using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004A4 RID: 1188
	public abstract class LocalizeTarget<T> : ILocalizeTarget where T : Object
	{
		// Token: 0x06002749 RID: 10057 RVA: 0x000F9C90 File Offset: 0x000F7E90
		public override bool IsValid(Localize cmp)
		{
			if (this.mTarget != null)
			{
				Component component = this.mTarget as Component;
				if (component != null && component.gameObject != cmp.gameObject)
				{
					this.mTarget = default(T);
				}
			}
			if (this.mTarget == null)
			{
				this.mTarget = cmp.GetComponent<T>();
			}
			return this.mTarget != null;
		}

		// Token: 0x04001F5E RID: 8030
		public T mTarget;
	}
}
