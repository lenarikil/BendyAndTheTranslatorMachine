using System;
using DG.Tweening;
using TMG.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001F5 RID: 501
public class SplashScreenController : BaseUIController
{
	// Token: 0x06001533 RID: 5427 RVA: 0x00072FC4 File Offset: 0x000711C4
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_AudioSource = base.GetComponent<AudioSource>();
		this.Logo.color = new Color(this.Logo.color.r, this.Logo.color.g, this.Logo.color.b, 0f);
		this.ShowTMGLogo();
	}

	// Token: 0x06001534 RID: 5428 RVA: 0x00073030 File Offset: 0x00071230
	private void ShowTMGLogo()
	{
		Sequence sequence = DOTween.Sequence();
		sequence.InsertCallback(1f, delegate
		{
			this.m_AudioSource.Play();
		});
		sequence.Insert(1f, this.Logo.rectTransform.DOScale(0.4f, 5f).SetEase(Ease.Linear));
		sequence.Insert(1f, this.Logo.DOFade(1f, 1f));
		sequence.Insert(4f, this.Logo.DOFade(0f, 1f));
		sequence.OnComplete(new TweenCallback(this.ShowTMGLogoOnComplete));
	}

	// Token: 0x06001535 RID: 5429 RVA: 0x000730DA File Offset: 0x000712DA
	private void ShowTMGLogoOnComplete()
	{
		this.PlayOut();
	}

	// Token: 0x06001536 RID: 5430 RVA: 0x000730E2 File Offset: 0x000712E2
	private void ShowRTLogo()
	{
		DOTween.Sequence().OnComplete(new TweenCallback(this.ShowRTLogoOnComplete));
	}

	// Token: 0x06001537 RID: 5431 RVA: 0x000730FB File Offset: 0x000712FB
	private void ShowRTLogoOnComplete()
	{
		this.ShowVSEvilLogo();
	}

	// Token: 0x06001538 RID: 5432 RVA: 0x00073103 File Offset: 0x00071303
	private void ShowVSEvilLogo()
	{
		DOTween.Sequence().OnComplete(new TweenCallback(this.ShowVSEvilLogoOnComplete));
	}

	// Token: 0x06001539 RID: 5433 RVA: 0x0007311C File Offset: 0x0007131C
	private void ShowVSEvilLogoOnComplete()
	{
		this.PlayOut();
	}

	// Token: 0x0600153A RID: 5434 RVA: 0x00073124 File Offset: 0x00071324
	protected override void OnDisposed()
	{
		this.m_AudioSource = null;
		base.OnDisposed();
	}

	// Token: 0x040013BB RID: 5051
	[SerializeField]
	private Image Logo;

	// Token: 0x040013BC RID: 5052
	private AudioSource m_AudioSource;
}
