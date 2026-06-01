using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004A7 RID: 1191
	public class LocalizeTargetDesc_Type<T, G> : LocalizeTargetDesc<G> where T : Object where G : LocalizeTarget<T>
	{
		// Token: 0x06002752 RID: 10066 RVA: 0x000F9D49 File Offset: 0x000F7F49
		public override bool CanLocalize(Localize cmp)
		{
			return cmp.GetComponent<T>() != null;
		}

		// Token: 0x06002753 RID: 10067 RVA: 0x000F9D5C File Offset: 0x000F7F5C
		public override ILocalizeTarget CreateTarget(Localize cmp)
		{
			T component = cmp.GetComponent<T>();
			if (component == null)
			{
				return null;
			}
			G g = ScriptableObject.CreateInstance<G>();
			g.mTarget = component;
			return g;
		}
	}
}
