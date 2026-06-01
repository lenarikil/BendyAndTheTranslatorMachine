using System;
using UnityEngine;

// Token: 0x02000046 RID: 70
public class CH1AudioLogsController : BaseController
{
	// Token: 0x060002A5 RID: 677 RVA: 0x0000F26C File Offset: 0x0000D46C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Wally_01 = GameManager.Instance.AssetManager.GetAsset<AudioClip>("Audio/DIA/CH1/AudioLogs/ch1_audiolog_wally");
		this.m_Thomas_01 = GameManager.Instance.AssetManager.GetAsset<AudioClip>("Audio/DIA/CH1/AudioLogs/ch1_audiolog_thomas");
		this.m_AudioLogWally01.OnInteracted += this.HandleAudioLogWally01OnInteracted;
		this.m_AudioLogThomas01.OnInteracted += this.HandleAudioLogThomas01OnInteracted;
	}

	// Token: 0x060002A6 RID: 678 RVA: 0x0000F2E4 File Offset: 0x0000D4E4
	private void HandleAudioLogWally01OnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogWally01.SetActive(false);
		this.m_AudioLogWally01.OnInteracted -= this.HandleAudioLogWally01OnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogWally01.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_WALLY",
			Log = "AudioLog/WALLY_OFFERING_TO_THE_DOGS",
			LogWorldPosition = this.m_AudioLogWally01.transform.position
		}, this.m_AudioLogWally01, this.m_Wally_01, new Action(this.HandleAudioWally01OnComplete));
	}

	// Token: 0x060002A7 RID: 679 RVA: 0x0000F380 File Offset: 0x0000D580
	private void HandleAudioWally01OnComplete()
	{
		if (this.m_ActiveAudioClip == this.m_Wally_01)
		{
			this.m_AudioLogController.PlayOut();
		}
		this.m_AudioLogWally01.SetActive(true);
		this.m_AudioLogWally01.OnInteracted += this.HandleAudioLogWally01OnInteracted;
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x0000F3D0 File Offset: 0x0000D5D0
	private void HandleAudioLogThomas01OnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogThomas01.SetActive(false);
		this.m_AudioLogThomas01.OnInteracted -= this.HandleAudioLogThomas01OnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogThomas01.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_THOMAS",
			Log = "AudioLog/THOMAS_DIRTY_JOB",
			LogWorldPosition = this.m_AudioLogThomas01.transform.position
		}, this.m_AudioLogThomas01, this.m_Thomas_01, new Action(this.HandleAudioThomas01OnComplete));
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x0000F46C File Offset: 0x0000D66C
	private void HandleAudioThomas01OnComplete()
	{
		if (this.m_ActiveAudioClip == this.m_Thomas_01)
		{
			this.m_AudioLogController.PlayOut();
		}
		this.m_AudioLogThomas01.SetActive(true);
		this.m_AudioLogThomas01.OnInteracted += this.HandleAudioLogThomas01OnInteracted;
	}

	// Token: 0x060002AA RID: 682 RVA: 0x0000F4BA File Offset: 0x0000D6BA
	private void PlayAudioLog(AudioLogDataVO vo, AudioLog audioLog, AudioClip audioClip, Action onComplete)
	{
		this.AudioControllerReset();
		this.m_ActiveAudioClip = audioClip;
		this.m_AudioLogController = GameManager.Instance.UIManager.Show<AudioLogModalController>("UI/Modals/AudioLogModalController", "MODAL", vo);
		audioLog.Play(this.m_ActiveAudioClip, onComplete);
	}

	// Token: 0x060002AB RID: 683 RVA: 0x0000F4F7 File Offset: 0x0000D6F7
	private void AudioControllerReset()
	{
		if (this.m_AudioLogController != null)
		{
			this.m_AudioLogController.Dispose();
			this.m_AudioLogController = null;
		}
	}

	// Token: 0x060002AC RID: 684 RVA: 0x0000F51C File Offset: 0x0000D71C
	private void TryAudioLogAchievement(int id)
	{
		if (!GameManager.Instance.GameData.CH1AchievementData.AudioLogs.Contains(id))
		{
			GameManager.Instance.GameData.CH1AchievementData.AudioLogs.Add(id);
		}
		if (GameManager.Instance.GameData.CH1AchievementData.AudioLogs.Count >= 2)
		{
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.THE_PAST_SPEAKS);
		}
		AudioLogAllAchievements.Check();
	}

	// Token: 0x060002AD RID: 685 RVA: 0x0000F591 File Offset: 0x0000D791
	protected override void OnDisposed()
	{
		this.AudioControllerReset();
		this.m_ActiveAudioClip = null;
		this.m_Wally_01 = null;
		this.m_Thomas_01 = null;
		base.OnDisposed();
	}

	// Token: 0x040001F3 RID: 499
	[Header("Interactables")]
	[SerializeField]
	private AudioLog m_AudioLogWally01;

	// Token: 0x040001F4 RID: 500
	[SerializeField]
	private AudioLog m_AudioLogThomas01;

	// Token: 0x040001F5 RID: 501
	private AudioLogModalController m_AudioLogController;

	// Token: 0x040001F6 RID: 502
	private AudioClip m_ActiveAudioClip;

	// Token: 0x040001F7 RID: 503
	private AudioClip m_Wally_01;

	// Token: 0x040001F8 RID: 504
	private AudioClip m_Thomas_01;
}
