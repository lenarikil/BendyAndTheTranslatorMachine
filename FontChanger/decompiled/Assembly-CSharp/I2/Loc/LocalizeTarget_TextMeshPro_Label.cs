using System;
using TMPro;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004A8 RID: 1192
	public class LocalizeTarget_TextMeshPro_Label : LocalizeTarget<TextMeshPro>
	{
		// Token: 0x06002755 RID: 10069 RVA: 0x000F9D9E File Offset: 0x000F7F9E
		static LocalizeTarget_TextMeshPro_Label()
		{
			LocalizeTarget_TextMeshPro_Label.AutoRegister();
		}

		// Token: 0x06002756 RID: 10070 RVA: 0x000F9DA5 File Offset: 0x000F7FA5
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
			LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Type<TextMeshPro, LocalizeTarget_TextMeshPro_Label>
			{
				Name = "TextMeshPro Label",
				Priority = 100
			});
		}

		// Token: 0x06002757 RID: 10071 RVA: 0x000F9DC4 File Offset: 0x000F7FC4
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06002758 RID: 10072 RVA: 0x000F9DC7 File Offset: 0x000F7FC7
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Font;
		}

		// Token: 0x06002759 RID: 10073 RVA: 0x000F9DCA File Offset: 0x000F7FCA
		public override bool CanUseSecondaryTerm()
		{
			return true;
		}

		// Token: 0x0600275A RID: 10074 RVA: 0x000F9DCD File Offset: 0x000F7FCD
		public override bool AllowMainTermToBeRTL()
		{
			return true;
		}

		// Token: 0x0600275B RID: 10075 RVA: 0x000F9DD0 File Offset: 0x000F7FD0
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x0600275C RID: 10076 RVA: 0x000F9DD4 File Offset: 0x000F7FD4
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = (this.mTarget ? this.mTarget.text : null);
			secondaryTerm = ((this.mTarget.font != null) ? this.mTarget.font.name : string.Empty);
		}

		// Token: 0x0600275D RID: 10077 RVA: 0x000F9E2C File Offset: 0x000F802C
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
			TMP_FontAsset tmp_FontAsset = cmp.GetSecondaryTranslatedObj<TMP_FontAsset>(ref mainTranslation, ref secondaryTranslation);
			if (tmp_FontAsset != null)
			{
				LocalizeTarget_TextMeshPro_Label.SetFont(this.mTarget, tmp_FontAsset);
			}
			else
			{
				Material secondaryTranslatedObj = cmp.GetSecondaryTranslatedObj<Material>(ref mainTranslation, ref secondaryTranslation);
				if (secondaryTranslatedObj != null && this.mTarget.fontMaterial != secondaryTranslatedObj)
				{
					if (!secondaryTranslatedObj.name.StartsWith(this.mTarget.font.name, StringComparison.Ordinal))
					{
						tmp_FontAsset = LocalizeTarget_TextMeshPro_Label.GetTMPFontFromMaterial(cmp, secondaryTranslation.EndsWith(secondaryTranslatedObj.name, StringComparison.Ordinal) ? secondaryTranslation : secondaryTranslatedObj.name);
						if (tmp_FontAsset != null)
						{
							LocalizeTarget_TextMeshPro_Label.SetFont(this.mTarget, tmp_FontAsset);
						}
					}
					LocalizeTarget_TextMeshPro_Label.SetMaterial(this.mTarget, secondaryTranslatedObj);
				}
			}
			if (this.mInitializeAlignment)
			{
				this.mInitializeAlignment = false;
				this.mAlignmentWasRTL = LocalizationManager.IsRight2Left;
				LocalizeTarget_TextMeshPro_Label.InitAlignment_TMPro(this.mAlignmentWasRTL, this.mTarget.alignment, out this.mAlignment_LTR, out this.mAlignment_RTL);
			}
			else
			{
				TextAlignmentOptions textAlignmentOptions;
				TextAlignmentOptions textAlignmentOptions2;
				LocalizeTarget_TextMeshPro_Label.InitAlignment_TMPro(this.mAlignmentWasRTL, this.mTarget.alignment, out textAlignmentOptions, out textAlignmentOptions2);
				if ((this.mAlignmentWasRTL && this.mAlignment_RTL != textAlignmentOptions2) || (!this.mAlignmentWasRTL && this.mAlignment_LTR != textAlignmentOptions))
				{
					this.mAlignment_LTR = textAlignmentOptions;
					this.mAlignment_RTL = textAlignmentOptions2;
				}
				this.mAlignmentWasRTL = LocalizationManager.IsRight2Left;
			}
			if (mainTranslation != null && this.mTarget.text != mainTranslation)
			{
				if (mainTranslation != null && cmp.CorrectAlignmentForRTL)
				{
					this.mTarget.alignment = (LocalizationManager.IsRight2Left ? this.mAlignment_RTL : this.mAlignment_LTR);
					this.mTarget.isRightToLeftText = LocalizationManager.IsRight2Left;
					if (LocalizationManager.IsRight2Left)
					{
						mainTranslation = I2Utils.ReverseText(mainTranslation);
					}
				}
				this.mTarget.text = mainTranslation;
			}
		}

		// Token: 0x0600275E RID: 10078 RVA: 0x000F9FE4 File Offset: 0x000F81E4
		internal static TMP_FontAsset GetTMPFontFromMaterial(Localize cmp, string matName)
		{
			string text = " .\\/-[]()";
			int i = matName.Length - 1;
			while (i > 0)
			{
				while (i > 0 && text.IndexOf(matName[i]) >= 0)
				{
					i--;
				}
				if (i <= 0)
				{
					break;
				}
				string text2 = matName.Substring(0, i + 1);
				TMP_FontAsset @object = cmp.GetObject<TMP_FontAsset>(text2);
				if (@object != null)
				{
					return @object;
				}
				while (i > 0 && text.IndexOf(matName[i]) < 0)
				{
					i--;
				}
			}
			return null;
		}

		// Token: 0x0600275F RID: 10079 RVA: 0x000FA05C File Offset: 0x000F825C
		internal static void InitAlignment_TMPro(bool isRTL, TextAlignmentOptions alignment, out TextAlignmentOptions alignLTR, out TextAlignmentOptions alignRTL)
		{
			alignRTL = alignment;
			alignLTR = alignment;
			if (isRTL)
			{
				switch (alignment)
				{
				case TextAlignmentOptions.TopLeft:
					alignLTR = TextAlignmentOptions.TopRight;
					return;
				case TextAlignmentOptions.Top:
				case TextAlignmentOptions.TopJustified:
				case TextAlignmentOptions.Center:
				case TextAlignmentOptions.Justified:
				case TextAlignmentOptions.Bottom:
				case TextAlignmentOptions.BottomJustified:
				case TextAlignmentOptions.Baseline:
				case TextAlignmentOptions.BaselineJustified:
				case TextAlignmentOptions.Midline:
				case TextAlignmentOptions.MidlineJustified:
				case TextAlignmentOptions.Capline:
					break;
				case TextAlignmentOptions.TopRight:
					alignLTR = TextAlignmentOptions.TopLeft;
					return;
				case TextAlignmentOptions.Left:
					alignLTR = TextAlignmentOptions.Right;
					return;
				case TextAlignmentOptions.Right:
					alignLTR = TextAlignmentOptions.Left;
					return;
				case TextAlignmentOptions.BottomLeft:
					alignLTR = TextAlignmentOptions.BottomRight;
					return;
				case TextAlignmentOptions.BottomRight:
					alignLTR = TextAlignmentOptions.BottomLeft;
					return;
				case TextAlignmentOptions.BaselineLeft:
					alignLTR = TextAlignmentOptions.BaselineRight;
					return;
				case TextAlignmentOptions.BaselineRight:
					alignLTR = TextAlignmentOptions.BaselineLeft;
					return;
				case TextAlignmentOptions.MidlineLeft:
					alignLTR = TextAlignmentOptions.MidlineRight;
					return;
				case TextAlignmentOptions.MidlineRight:
					alignLTR = TextAlignmentOptions.MidlineLeft;
					return;
				case TextAlignmentOptions.CaplineLeft:
					alignLTR = TextAlignmentOptions.CaplineRight;
					return;
				case TextAlignmentOptions.CaplineRight:
					alignLTR = TextAlignmentOptions.CaplineLeft;
					return;
				default:
					return;
				}
			}
			else
			{
				switch (alignment)
				{
				case TextAlignmentOptions.TopLeft:
					alignRTL = TextAlignmentOptions.TopRight;
					return;
				case TextAlignmentOptions.Top:
				case TextAlignmentOptions.TopJustified:
				case TextAlignmentOptions.Center:
				case TextAlignmentOptions.Justified:
				case TextAlignmentOptions.Bottom:
				case TextAlignmentOptions.BottomJustified:
				case TextAlignmentOptions.Baseline:
				case TextAlignmentOptions.BaselineJustified:
				case TextAlignmentOptions.Midline:
				case TextAlignmentOptions.MidlineJustified:
				case TextAlignmentOptions.Capline:
					break;
				case TextAlignmentOptions.TopRight:
					alignRTL = TextAlignmentOptions.TopLeft;
					return;
				case TextAlignmentOptions.Left:
					alignRTL = TextAlignmentOptions.Right;
					return;
				case TextAlignmentOptions.Right:
					alignRTL = TextAlignmentOptions.Left;
					return;
				case TextAlignmentOptions.BottomLeft:
					alignRTL = TextAlignmentOptions.BottomRight;
					return;
				case TextAlignmentOptions.BottomRight:
					alignRTL = TextAlignmentOptions.BottomLeft;
					return;
				case TextAlignmentOptions.BaselineLeft:
					alignRTL = TextAlignmentOptions.BaselineRight;
					return;
				case TextAlignmentOptions.BaselineRight:
					alignRTL = TextAlignmentOptions.BaselineLeft;
					return;
				case TextAlignmentOptions.MidlineLeft:
					alignRTL = TextAlignmentOptions.MidlineRight;
					return;
				case TextAlignmentOptions.MidlineRight:
					alignRTL = TextAlignmentOptions.MidlineLeft;
					return;
				case TextAlignmentOptions.CaplineLeft:
					alignRTL = TextAlignmentOptions.CaplineRight;
					break;
				case TextAlignmentOptions.CaplineRight:
					alignRTL = TextAlignmentOptions.CaplineLeft;
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x000FA1AA File Offset: 0x000F83AA
		internal static void SetFont(TMP_Text label, TMP_FontAsset newFont)
		{
			if (label.font != newFont)
			{
				label.font = newFont;
			}
			if (label != null)
			{
				LocalizeTarget_TextMeshPro_Label.SetFont(label, newFont);
			}
		}

		// Token: 0x06002761 RID: 10081 RVA: 0x000FA1D1 File Offset: 0x000F83D1
		internal static void SetMaterial(TMP_Text label, Material newMat)
		{
			if (label.fontSharedMaterial != newMat)
			{
				label.fontSharedMaterial = newMat;
			}
			if (label != null)
			{
				LocalizeTarget_TextMeshPro_Label.SetMaterial(label, newMat);
			}
		}

		// Token: 0x04001F61 RID: 8033
		private TextAlignmentOptions mAlignment_RTL = TextAlignmentOptions.Right;

		// Token: 0x04001F62 RID: 8034
		private TextAlignmentOptions mAlignment_LTR = TextAlignmentOptions.Left;

		// Token: 0x04001F63 RID: 8035
		private bool mAlignmentWasRTL;

		// Token: 0x04001F64 RID: 8036
		private bool mInitializeAlignment = true;
	}
}
