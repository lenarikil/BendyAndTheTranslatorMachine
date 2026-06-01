using System;
using UnityEngine;

// Token: 0x020000B6 RID: 182
public class CH4AudioLogController : BaseController
{
	// Token: 0x06000887 RID: 2183 RVA: 0x00036BA8 File Offset: 0x00034DA8
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_AudioClipGrantTransform = GameManager.Instance.GetAudioClip("Audio/DIA/CH4/AudioLogs/ch4_audiolog_grant");
		this.m_AudioClipWallyTransform = GameManager.Instance.GetAudioClip("Audio/DIA/CH4/AudioLogs/ch4_audiolog_wally");
		this.m_AudioClipBertTransform = GameManager.Instance.GetAudioClip("Audio/DIA/CH4/AudioLogs/ch4_audiolog_bert");
		this.m_AudioClipLacieTransform = GameManager.Instance.GetAudioClip("Audio/DIA/CH4/AudioLogs/ch4_audiolog_lacie");
		this.m_AudioClipJoeyTransform = GameManager.Instance.GetAudioClip("Audio/DIA/CH4/AudioLogs/ch4_audiolog_joey");
		this.m_AudioClipSusieTransform = GameManager.Instance.GetAudioClip("Audio/DIA/CH4/AudioLogs/ch4_audiolog_susie");
		this.m_AudioLogGrantTransform.OnInteracted += this.HandleAudioLogGrantTransformOnInteracted;
		this.m_AudioLogWallyTransform.OnInteracted += this.HandleAudioLogWallyTransformOnInteracted;
		this.m_AudioLogBertTransform.OnInteracted += this.HandleAudioLogBertTransformOnInteracted;
		this.m_AudioLogLacieTransform.OnInteracted += this.HandleAudioLogLacieTransformOnInteracted;
		this.m_AudioLogJoeyTransform.OnInteracted += this.HandleAudioLogJoeyTransformOnInteracted;
		this.m_AudioLogSusieTransform.OnInteracted += this.HandleAudioLogSusieTransformOnInteracted;
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x00036CC4 File Offset: 0x00034EC4
	private void HandleAudioLogGrantTransformOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogGrantTransform.SetActive(false);
		this.m_AudioLogGrantTransform.OnInteracted -= this.HandleAudioLogGrantTransformOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogGrantTransform.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/UNKNOWN_NAME",
			Log = "AudioLog/UNKNOWN_INDISCERNIBLE",
			LogWorldPosition = this.m_AudioLogGrantTransform.transform.position
		}, this.m_AudioLogGrantTransform, this.m_AudioClipGrantTransform, new Action(this.HandleAudioLogGrantTransformOnComplete));
	}

	// Token: 0x06000889 RID: 2185 RVA: 0x00036D5E File Offset: 0x00034F5E
	private void HandleAudioLogGrantTransformOnComplete()
	{
		this.CheckClip(this.m_AudioClipGrantTransform);
		this.m_AudioLogGrantTransform.SetActive(true);
		this.m_AudioLogGrantTransform.OnInteracted += this.HandleAudioLogGrantTransformOnInteracted;
	}

	// Token: 0x0600088A RID: 2186 RVA: 0x00036D90 File Offset: 0x00034F90
	private void HandleAudioLogWallyTransformOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogWallyTransform.SetActive(false);
		this.m_AudioLogWallyTransform.OnInteracted -= this.HandleAudioLogWallyTransformOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogWallyTransform.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_WALLY",
			Log = "AudioLog/WALLY_WAREHOUSE_GAMES",
			LogWorldPosition = this.m_AudioLogWallyTransform.transform.position
		}, this.m_AudioLogWallyTransform, this.m_AudioClipWallyTransform, new Action(this.HandleAudioLogWallyTransformOnComplete));
	}

	// Token: 0x0600088B RID: 2187 RVA: 0x00036E2A File Offset: 0x0003502A
	private void HandleAudioLogWallyTransformOnComplete()
	{
		this.CheckClip(this.m_AudioClipWallyTransform);
		this.m_AudioLogWallyTransform.SetActive(true);
		this.m_AudioLogWallyTransform.OnInteracted += this.HandleAudioLogWallyTransformOnInteracted;
	}

	// Token: 0x0600088C RID: 2188 RVA: 0x00036E5C File Offset: 0x0003505C
	private void HandleAudioLogBertTransformOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogBertTransform.SetActive(false);
		this.m_AudioLogBertTransform.OnInteracted -= this.HandleAudioLogBertTransformOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogBertTransform.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_BERT",
			Log = "AudioLog/BERT_COLOSSAL_WONDERS",
			LogWorldPosition = this.m_AudioLogBertTransform.transform.position
		}, this.m_AudioLogBertTransform, this.m_AudioClipBertTransform, new Action(this.HandleAudioLogBertTransformOnComplete));
	}

	// Token: 0x0600088D RID: 2189 RVA: 0x00036EF6 File Offset: 0x000350F6
	private void HandleAudioLogBertTransformOnComplete()
	{
		this.CheckClip(this.m_AudioClipBertTransform);
		this.m_AudioLogBertTransform.SetActive(true);
		this.m_AudioLogBertTransform.OnInteracted += this.HandleAudioLogBertTransformOnInteracted;
	}

	// Token: 0x0600088E RID: 2190 RVA: 0x00036F28 File Offset: 0x00035128
	private void HandleAudioLogLacieTransformOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogLacieTransform.SetActive(false);
		this.m_AudioLogLacieTransform.OnInteracted -= this.HandleAudioLogLacieTransformOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogLacieTransform.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_LACIE",
			Log = "AudioLog/LACIE_SILLY_GAMES",
			LogWorldPosition = this.m_AudioLogLacieTransform.transform.position
		}, this.m_AudioLogLacieTransform, this.m_AudioClipLacieTransform, new Action(this.HandleAudioLogLacieTransformOnComplete));
	}

	// Token: 0x0600088F RID: 2191 RVA: 0x00036FC2 File Offset: 0x000351C2
	private void HandleAudioLogLacieTransformOnComplete()
	{
		this.CheckClip(this.m_AudioClipLacieTransform);
		this.m_AudioLogLacieTransform.SetActive(true);
		this.m_AudioLogLacieTransform.OnInteracted += this.HandleAudioLogLacieTransformOnInteracted;
	}

	// Token: 0x06000890 RID: 2192 RVA: 0x00036FF4 File Offset: 0x000351F4
	private void HandleAudioLogJoeyTransformOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogJoeyTransform.SetActive(false);
		this.m_AudioLogJoeyTransform.OnInteracted -= this.HandleAudioLogJoeyTransformOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogJoeyTransform.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_JOEY",
			Log = "AudioLog/JOEY_DREAMING",
			LogWorldPosition = this.m_AudioLogJoeyTransform.transform.position
		}, this.m_AudioLogJoeyTransform, this.m_AudioClipJoeyTransform, new Action(this.HandleAudioLogJoeyTransformOnComplete));
	}

	// Token: 0x06000891 RID: 2193 RVA: 0x0003708E File Offset: 0x0003528E
	private void HandleAudioLogJoeyTransformOnComplete()
	{
		this.CheckClip(this.m_AudioClipJoeyTransform);
		this.m_AudioLogJoeyTransform.SetActive(true);
		this.m_AudioLogJoeyTransform.OnInteracted += this.HandleAudioLogJoeyTransformOnInteracted;
	}

	// Token: 0x06000892 RID: 2194 RVA: 0x000370C0 File Offset: 0x000352C0
	private void HandleAudioLogSusieTransformOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogSusieTransform.SetActive(false);
		this.m_AudioLogSusieTransform.OnInteracted -= this.HandleAudioLogSusieTransformOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogSusieTransform.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_SUSIE",
			Log = "AudioLog/SUSIE_PERFECT",
			LogWorldPosition = this.m_AudioLogSusieTransform.transform.position
		}, this.m_AudioLogSusieTransform, this.m_AudioClipSusieTransform, new Action(this.HandleAudioLogSusieTransformOnComplete));
	}

	// Token: 0x06000893 RID: 2195 RVA: 0x0003715A File Offset: 0x0003535A
	private void HandleAudioLogSusieTransformOnComplete()
	{
		this.CheckClip(this.m_AudioClipSusieTransform);
		this.m_AudioLogSusieTransform.SetActive(true);
		this.m_AudioLogSusieTransform.OnInteracted += this.HandleAudioLogSusieTransformOnInteracted;
	}

	// Token: 0x06000894 RID: 2196 RVA: 0x0003718B File Offset: 0x0003538B
	private void CheckClip(AudioClip clip)
	{
		if (this.m_ActiveAudioClip == clip)
		{
			this.m_AudioLogController.PlayOut();
		}
	}

	// Token: 0x06000895 RID: 2197 RVA: 0x000371A6 File Offset: 0x000353A6
	private void PlayAudioLog(AudioLogDataVO vo, AudioLog audioLog, AudioClip audioClip, Action onComplete)
	{
		this.AudioControllerReset();
		this.m_ActiveAudioClip = audioClip;
		this.m_AudioLogController = GameManager.Instance.UIManager.Show<AudioLogModalController>("UI/Modals/AudioLogModalController", "MODAL", vo);
		audioLog.Play(this.m_ActiveAudioClip, onComplete);
	}

	// Token: 0x06000896 RID: 2198 RVA: 0x000371E3 File Offset: 0x000353E3
	private void AudioControllerReset()
	{
		if (this.m_AudioLogController != null)
		{
			this.m_AudioLogController.Dispose();
			this.m_AudioLogController = null;
		}
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x00037208 File Offset: 0x00035408
	private void TryAudioLogAchievement(int id)
	{
		if (!GameManager.Instance.GameData.CH4AchievementData.AudioLogs.Contains(id))
		{
			GameManager.Instance.GameData.CH4AchievementData.AudioLogs.Add(id);
		}
		if (GameManager.Instance.GameData.CH4AchievementData.AudioLogs.Count >= 6)
		{
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.STILL_LISTENING);
		}
		AudioLogAllAchievements.Check();
	}

	// Token: 0x06000898 RID: 2200 RVA: 0x00037280 File Offset: 0x00035480
	protected override void OnDisposed()
	{
		this.AudioControllerReset();
		this.m_ActiveAudioClip = null;
		this.m_AudioClipGrantTransform = null;
		this.m_AudioClipGrantTransform = null;
		this.m_AudioClipWallyTransform = null;
		this.m_AudioClipBertTransform = null;
		this.m_AudioClipLacieTransform = null;
		this.m_AudioClipJoeyTransform = null;
		this.m_AudioClipSusieTransform = null;
		base.OnDisposed();
	}

	// Token: 0x0400078C RID: 1932
	[Header("Interactables")]
	[SerializeField]
	private AudioLog m_AudioLogGrantTransform;

	// Token: 0x0400078D RID: 1933
	[SerializeField]
	private AudioLog m_AudioLogWallyTransform;

	// Token: 0x0400078E RID: 1934
	[SerializeField]
	private AudioLog m_AudioLogBertTransform;

	// Token: 0x0400078F RID: 1935
	[SerializeField]
	private AudioLog m_AudioLogLacieTransform;

	// Token: 0x04000790 RID: 1936
	[SerializeField]
	private AudioLog m_AudioLogJoeyTransform;

	// Token: 0x04000791 RID: 1937
	[SerializeField]
	private AudioLog m_AudioLogSusieTransform;

	// Token: 0x04000792 RID: 1938
	private AudioLogModalController m_AudioLogController;

	// Token: 0x04000793 RID: 1939
	private AudioClip m_ActiveAudioClip;

	// Token: 0x04000794 RID: 1940
	private AudioClip m_AudioClipGrantTransform;

	// Token: 0x04000795 RID: 1941
	private AudioClip m_AudioClipWallyTransform;

	// Token: 0x04000796 RID: 1942
	private AudioClip m_AudioClipBertTransform;

	// Token: 0x04000797 RID: 1943
	private AudioClip m_AudioClipLacieTransform;

	// Token: 0x04000798 RID: 1944
	private AudioClip m_AudioClipJoeyTransform;

	// Token: 0x04000799 RID: 1945
	private AudioClip m_AudioClipSusieTransform;
}
