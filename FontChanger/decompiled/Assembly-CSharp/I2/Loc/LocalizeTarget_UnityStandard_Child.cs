using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004AC RID: 1196
	public class LocalizeTarget_UnityStandard_Child : LocalizeTarget<GameObject>
	{
		// Token: 0x06002779 RID: 10105 RVA: 0x000FA575 File Offset: 0x000F8775
		static LocalizeTarget_UnityStandard_Child()
		{
			LocalizeTarget_UnityStandard_Child.AutoRegister();
		}

		// Token: 0x0600277A RID: 10106 RVA: 0x000FA57C File Offset: 0x000F877C
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
			LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Child
			{
				Name = "Child",
				Priority = 200
			});
		}

		// Token: 0x0600277B RID: 10107 RVA: 0x000FA59E File Offset: 0x000F879E
		public override bool IsValid(Localize cmp)
		{
			return cmp.transform.childCount > 1;
		}

		// Token: 0x0600277C RID: 10108 RVA: 0x000FA5AE File Offset: 0x000F87AE
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.GameObject;
		}

		// Token: 0x0600277D RID: 10109 RVA: 0x000FA5B1 File Offset: 0x000F87B1
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x0600277E RID: 10110 RVA: 0x000FA5B4 File Offset: 0x000F87B4
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x0600277F RID: 10111 RVA: 0x000FA5B7 File Offset: 0x000F87B7
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06002780 RID: 10112 RVA: 0x000FA5BA File Offset: 0x000F87BA
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x000FA5BD File Offset: 0x000F87BD
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = cmp.name;
			secondaryTerm = null;
		}

		// Token: 0x06002782 RID: 10114 RVA: 0x000FA5CC File Offset: 0x000F87CC
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
			if (string.IsNullOrEmpty(mainTranslation))
			{
				return;
			}
			Transform transform = cmp.transform;
			string text = mainTranslation;
			int num = mainTranslation.LastIndexOfAny(LanguageSourceData.CategorySeparators);
			if (num >= 0)
			{
				text = text.Substring(num + 1);
			}
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				child.gameObject.SetActive(child.name == text);
			}
		}
	}
}
