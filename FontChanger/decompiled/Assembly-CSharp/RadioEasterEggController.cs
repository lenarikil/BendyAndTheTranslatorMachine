using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x02000160 RID: 352
public class RadioEasterEggController : TMGMonoBehaviour
{
	// Token: 0x060010EA RID: 4330 RVA: 0x00060570 File Offset: 0x0005E770
	public override void Init()
	{
		base.Init();
		if (this.m_Chapter == Chapters.ONE)
		{
			this.m_SongAssetKey = "Audio/EasterEggs/EasterEggKyleBendySong";
			this.m_AchievementAssetKey = AchievementName.CROONER_TUNER;
			return;
		}
		if (this.m_Chapter == Chapters.TWO)
		{
			this.m_SongAssetKey = "Audio/EasterEggs/EasterEggDAGamesBuildOurMachine";
			this.m_AchievementAssetKey = AchievementName.COAST_TO_COAST;
			return;
		}
		if (this.m_Chapter == Chapters.THREE)
		{
			this.m_SongAssetKey = "Audio/EasterEggs/EasterEggInkMusical";
			this.m_AchievementAssetKey = AchievementName.TURN_IT_UP;
			return;
		}
		if (this.m_Chapter == Chapters.FOUR)
		{
			this.m_SongAssetKey = "Audio/EasterEggs/EasterEggJTMusicCantBeErased";
			this.m_AchievementAssetKey = AchievementName.FINGER_WAGGIN;
			return;
		}
		if (this.m_Chapter == Chapters.FIVE)
		{
			this.m_SongAssetKey = "Audio/EasterEggs/EasterEggLonelyAngel";
			this.m_AchievementAssetKey = AchievementName.TOE_TAPPIN;
		}
	}

	// Token: 0x060010EB RID: 4331 RVA: 0x00060611 File Offset: 0x0005E811
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_RadioAudioClip = GameManager.Instance.AssetManager.GetAsset<AudioClip>(this.m_SongAssetKey);
		this.m_Radio.OnInteracted += this.HandleRadioOnInteracted;
	}

	// Token: 0x060010EC RID: 4332 RVA: 0x0006064C File Offset: 0x0005E84C
	private void HandleRadioOnInteracted(object sender, EventArgs e)
	{
		this.m_Radio.OnInteracted -= this.HandleRadioOnInteracted;
		this.m_RadioAudioObject = GameManager.Instance.AudioManager.PlayAtPosition(this.m_RadioAudioClip, this.m_Radio.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_RadioAudioObject.OnComplete += this.HandleRadioAudioOnComplete;
		if (this.m_Container)
		{
			this.m_Container.DOScaleY(1.01f, 0.25f).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
		}
		else
		{
			this.m_Radio.transform.DOScaleY(1.01f, 0.25f).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
		}
		GameManager.Instance.AchievementManager.SetAchievement(this.m_AchievementAssetKey);
		this.CheckAllAchievments();
	}

	// Token: 0x060010ED RID: 4333 RVA: 0x0006072C File Offset: 0x0005E92C
	private void CheckAllAchievments()
	{
		if (GameManager.Instance.AchievementManager.GetAchievement(AchievementName.CROONER_TUNER) && GameManager.Instance.AchievementManager.GetAchievement(AchievementName.COAST_TO_COAST) && GameManager.Instance.AchievementManager.GetAchievement(AchievementName.TURN_IT_UP) && GameManager.Instance.AchievementManager.GetAchievement(AchievementName.FINGER_WAGGIN) && GameManager.Instance.AchievementManager.GetAchievement(AchievementName.TOE_TAPPIN))
		{
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.GOLD_RECORD);
		}
	}

	// Token: 0x060010EE RID: 4334 RVA: 0x000607A8 File Offset: 0x0005E9A8
	private void HandleRadioAudioOnComplete(object sender, EventArgs e)
	{
		this.m_RadioAudioObject.OnComplete -= this.HandleRadioAudioOnComplete;
		if (this.m_Container)
		{
			this.m_Container.DOKill(false);
			this.m_Container.localScale = Vector3.one;
		}
		else
		{
			this.m_Radio.transform.DOKill(false);
			this.m_Radio.transform.localScale = Vector3.one;
		}
		this.m_RadioAudioClip = null;
		if (this.m_RadioAudioObject != null)
		{
			this.m_RadioAudioObject.Clear();
			this.m_RadioAudioObject = null;
		}
	}

	// Token: 0x060010EF RID: 4335 RVA: 0x00060848 File Offset: 0x0005EA48
	protected override void OnDisposed()
	{
		if (this.m_Radio != null)
		{
			this.m_Radio.transform.DOKill(false);
		}
		if (this.m_Container)
		{
			this.m_Container.DOKill(false);
		}
		this.m_RadioAudioClip = null;
		if (this.m_RadioAudioObject != null)
		{
			this.m_RadioAudioObject.Clear();
			this.m_RadioAudioObject = null;
		}
		base.OnDisposed();
	}

	// Token: 0x04000E14 RID: 3604
	[Header("Chapter")]
	[SerializeField]
	private Chapters m_Chapter;

	// Token: 0x04000E15 RID: 3605
	[Header("Interactable")]
	[SerializeField]
	private Interactable m_Radio;

	// Token: 0x04000E16 RID: 3606
	[SerializeField]
	private Transform m_Container;

	// Token: 0x04000E17 RID: 3607
	private AudioObject m_RadioAudioObject;

	// Token: 0x04000E18 RID: 3608
	private AudioClip m_RadioAudioClip;

	// Token: 0x04000E19 RID: 3609
	private string m_SongAssetKey;

	// Token: 0x04000E1A RID: 3610
	private AchievementName m_AchievementAssetKey;
}
