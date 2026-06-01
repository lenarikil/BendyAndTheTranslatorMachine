using System;
using UnityEngine;

// Token: 0x020000E0 RID: 224
public class CH5AudioLogController : BaseController
{
	// Token: 0x06000AA8 RID: 2728 RVA: 0x000431F4 File Offset: 0x000413F4
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_AudioClipThomasTransform = GameManager.Instance.GetAudioClip("Audio/DIA/CH5/AudioLogs/ch5_audiolog_thomasconnor");
		this.m_AudioClipWallyTransform = GameManager.Instance.GetAudioClip("Audio/DIA/CH5/AudioLogs/ch5_audiolog_wallyfranks");
		this.m_AudioClipJoeyMemoTransform = GameManager.Instance.GetAudioClip("Audio/DIA/CH5/AudioLogs/ch5_audiolog_joeydrew01");
		this.m_AudioClipJoeyTommyTransform = GameManager.Instance.GetAudioClip("Audio/DIA/CH5/AudioLogs/ch5_audiolog_joeydrew02");
		this.m_AudioClipJoeySusieTransform = GameManager.Instance.GetAudioClip("Audio/DIA/CH5/AudioLogs/ch5_audiolog_joeydrew03");
		this.m_AudioLogThomasTransform.OnInteracted += this.HandleAudioLogThomasTransformOnInteracted;
		this.m_AudioLogWallyTransform.OnInteracted += this.HandleAudioLogWallyTransformOnInteracted;
		this.m_AudioLogJoeyMemoTransform.OnInteracted += this.HandleAudioLogJoeyMemoTransformOnInteracted;
		this.m_AudioLogJoeyTommyTransform.OnInteracted += this.HandleAudioLogJoeyTommyTransformOnInteracted;
		this.m_AudioLogJoeySusieTransform.OnInteracted += this.HandleAudioLogJoeySusieTransformOnInteracted;
	}

	// Token: 0x06000AA9 RID: 2729 RVA: 0x000432E4 File Offset: 0x000414E4
	private void HandleAudioLogThomasTransformOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogThomasTransform.SetActive(false);
		this.m_AudioLogThomasTransform.OnInteracted -= this.HandleAudioLogThomasTransformOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogThomasTransform.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_THOMAS",
			Log = "AudioLog/THOMAS_PROGRESS_REPORT",
			LogWorldPosition = this.m_AudioLogThomasTransform.transform.position
		}, this.m_AudioLogThomasTransform, this.m_AudioClipThomasTransform, new Action(this.HandleAudioLogThomasTransformOnComplete));
	}

	// Token: 0x06000AAA RID: 2730 RVA: 0x0004337E File Offset: 0x0004157E
	private void HandleAudioLogThomasTransformOnComplete()
	{
		this.CheckClip(this.m_AudioClipThomasTransform);
		this.m_AudioLogThomasTransform.SetActive(true);
		this.m_AudioLogThomasTransform.OnInteracted += this.HandleAudioLogThomasTransformOnInteracted;
	}

	// Token: 0x06000AAB RID: 2731 RVA: 0x000433B0 File Offset: 0x000415B0
	private void HandleAudioLogWallyTransformOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogWallyTransform.SetActive(false);
		this.m_AudioLogWallyTransform.OnInteracted -= this.HandleAudioLogWallyTransformOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogWallyTransform.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_WALLY",
			Log = "AudioLog/WALLY_CAKE",
			LogWorldPosition = this.m_AudioLogWallyTransform.transform.position
		}, this.m_AudioLogWallyTransform, this.m_AudioClipWallyTransform, new Action(this.HandleAudioLogWallyTransformOnComplete));
	}

	// Token: 0x06000AAC RID: 2732 RVA: 0x0004344A File Offset: 0x0004164A
	private void HandleAudioLogWallyTransformOnComplete()
	{
		this.CheckClip(this.m_AudioClipWallyTransform);
		this.m_AudioLogWallyTransform.SetActive(true);
		this.m_AudioLogWallyTransform.OnInteracted += this.HandleAudioLogWallyTransformOnInteracted;
	}

	// Token: 0x06000AAD RID: 2733 RVA: 0x0004347C File Offset: 0x0004167C
	private void HandleAudioLogJoeyMemoTransformOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogJoeyMemoTransform.SetActive(false);
		this.m_AudioLogJoeyMemoTransform.OnInteracted -= this.HandleAudioLogJoeyMemoTransformOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogJoeyMemoTransform.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_JOEY",
			Log = "AudioLog/JOEY_MEMO",
			LogWorldPosition = this.m_AudioLogJoeyMemoTransform.transform.position
		}, this.m_AudioLogJoeyMemoTransform, this.m_AudioClipJoeyMemoTransform, new Action(this.HandleAudioLogJoeyMemoTransformOnComplete));
	}

	// Token: 0x06000AAE RID: 2734 RVA: 0x00043516 File Offset: 0x00041716
	private void HandleAudioLogJoeyMemoTransformOnComplete()
	{
		this.CheckClip(this.m_AudioClipJoeyMemoTransform);
		this.m_AudioLogJoeyMemoTransform.SetActive(true);
		this.m_AudioLogJoeyMemoTransform.OnInteracted += this.HandleAudioLogJoeyMemoTransformOnInteracted;
	}

	// Token: 0x06000AAF RID: 2735 RVA: 0x00043548 File Offset: 0x00041748
	private void HandleAudioLogJoeyTommyTransformOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogJoeyTommyTransform.SetActive(false);
		this.m_AudioLogJoeyTommyTransform.OnInteracted -= this.HandleAudioLogJoeyTommyTransformOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogJoeyTommyTransform.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_JOEY",
			Log = "AudioLog/JOEY_LISTENTOMMY",
			LogWorldPosition = this.m_AudioLogJoeyTommyTransform.transform.position
		}, this.m_AudioLogJoeyTommyTransform, this.m_AudioClipJoeyTommyTransform, new Action(this.HandleAudioLogJoeyTommyTransformOnComplete));
	}

	// Token: 0x06000AB0 RID: 2736 RVA: 0x000435E2 File Offset: 0x000417E2
	private void HandleAudioLogJoeyTommyTransformOnComplete()
	{
		this.CheckClip(this.m_AudioClipJoeyTommyTransform);
		this.m_AudioLogJoeyTommyTransform.SetActive(true);
		this.m_AudioLogJoeyTommyTransform.OnInteracted += this.HandleAudioLogJoeyTommyTransformOnInteracted;
	}

	// Token: 0x06000AB1 RID: 2737 RVA: 0x00043614 File Offset: 0x00041814
	private void HandleAudioLogJoeySusieTransformOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogJoeySusieTransform.SetActive(false);
		this.m_AudioLogJoeySusieTransform.OnInteracted -= this.HandleAudioLogJoeySusieTransformOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogJoeySusieTransform.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_JOEY",
			Log = "AudioLog/JOEY_SUSIEMEETING",
			LogWorldPosition = this.m_AudioLogJoeySusieTransform.transform.position
		}, this.m_AudioLogJoeySusieTransform, this.m_AudioClipJoeySusieTransform, new Action(this.HandleAudioLogJoeySusieTransformOnComplete));
	}

	// Token: 0x06000AB2 RID: 2738 RVA: 0x000436AE File Offset: 0x000418AE
	private void HandleAudioLogJoeySusieTransformOnComplete()
	{
		this.CheckClip(this.m_AudioClipJoeySusieTransform);
		this.m_AudioLogJoeySusieTransform.SetActive(true);
		this.m_AudioLogJoeySusieTransform.OnInteracted += this.HandleAudioLogJoeySusieTransformOnInteracted;
	}

	// Token: 0x06000AB3 RID: 2739 RVA: 0x000436DF File Offset: 0x000418DF
	private void CheckClip(AudioClip clip)
	{
		if (this.m_ActiveAudioClip == clip)
		{
			this.m_AudioLogController.PlayOut();
		}
	}

	// Token: 0x06000AB4 RID: 2740 RVA: 0x000436FA File Offset: 0x000418FA
	private void PlayAudioLog(AudioLogDataVO vo, AudioLog audioLog, AudioClip audioClip, Action onComplete)
	{
		this.AudioControllerReset();
		this.m_ActiveAudioClip = audioClip;
		this.m_AudioLogController = GameManager.Instance.UIManager.Show<AudioLogModalController>("UI/Modals/AudioLogModalController", "MODAL", vo);
		audioLog.Play(this.m_ActiveAudioClip, onComplete);
	}

	// Token: 0x06000AB5 RID: 2741 RVA: 0x00043737 File Offset: 0x00041937
	private void AudioControllerReset()
	{
		if (this.m_AudioLogController != null)
		{
			this.m_AudioLogController.Dispose();
			this.m_AudioLogController = null;
		}
	}

	// Token: 0x06000AB6 RID: 2742 RVA: 0x0004375C File Offset: 0x0004195C
	private void TryAudioLogAchievement(int id)
	{
		if (!GameManager.Instance.GameData.CH5AchievementData.AudioLogs.Contains(id))
		{
			GameManager.Instance.GameData.CH5AchievementData.AudioLogs.Add(id);
		}
		if (GameManager.Instance.GameData.CH5AchievementData.AudioLogs.Count >= 5)
		{
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.NOW_HEAR_THIS);
		}
		AudioLogAllAchievements.Check();
	}

	// Token: 0x06000AB7 RID: 2743 RVA: 0x000437D1 File Offset: 0x000419D1
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400096D RID: 2413
	[Header("Interactables")]
	[SerializeField]
	private AudioLog m_AudioLogThomasTransform;

	// Token: 0x0400096E RID: 2414
	[SerializeField]
	private AudioLog m_AudioLogJoeyMemoTransform;

	// Token: 0x0400096F RID: 2415
	[SerializeField]
	private AudioLog m_AudioLogJoeyTommyTransform;

	// Token: 0x04000970 RID: 2416
	[SerializeField]
	private AudioLog m_AudioLogWallyTransform;

	// Token: 0x04000971 RID: 2417
	[SerializeField]
	private AudioLog m_AudioLogJoeySusieTransform;

	// Token: 0x04000972 RID: 2418
	private AudioLogModalController m_AudioLogController;

	// Token: 0x04000973 RID: 2419
	private AudioClip m_ActiveAudioClip;

	// Token: 0x04000974 RID: 2420
	private AudioClip m_AudioClipThomasTransform;

	// Token: 0x04000975 RID: 2421
	private AudioClip m_AudioClipWallyTransform;

	// Token: 0x04000976 RID: 2422
	private AudioClip m_AudioClipJoeyMemoTransform;

	// Token: 0x04000977 RID: 2423
	private AudioClip m_AudioClipJoeyTommyTransform;

	// Token: 0x04000978 RID: 2424
	private AudioClip m_AudioClipJoeySusieTransform;
}
