using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000191 RID: 401
public class AudioPlayer : Interactable
{
	// Token: 0x06001158 RID: 4440 RVA: 0x00062C8C File Offset: 0x00060E8C
	public override void Init()
	{
		base.Init();
	}

	// Token: 0x06001159 RID: 4441 RVA: 0x00062C94 File Offset: 0x00060E94
	public override void OnInteract()
	{
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_AudioClip, base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		if (this.m_EnableAnimation && this.m_AudioPlayer != null)
		{
			this.m_AudioPlayer.DOScale(1.01f, 0.2f).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
			base.StartCoroutine(this.HandleAudioClipOnComplete(this.m_AudioClip.length));
		}
	}

	// Token: 0x0600115A RID: 4442 RVA: 0x00062D17 File Offset: 0x00060F17
	private IEnumerator HandleAudioClipOnComplete(float delay)
	{
		yield return new WaitForSeconds(delay);
		this.KillAudioTween();
		this.m_AudioPlayer.localScale = Vector3.one;
		yield break;
	}

	// Token: 0x0600115B RID: 4443 RVA: 0x00062D2D File Offset: 0x00060F2D
	private void KillAudioTween()
	{
		this.m_AudioPlayer.DOKill(false);
	}

	// Token: 0x0600115C RID: 4444 RVA: 0x00062D3C File Offset: 0x00060F3C
	protected override void OnDisposed()
	{
		this.KillAudioTween();
		base.OnDisposed();
	}

	// Token: 0x04001110 RID: 4368
	[Header("Audio Player Options")]
	[SerializeField]
	private Transform m_AudioPlayer;

	// Token: 0x04001111 RID: 4369
	[SerializeField]
	private AudioClip m_AudioClip;

	// Token: 0x04001112 RID: 4370
	[SerializeField]
	private bool m_EnableAnimation = true;
}
