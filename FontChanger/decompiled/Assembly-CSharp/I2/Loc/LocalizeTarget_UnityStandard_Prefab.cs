using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004AE RID: 1198
	public class LocalizeTarget_UnityStandard_Prefab : LocalizeTarget<GameObject>
	{
		// Token: 0x06002786 RID: 10118 RVA: 0x000FA64B File Offset: 0x000F884B
		static LocalizeTarget_UnityStandard_Prefab()
		{
			LocalizeTarget_UnityStandard_Prefab.AutoRegister();
		}

		// Token: 0x06002787 RID: 10119 RVA: 0x000FA652 File Offset: 0x000F8852
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
			LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Prefab
			{
				Name = "Prefab",
				Priority = 250
			});
		}

		// Token: 0x06002788 RID: 10120 RVA: 0x000FA674 File Offset: 0x000F8874
		public override bool IsValid(Localize cmp)
		{
			return true;
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x000FA677 File Offset: 0x000F8877
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.GameObject;
		}

		// Token: 0x0600278A RID: 10122 RVA: 0x000FA67A File Offset: 0x000F887A
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x0600278B RID: 10123 RVA: 0x000FA67D File Offset: 0x000F887D
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x0600278C RID: 10124 RVA: 0x000FA680 File Offset: 0x000F8880
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x0600278D RID: 10125 RVA: 0x000FA683 File Offset: 0x000F8883
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x0600278E RID: 10126 RVA: 0x000FA686 File Offset: 0x000F8886
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = cmp.name;
			secondaryTerm = null;
		}

		// Token: 0x0600278F RID: 10127 RVA: 0x000FA698 File Offset: 0x000F8898
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
			if (string.IsNullOrEmpty(mainTranslation))
			{
				return;
			}
			if (this.mTarget && this.mTarget.name == mainTranslation)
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
			Transform transform2 = this.InstantiateNewPrefab(cmp, mainTranslation);
			if (transform2 == null)
			{
				return;
			}
			transform2.name = text;
			for (int i = transform.childCount - 1; i >= 0; i--)
			{
				Transform child = transform.GetChild(i);
				if (child != transform2)
				{
					Object.Destroy(child.gameObject);
				}
			}
		}

		// Token: 0x06002790 RID: 10128 RVA: 0x000FA744 File Offset: 0x000F8944
		private Transform InstantiateNewPrefab(Localize cmp, string mainTranslation)
		{
			GameObject gameObject = cmp.FindTranslatedObject<GameObject>(mainTranslation);
			if (gameObject == null)
			{
				return null;
			}
			GameObject mTarget = this.mTarget;
			this.mTarget = Object.Instantiate<GameObject>(gameObject);
			if (this.mTarget == null)
			{
				return null;
			}
			Transform transform = cmp.transform;
			Transform transform2 = this.mTarget.transform;
			transform2.SetParent(transform);
			Transform transform3 = (mTarget ? mTarget.transform : transform);
			transform2.rotation = transform3.rotation;
			transform2.position = transform3.position;
			return transform2;
		}
	}
}
