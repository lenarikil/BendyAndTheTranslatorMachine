using System;
using DG.Tweening;
using I2.Loc;
using UnityEngine;

// Token: 0x02000148 RID: 328
public class ArchivesController : BaseController
{
	// Token: 0x06001025 RID: 4133 RVA: 0x0005CFEC File Offset: 0x0005B1EC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.SetupGameSettings();
		GameManager.Instance.HideScreenBlocker(1f, 0f, null);
		this.m_Music = GameManager.Instance.AudioManager.Play("Audio/MUS/CH5/MUS_LonelyAngelViolinEdition", AudioObjectType.MUSIC, -1, false);
		this.m_HenryTrigger.OnEnter += this.HandleHenryOnEnter;
		this.m_HenryTrigger.SetActive(true);
		this.SetupLocalization();
	}

	// Token: 0x06001026 RID: 4134 RVA: 0x0005D060 File Offset: 0x0005B260
	private void SetupGameSettings()
	{
		AudioListener.volume = 0f;
		GameManager.Instance.ParticleManager.Initialize();
		if (GameManager.Instance.GameCamera)
		{
			GameManager.Instance.GameCamera.Brightness.SetBrightness(GameManager.Instance.PlayerSettings.Brightness);
		}
		this.m_Player.SetSensitivity(GameManager.Instance.PlayerSettings.Sensitivity);
		if (GameManager.Instance.AiGlobalNetwork != null)
		{
			GameManager.Instance.AiGlobalNetwork.Dispose();
		}
		GameManager.Instance.UnlockPause();
		DOTweenUtil.DOAudioListenerVolume(1f, 1f, null).SetDelay(0.5f).SetEase(Ease.InQuad);
	}

	// Token: 0x06001027 RID: 4135 RVA: 0x0005D11C File Offset: 0x0005B31C
	private void HandleHenryOnEnter(object sender, EventArgs e)
	{
		this.m_HenryTrigger.OnEnter -= this.HandleHenryOnEnter;
		DOTween.Sequence().InsertCallback(1f, delegate
		{
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.STANDING_PROUD);
		});
	}

	// Token: 0x06001028 RID: 4136 RVA: 0x0005D170 File Offset: 0x0005B370
	private void SetupLocalization()
	{
		if (ArchivesController.localizationParamsManager == null)
		{
			ArchivesController.localizationParamsManager = new ArchivesController.LocalizationSupport();
			if (!LocalizationManager.ParamManagers.Contains(ArchivesController.localizationParamsManager))
			{
				Debug.Log("<color=green>-- Adding Localization Support object for Globals replacement --</color>", this);
				LocalizationManager.ParamManagers.Add(ArchivesController.localizationParamsManager);
				LocalizationManager.LocalizeAll(true);
			}
		}
	}

	// Token: 0x06001029 RID: 4137 RVA: 0x0005D1BF File Offset: 0x0005B3BF
	protected override void OnDisposed()
	{
		if (this.m_Music != null)
		{
			this.m_Music.Clear();
			this.m_Music = null;
		}
		base.OnDisposed();
	}

	// Token: 0x04000D99 RID: 3481
	[SerializeField]
	private PlayerController m_Player;

	// Token: 0x04000D9A RID: 3482
	[SerializeField]
	private EventTrigger m_HenryTrigger;

	// Token: 0x04000D9B RID: 3483
	private AudioObject m_Music;

	// Token: 0x04000D9C RID: 3484
	protected static ILocalizationParamsManager localizationParamsManager;

	// Token: 0x02000573 RID: 1395
	protected class LocalizationSupport : ILocalizationParamsManager
	{
		// Token: 0x06002ACC RID: 10956 RVA: 0x00104F28 File Offset: 0x00103128
		public string GetParameterValue(string Param)
		{
			if (Param == "N")
			{
				return "\n";
			}
			return null;
		}
	}
}
