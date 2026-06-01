using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004A3 RID: 1187
	public abstract class ILocalizeTarget : ScriptableObject
	{
		// Token: 0x06002740 RID: 10048
		public abstract bool IsValid(Localize cmp);

		// Token: 0x06002741 RID: 10049
		public abstract void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm);

		// Token: 0x06002742 RID: 10050
		public abstract void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation);

		// Token: 0x06002743 RID: 10051
		public abstract bool CanUseSecondaryTerm();

		// Token: 0x06002744 RID: 10052
		public abstract bool AllowMainTermToBeRTL();

		// Token: 0x06002745 RID: 10053
		public abstract bool AllowSecondTermToBeRTL();

		// Token: 0x06002746 RID: 10054
		public abstract eTermType GetPrimaryTermType(Localize cmp);

		// Token: 0x06002747 RID: 10055
		public abstract eTermType GetSecondaryTermType(Localize cmp);
	}
}
