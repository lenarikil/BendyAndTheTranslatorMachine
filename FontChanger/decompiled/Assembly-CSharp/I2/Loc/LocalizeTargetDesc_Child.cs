using System;

namespace I2.Loc
{
	// Token: 0x020004AB RID: 1195
	public class LocalizeTargetDesc_Child : LocalizeTargetDesc<LocalizeTarget_UnityStandard_Child>
	{
		// Token: 0x06002777 RID: 10103 RVA: 0x000FA55D File Offset: 0x000F875D
		public override bool CanLocalize(Localize cmp)
		{
			return cmp.transform.childCount > 1;
		}
	}
}
