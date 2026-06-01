using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000066 RID: 102
public class CH2MusicController : BaseController
{
	// Token: 0x0600041B RID: 1051 RVA: 0x000194C7 File Offset: 0x000176C7
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_MusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH2/MUS_Lobby_Jazz_01");
	}

	// Token: 0x0600041C RID: 1052 RVA: 0x000194E4 File Offset: 0x000176E4
	private void Update()
	{
		if (!this.m_IsActive && this.m_MusicAudioObject == null)
		{
			return;
		}
		Transform transform = GameManager.Instance.Player.transform;
		if (transform.position.x < this.m_MusicPositionRight.position.x && transform.position.x > this.m_MusicPositionLeft.position.x)
		{
			Vector3 worldPosition = this.m_MusicAudioObject.WorldPosition;
			worldPosition.x = transform.position.x;
			this.m_MusicAudioObject.WorldPosition = worldPosition;
		}
		if (transform.position.z < this.m_MusicPositionForward.position.z && transform.position.z > this.m_MusicPositionBack.position.z)
		{
			Vector3 worldPosition2 = this.m_MusicAudioObject.WorldPosition;
			worldPosition2.z = transform.position.z;
			this.m_MusicAudioObject.WorldPosition = worldPosition2;
		}
	}

	// Token: 0x0600041D RID: 1053 RVA: 0x000195E0 File Offset: 0x000177E0
	public override void Activate()
	{
		this.m_MusicAudioObject = GameManager.Instance.AudioManager.PlayAtPosition(this.m_MusicClip, this.m_MusicPositionForward.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_MusicAudioObject.OnComplete += this.HandleMusicOnComplete;
		for (int i = 0; i < this.m_Speakers.Count; i++)
		{
			this.m_Speakers[i].DOKill(false);
			this.m_Speakers[i].DOScale(1.025f, 0.225f).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo)
				.SetDelay(2f);
		}
		this.m_IsActive = true;
	}

	// Token: 0x0600041E RID: 1054 RVA: 0x00019694 File Offset: 0x00017894
	private void HandleMusicOnComplete(object sender, EventArgs e)
	{
		this.m_MusicAudioObject.OnComplete -= this.HandleMusicOnComplete;
		this.ClearLobbyMusic();
		for (int i = 0; i < this.m_Speakers.Count; i++)
		{
			this.m_Speakers[i].DOKill(false);
			this.m_Speakers[i].localScale = Vector3.one;
		}
		base.Dispose();
	}

	// Token: 0x0600041F RID: 1055 RVA: 0x00019703 File Offset: 0x00017903
	private void ClearLobbyMusic()
	{
		if (this.m_MusicAudioObject != null)
		{
			this.m_MusicAudioObject.Clear();
			this.m_MusicAudioObject = null;
		}
	}

	// Token: 0x06000420 RID: 1056 RVA: 0x00019728 File Offset: 0x00017928
	protected override void OnDisposed()
	{
		this.ClearLobbyMusic();
		this.m_MusicAudioObject = null;
		this.m_MusicClip = null;
		for (int i = 0; i < this.m_Speakers.Count; i++)
		{
			this.m_Speakers[i].DOKill(false);
		}
		base.OnDisposed();
	}

	// Token: 0x04000385 RID: 901
	[Header("Music")]
	[SerializeField]
	private Transform m_MusicPositionLeft;

	// Token: 0x04000386 RID: 902
	[SerializeField]
	private Transform m_MusicPositionRight;

	// Token: 0x04000387 RID: 903
	[SerializeField]
	private Transform m_MusicPositionForward;

	// Token: 0x04000388 RID: 904
	[SerializeField]
	private Transform m_MusicPositionBack;

	// Token: 0x04000389 RID: 905
	[SerializeField]
	private List<Transform> m_Speakers;

	// Token: 0x0400038A RID: 906
	private AudioObject m_MusicAudioObject;

	// Token: 0x0400038B RID: 907
	private AudioClip m_MusicClip;
}
