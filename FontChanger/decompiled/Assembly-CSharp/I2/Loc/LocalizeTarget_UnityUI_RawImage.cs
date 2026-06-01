using System;
using UnityEngine;
using UnityEngine.UI;

namespace I2.Loc
{
	// Token: 0x020004B2 RID: 1202
	public class LocalizeTarget_UnityUI_RawImage : LocalizeTarget<RawImage>
	{
		// Token: 0x060027B0 RID: 10160 RVA: 0x000FAB4E File Offset: 0x000F8D4E
		static LocalizeTarget_UnityUI_RawImage()
		{
			LocalizeTarget_UnityUI_RawImage.AutoRegister();
		}

		// Token: 0x060027B1 RID: 10161 RVA: 0x000FAB55 File Offset: 0x000F8D55
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
			LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Type<RawImage, LocalizeTarget_UnityUI_RawImage>
			{
				Name = "RawImage",
				Priority = 100
			});
		}

		// Token: 0x060027B2 RID: 10162 RVA: 0x000FAB74 File Offset: 0x000F8D74
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.Texture;
		}

		// Token: 0x060027B3 RID: 10163 RVA: 0x000FAB77 File Offset: 0x000F8D77
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x060027B4 RID: 10164 RVA: 0x000FAB7A File Offset: 0x000F8D7A
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x060027B5 RID: 10165 RVA: 0x000FAB7D File Offset: 0x000F8D7D
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x060027B6 RID: 10166 RVA: 0x000FAB80 File Offset: 0x000F8D80
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x060027B7 RID: 10167 RVA: 0x000FAB83 File Offset: 0x000F8D83
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = (this.mTarget.mainTexture ? this.mTarget.mainTexture.name : "");
			secondaryTerm = null;
		}

		// Token: 0x060027B8 RID: 10168 RVA: 0x000FABB8 File Offset: 0x000F8DB8
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
			Texture texture = this.mTarget.texture;
			if (texture == null || texture.name != mainTranslation)
			{
				this.mTarget.texture = cmp.FindTranslatedObject<Texture>(mainTranslation);
			}
		}
	}
}
