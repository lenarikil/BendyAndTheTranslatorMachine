using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004AA RID: 1194
	public class LocalizeTarget_UnityStandard_AudioSource : LocalizeTarget<AudioSource>
	{
		// Token: 0x0600276D RID: 10093 RVA: 0x000FA477 File Offset: 0x000F8677
		static LocalizeTarget_UnityStandard_AudioSource()
		{
			LocalizeTarget_UnityStandard_AudioSource.AutoRegister();
		}

		// Token: 0x0600276E RID: 10094 RVA: 0x000FA47E File Offset: 0x000F867E
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
			LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Type<AudioSource, LocalizeTarget_UnityStandard_AudioSource>
			{
				Name = "AudioSource",
				Priority = 100
			});
		}

		// Token: 0x0600276F RID: 10095 RVA: 0x000FA49D File Offset: 0x000F869D
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.AudioClip;
		}

		// Token: 0x06002770 RID: 10096 RVA: 0x000FA4A0 File Offset: 0x000F86A0
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06002771 RID: 10097 RVA: 0x000FA4A3 File Offset: 0x000F86A3
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x06002772 RID: 10098 RVA: 0x000FA4A6 File Offset: 0x000F86A6
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06002773 RID: 10099 RVA: 0x000FA4A9 File Offset: 0x000F86A9
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06002774 RID: 10100 RVA: 0x000FA4AC File Offset: 0x000F86AC
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = (this.mTarget.clip ? this.mTarget.clip.name : string.Empty);
			secondaryTerm = null;
		}

		// Token: 0x06002775 RID: 10101 RVA: 0x000FA4E0 File Offset: 0x000F86E0
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
			bool flag = (this.mTarget.isPlaying || this.mTarget.loop) && Application.isPlaying;
			Object clip = this.mTarget.clip;
			AudioClip audioClip = cmp.FindTranslatedObject<AudioClip>(mainTranslation);
			if (clip != audioClip)
			{
				this.mTarget.clip = audioClip;
			}
			if (flag && this.mTarget.clip)
			{
				this.mTarget.Play();
			}
		}
	}
}
