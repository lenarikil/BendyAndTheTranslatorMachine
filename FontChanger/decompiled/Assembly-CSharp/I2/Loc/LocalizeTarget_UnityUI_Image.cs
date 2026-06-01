using System;
using UnityEngine;
using UnityEngine.UI;

namespace I2.Loc
{
	// Token: 0x020004B1 RID: 1201
	public class LocalizeTarget_UnityUI_Image : LocalizeTarget<Image>
	{
		// Token: 0x060027A6 RID: 10150 RVA: 0x000FAA2D File Offset: 0x000F8C2D
		static LocalizeTarget_UnityUI_Image()
		{
			LocalizeTarget_UnityUI_Image.AutoRegister();
		}

		// Token: 0x060027A7 RID: 10151 RVA: 0x000FAA34 File Offset: 0x000F8C34
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
			LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Type<Image, LocalizeTarget_UnityUI_Image>
			{
				Name = "Image",
				Priority = 100
			});
		}

		// Token: 0x060027A8 RID: 10152 RVA: 0x000FAA53 File Offset: 0x000F8C53
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x060027A9 RID: 10153 RVA: 0x000FAA56 File Offset: 0x000F8C56
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x060027AA RID: 10154 RVA: 0x000FAA59 File Offset: 0x000F8C59
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x060027AB RID: 10155 RVA: 0x000FAA5C File Offset: 0x000F8C5C
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			if (!(this.mTarget.sprite == null))
			{
				return eTermType.Sprite;
			}
			return eTermType.Texture;
		}

		// Token: 0x060027AC RID: 10156 RVA: 0x000FAA74 File Offset: 0x000F8C74
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x060027AD RID: 10157 RVA: 0x000FAA78 File Offset: 0x000F8C78
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = (this.mTarget.mainTexture ? this.mTarget.mainTexture.name : "");
			if (this.mTarget.sprite != null && this.mTarget.sprite.name != primaryTerm)
			{
				primaryTerm = primaryTerm + "." + this.mTarget.sprite.name;
			}
			secondaryTerm = null;
		}

		// Token: 0x060027AE RID: 10158 RVA: 0x000FAB04 File Offset: 0x000F8D04
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
			Sprite sprite = this.mTarget.sprite;
			if (sprite == null || sprite.name != mainTranslation)
			{
				this.mTarget.sprite = cmp.FindTranslatedObject<Sprite>(mainTranslation);
			}
		}
	}
}
