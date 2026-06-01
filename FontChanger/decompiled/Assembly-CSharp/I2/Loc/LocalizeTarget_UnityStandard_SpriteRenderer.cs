using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004AF RID: 1199
	public class LocalizeTarget_UnityStandard_SpriteRenderer : LocalizeTarget<SpriteRenderer>
	{
		// Token: 0x06002792 RID: 10130 RVA: 0x000FA7D2 File Offset: 0x000F89D2
		static LocalizeTarget_UnityStandard_SpriteRenderer()
		{
			LocalizeTarget_UnityStandard_SpriteRenderer.AutoRegister();
		}

		// Token: 0x06002793 RID: 10131 RVA: 0x000FA7D9 File Offset: 0x000F89D9
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
			LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Type<SpriteRenderer, LocalizeTarget_UnityStandard_SpriteRenderer>
			{
				Name = "SpriteRenderer",
				Priority = 100
			});
		}

		// Token: 0x06002794 RID: 10132 RVA: 0x000FA7F8 File Offset: 0x000F89F8
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.Sprite;
		}

		// Token: 0x06002795 RID: 10133 RVA: 0x000FA7FB File Offset: 0x000F89FB
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x000FA7FE File Offset: 0x000F89FE
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x000FA801 File Offset: 0x000F8A01
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06002798 RID: 10136 RVA: 0x000FA804 File Offset: 0x000F8A04
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x000FA807 File Offset: 0x000F8A07
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = ((this.mTarget.sprite != null) ? this.mTarget.sprite.name : string.Empty);
			secondaryTerm = null;
		}

		// Token: 0x0600279A RID: 10138 RVA: 0x000FA83C File Offset: 0x000F8A3C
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
