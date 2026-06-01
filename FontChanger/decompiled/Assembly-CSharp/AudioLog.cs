using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000121 RID: 289
public class AudioLog : Interactable
{
	// Token: 0x06000DB0 RID: 3504 RVA: 0x000524FC File Offset: 0x000506FC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_OnClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Cassette_Player_Turn_On_01");
		this.m_OffClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Cassette_Player_Turn_Off_01");
		this.m_RunningClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Cassette_Player_Run_01");
	}

	// Token: 0x06000DB1 RID: 3505 RVA: 0x00052550 File Offset: 0x00050750
	public void Play(string audioKey, Action onComplete = null)
	{
		this.m_OnComplete = onComplete;
		this.m_CassettePlayer.localScale = Vector3.one;
		this.m_CassettePlayer.DOKill(false);
		this.m_CassettePlayer.DOScale(1.01f, 0.25f).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_OnClip, this.m_CassettePlayer.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_RunningAudioObject = GameManager.Instance.AudioManager.PlayAtPosition(this.m_RunningClip, this.m_CassettePlayer.position, AudioObjectType.SOUND_EFFECT, -1, false, null);
		this.m_AudioObject = GameManager.Instance.AudioManager.PlayAtPosition(audioKey, this.m_CassettePlayer.position, AudioObjectType.DIALOGUE, 0, false, null);
		this.m_AudioObject.OnComplete += this.HandleAudioObjectOnComplete;
	}

	// Token: 0x06000DB2 RID: 3506 RVA: 0x00052630 File Offset: 0x00050830
	public void Play(AudioClip audioClip, Action onComplete = null)
	{
		this.m_OnComplete = onComplete;
		base.SetActive(false);
		this.m_CassettePlayer.localScale = Vector3.one;
		this.m_CassettePlayer.DOKill(false);
		this.m_CassettePlayer.DOScale(1.01f, 0.25f).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_OnClip, this.m_CassettePlayer.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_RunningAudioObject = GameManager.Instance.AudioManager.PlayAtPosition(this.m_RunningClip, this.m_CassettePlayer.position, AudioObjectType.SOUND_EFFECT, -1, false, null);
		this.m_AudioObject = GameManager.Instance.AudioManager.PlayAtPosition(audioClip, this.m_CassettePlayer.position, AudioObjectType.DIALOGUE, 0, false, null);
		this.m_AudioObject.OnComplete += this.HandleAudioObjectOnComplete;
	}

	// Token: 0x06000DB3 RID: 3507 RVA: 0x00052718 File Offset: 0x00050918
	private void HandleAudioObjectOnComplete(object sender, EventArgs e)
	{
		this.m_AudioObject.OnComplete -= this.HandleAudioObjectOnComplete;
		this.m_AudioObject = null;
		this.m_RunningAudioObject.Clear();
		this.m_RunningAudioObject = null;
		this.m_CassettePlayer.DOKill(false);
		this.m_CassettePlayer.DOScale(1f, 0.25f).SetEase(Ease.InOutQuad);
		if (!base.isSingleInteraction)
		{
			base.SetActive(true);
		}
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_OffClip, this.m_CassettePlayer.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		base.StartCoroutine(this.DelayOnComplete());
	}

	// Token: 0x06000DB4 RID: 3508 RVA: 0x000527BF File Offset: 0x000509BF
	private IEnumerator DelayOnComplete()
	{
		yield return new WaitForSeconds(0.5f);
		if (this.m_OnComplete != null)
		{
			this.m_OnComplete();
		}
		yield break;
	}

	// Token: 0x06000DB5 RID: 3509 RVA: 0x000527D0 File Offset: 0x000509D0
	public int SetID(int CurrentIDCount)
	{
		if (this.ID != -1)
		{
			return this.ID;
		}
		return this.ID = ++CurrentIDCount;
	}

	// Token: 0x06000DB6 RID: 3510 RVA: 0x000527FC File Offset: 0x000509FC
	public int GetID()
	{
		if (this.ID != -1)
		{
			return this.ID;
		}
		return -1;
	}

	// Token: 0x06000DB7 RID: 3511 RVA: 0x0005280F File Offset: 0x00050A0F
	public void ResetID()
	{
		this.ID = -1;
	}

	// Token: 0x06000DB8 RID: 3512 RVA: 0x00052818 File Offset: 0x00050A18
	protected override void OnDisposed()
	{
		this.m_CassettePlayer.DOKill(false);
		if (this.m_AudioObject != null)
		{
			this.m_AudioObject.OnComplete -= this.HandleAudioObjectOnComplete;
			this.m_AudioObject.Clear();
			this.m_AudioObject = null;
		}
		if (this.m_RunningAudioObject != null)
		{
			this.m_RunningAudioObject.Clear();
			this.m_RunningAudioObject = null;
		}
		this.m_OnComplete = null;
		this.m_OnClip = null;
		this.m_OffClip = null;
		this.m_RunningClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000BD6 RID: 3030
	[Header("ID")]
	[SerializeField]
	private int ID = -1;

	// Token: 0x04000BD7 RID: 3031
	[Header("Transforms")]
	[SerializeField]
	private Transform m_CassettePlayer;

	// Token: 0x04000BD8 RID: 3032
	private AudioObject m_RunningAudioObject;

	// Token: 0x04000BD9 RID: 3033
	private AudioObject m_AudioObject;

	// Token: 0x04000BDA RID: 3034
	private Action m_OnComplete;

	// Token: 0x04000BDB RID: 3035
	private AudioClip m_OnClip;

	// Token: 0x04000BDC RID: 3036
	private AudioClip m_OffClip;

	// Token: 0x04000BDD RID: 3037
	private AudioClip m_RunningClip;
}
