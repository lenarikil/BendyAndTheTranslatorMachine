using System;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020000DA RID: 218
public class CH4ProjectionistBendyFight : TMGMonoBehaviour
{
	// Token: 0x14000037 RID: 55
	// (add) Token: 0x06000A5E RID: 2654 RVA: 0x00041888 File Offset: 0x0003FA88
	// (remove) Token: 0x06000A5F RID: 2655 RVA: 0x000418C0 File Offset: 0x0003FAC0
	public event EventHandler OnComplete;

	// Token: 0x06000A60 RID: 2656 RVA: 0x000418F8 File Offset: 0x0003FAF8
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Battle.SetActive(false);
		this.m_AudioSimple = this.m_AudioProxy.GetComponentInChildren<S13ObjectSimple>();
		AnimationEventUtil.AddAnimationEvent(ref this.m_BendyAnimator, this.m_BendyAnimationClip.name, "EventOnComplete", 986);
	}

	// Token: 0x06000A61 RID: 2657 RVA: 0x00041948 File Offset: 0x0003FB48
	private void Update()
	{
		if (this.m_IsBendyActive)
		{
			GameManager.Instance.InkEffectManager.SetPosition(this.m_BendyHand.position);
		}
	}

	// Token: 0x06000A62 RID: 2658 RVA: 0x0004196C File Offset: 0x0003FB6C
	public void Activate()
	{
		this.m_Battle.SetActive(true);
		this.m_AudioSimple.Play();
		Sequence sequence = DOTween.Sequence();
		float num = 7f;
		sequence.InsertCallback(num, delegate
		{
			this.m_IsBendyActive = true;
			GameManager.Instance.InkEffectManager.SetActive(this.m_IsBendyActive, false);
			GameManager.Instance.GameCamera.VisionEffect.BeginEffect(false);
		});
		num = 15f;
		sequence.InsertCallback(num, delegate
		{
			this.m_FaceLight.gameObject.SetActive(false);
			this.m_ProjectorAudioSource.Stop();
		});
		num = 16.3f;
		sequence.InsertCallback(num, delegate
		{
			this.m_SeveredHead.SetActive(true);
			this.m_SeveredHead.transform.SetParent(this.m_BendyHand);
			this.m_RealHead.transform.localScale = Vector3.zero;
			GameManager.Instance.GameCamera.VisionEffect.EndEffect(false);
		});
		num = 17.5f;
		sequence.InsertCallback(num, new TweenCallback(this.m_NeckExplosion.ExplodeOnly));
		num = 20f;
		sequence.InsertCallback(num, delegate
		{
			this.m_SeveredHead.transform.SetParent(base.transform);
		});
		sequence.Insert(num, this.m_SeveredHead.transform.DOMove(this.m_headThrowPosition.position, 0.4f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(num, this.m_SeveredHead.transform.DORotate(this.m_headThrowPosition.eulerAngles, 0.35f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num += 0.3f;
		sequence.Insert(num, this.m_SeveredHead.transform.DOMove(this.m_headThrowPosition2.position, 0.4f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(num, this.m_SeveredHead.transform.DORotate(this.m_headThrowPosition2.eulerAngles, 0.4f, RotateMode.Fast).SetEase(Ease.InOutQuad));
	}

	// Token: 0x06000A63 RID: 2659 RVA: 0x00041AE0 File Offset: 0x0003FCE0
	public void EventOnComplete()
	{
		this.m_IsBendyActive = false;
		this.m_Battle.SetActive(false);
		this.m_DeathInkTrail.SetActive(true);
		GameManager.Instance.InkEffectManager.SetActive(this.m_IsBendyActive, false);
		this.OnComplete.Send(this);
	}

	// Token: 0x06000A64 RID: 2660 RVA: 0x00041B30 File Offset: 0x0003FD30
	public void ForceComplete()
	{
		this.m_IsBendyActive = false;
		this.m_DeathInkTrail.SetActive(true);
		this.m_SeveredHead.transform.SetParent(base.transform);
		this.m_SeveredHead.SetActive(true);
		this.m_SeveredHead.transform.position = this.m_headThrowPosition2.position;
		this.m_SeveredHead.transform.eulerAngles = this.m_headThrowPosition2.eulerAngles;
	}

	// Token: 0x06000A65 RID: 2661 RVA: 0x00041BA8 File Offset: 0x0003FDA8
	protected override void OnDisposed()
	{
		this.m_AudioSimple = null;
		base.OnDisposed();
	}

	// Token: 0x04000927 RID: 2343
	[SerializeField]
	private GameObject m_Battle;

	// Token: 0x04000928 RID: 2344
	[SerializeField]
	private Transform m_AudioProxy;

	// Token: 0x04000929 RID: 2345
	[Header("<Projectionist head>")]
	[SerializeField]
	private GameObject m_SeveredHead;

	// Token: 0x0400092A RID: 2346
	[SerializeField]
	private GameObject m_RealHead;

	// Token: 0x0400092B RID: 2347
	[SerializeField]
	private Light m_FaceLight;

	// Token: 0x0400092C RID: 2348
	[SerializeField]
	private Transform m_BendyHand;

	// Token: 0x0400092D RID: 2349
	[SerializeField]
	private Transform m_headThrowPosition;

	// Token: 0x0400092E RID: 2350
	[SerializeField]
	private Transform m_headThrowPosition2;

	// Token: 0x0400092F RID: 2351
	[SerializeField]
	private AudioSource m_ProjectorAudioSource;

	// Token: 0x04000930 RID: 2352
	[Header("<Ink Fx>")]
	[SerializeField]
	private InkExplosionEffect m_NeckExplosion;

	// Token: 0x04000931 RID: 2353
	[SerializeField]
	private GameObject m_DeathInkTrail;

	// Token: 0x04000932 RID: 2354
	[Header("Animations")]
	[SerializeField]
	private Animator m_BendyAnimator;

	// Token: 0x04000933 RID: 2355
	[SerializeField]
	private AnimationClip m_BendyAnimationClip;

	// Token: 0x04000934 RID: 2356
	private bool m_IsBendyActive;

	// Token: 0x04000935 RID: 2357
	private S13ObjectSimple m_AudioSimple;
}
