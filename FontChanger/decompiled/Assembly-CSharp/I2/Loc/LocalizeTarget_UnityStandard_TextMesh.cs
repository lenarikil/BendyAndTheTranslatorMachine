using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004B0 RID: 1200
	public class LocalizeTarget_UnityStandard_TextMesh : LocalizeTarget<TextMesh>
	{
		// Token: 0x0600279C RID: 10140 RVA: 0x000FA886 File Offset: 0x000F8A86
		static LocalizeTarget_UnityStandard_TextMesh()
		{
			LocalizeTarget_UnityStandard_TextMesh.AutoRegister();
		}

		// Token: 0x0600279D RID: 10141 RVA: 0x000FA88D File Offset: 0x000F8A8D
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
			LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Type<TextMesh, LocalizeTarget_UnityStandard_TextMesh>
			{
				Name = "TextMesh",
				Priority = 100
			});
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x000FA8AC File Offset: 0x000F8AAC
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x000FA8AF File Offset: 0x000F8AAF
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Font;
		}

		// Token: 0x060027A0 RID: 10144 RVA: 0x000FA8B2 File Offset: 0x000F8AB2
		public override bool CanUseSecondaryTerm()
		{
			return true;
		}

		// Token: 0x060027A1 RID: 10145 RVA: 0x000FA8B5 File Offset: 0x000F8AB5
		public override bool AllowMainTermToBeRTL()
		{
			return true;
		}

		// Token: 0x060027A2 RID: 10146 RVA: 0x000FA8B8 File Offset: 0x000F8AB8
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x060027A3 RID: 10147 RVA: 0x000FA8BC File Offset: 0x000F8ABC
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = (this.mTarget ? this.mTarget.text : null);
			secondaryTerm = ((string.IsNullOrEmpty(Secondary) && this.mTarget.font != null) ? this.mTarget.font.name : null);
		}

		// Token: 0x060027A4 RID: 10148 RVA: 0x000FA918 File Offset: 0x000F8B18
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
			Font secondaryTranslatedObj = cmp.GetSecondaryTranslatedObj<Font>(ref mainTranslation, ref secondaryTranslation);
			if (secondaryTranslatedObj != null && this.mTarget.font != secondaryTranslatedObj)
			{
				this.mTarget.font = secondaryTranslatedObj;
			}
			if (this.mInitializeAlignment)
			{
				this.mInitializeAlignment = false;
				this.mAlignment_LTR = (this.mAlignment_RTL = this.mTarget.alignment);
				if (LocalizationManager.IsRight2Left && this.mAlignment_RTL == TextAlignment.Right)
				{
					this.mAlignment_LTR = TextAlignment.Left;
				}
				if (!LocalizationManager.IsRight2Left && this.mAlignment_LTR == TextAlignment.Left)
				{
					this.mAlignment_RTL = TextAlignment.Right;
				}
			}
			if (mainTranslation != null && this.mTarget.text != mainTranslation)
			{
				if (cmp.CorrectAlignmentForRTL && this.mTarget.alignment != TextAlignment.Center)
				{
					this.mTarget.alignment = (LocalizationManager.IsRight2Left ? this.mAlignment_RTL : this.mAlignment_LTR);
				}
				this.mTarget.font.RequestCharactersInTexture(mainTranslation);
				this.mTarget.text = mainTranslation;
			}
		}

		// Token: 0x04001F69 RID: 8041
		private TextAlignment mAlignment_RTL = TextAlignment.Right;

		// Token: 0x04001F6A RID: 8042
		private TextAlignment mAlignment_LTR;

		// Token: 0x04001F6B RID: 8043
		private bool mAlignmentWasRTL;

		// Token: 0x04001F6C RID: 8044
		private bool mInitializeAlignment = true;
	}
}
