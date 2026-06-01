using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000C7 RID: 199
public class CH4BendyVent : TMGMonoBehaviour
{
	// Token: 0x0600097D RID: 2429 RVA: 0x0003D98C File Offset: 0x0003BB8C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_SearcherScareClip = GameManager.Instance.AssetManager.GetAsset<AudioClip>("Audio/SFX/SFX_ChapterOneBendyAppears");
		this.m_InkFlowClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Ink_Flood_AMB_01");
		this.m_InkWall.SetFloat("_Cutout", 0f);
		this.m_Bendy.SetActive(false);
		AnimationEventUtil.AddAnimationEvent(ref this.m_Animator, this.m_AnimationClip.name, "OnComplete", 400);
	}

	// Token: 0x0600097E RID: 2430 RVA: 0x0003DA10 File Offset: 0x0003BC10
	public void Activate()
	{
		GameManager.Instance.GameCamera.transform.DOShakePosition(0.7f, 0.7f, 15, 90f, false, true);
		this.m_Bendy.SetActive(true);
		GameManager.Instance.AudioManager.Play(this.m_SearcherScareClip, AudioObjectType.MUSIC, 0, false);
		GameManager.Instance.InkEffectManager.SetActive(true, false);
		GameManager.Instance.InkEffectManager.SetPosition(this.m_Bendy.transform.position);
		Sequence sequence = DOTween.Sequence();
		float num = 3f;
		sequence.Insert(0f, this.m_InkWall.DOFloat(0.6f, "_Cutout", 10f).SetEase(Ease.InOutQuad));
		sequence.Insert(0f, this.m_InkPuddle.transform.DOScale(new Vector3(10f, 10f, 1f), 10f).SetEase(Ease.InOutQuad));
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.AudioManager.Play(this.m_FingerClip, AudioObjectType.SOUND_EFFECT, 0, false);
		});
		sequence.InsertCallback(5f, delegate
		{
			GameManager.Instance.AudioManager.PlayAtPosition(this.m_InkFlowClip, this.m_Bendy.transform.position, AudioObjectType.SOUND_EFFECT, -1, false, null);
		});
	}

	// Token: 0x0600097F RID: 2431 RVA: 0x0003DB37 File Offset: 0x0003BD37
	public void OnComplete()
	{
		this.m_Bendy.SetActive(false);
		GameManager.Instance.InkEffectManager.SetActive(false, false);
	}

	// Token: 0x06000980 RID: 2432 RVA: 0x0003DB56 File Offset: 0x0003BD56
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400087D RID: 2173
	[SerializeField]
	private GameObject m_Bendy;

	// Token: 0x0400087E RID: 2174
	[SerializeField]
	private Animator m_Animator;

	// Token: 0x0400087F RID: 2175
	[SerializeField]
	private AnimationClip m_AnimationClip;

	// Token: 0x04000880 RID: 2176
	[SerializeField]
	private Transform m_InkPuddle;

	// Token: 0x04000881 RID: 2177
	[SerializeField]
	private Material m_InkWall;

	// Token: 0x04000882 RID: 2178
	[SerializeField]
	private AudioClip m_FingerClip;

	// Token: 0x04000883 RID: 2179
	private AudioClip m_SearcherScareClip;

	// Token: 0x04000884 RID: 2180
	private AudioClip m_InkFlowClip;
}
