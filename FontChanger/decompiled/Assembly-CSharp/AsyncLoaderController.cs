using System;
using DG.Tweening;
using TMG.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001E1 RID: 481
public class AsyncLoaderController : BaseUIController
{
	// Token: 0x06001463 RID: 5219 RVA: 0x0006EDAC File Offset: 0x0006CFAC
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.InternalHide();
	}

	// Token: 0x06001464 RID: 5220 RVA: 0x0006EDBC File Offset: 0x0006CFBC
	public void Show()
	{
		this.m_Loader.DOKill(false);
		this.m_Loader.color = new Color(1f, 1f, 1f, 0.2f);
		this.m_Loader.enabled = true;
		this.m_Visuals.gameObject.SetActive(true);
		this.m_Loader.DOFade(0.4f, 0.5f).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
	}

	// Token: 0x06001465 RID: 5221 RVA: 0x0006EE3A File Offset: 0x0006D03A
	public void Hide()
	{
		this.m_Loader.DOKill(false);
		this.m_Loader.DOFade(0f, 0.75f).SetEase(Ease.InOutQuad).OnComplete(new TweenCallback(this.InternalHide));
	}

	// Token: 0x06001466 RID: 5222 RVA: 0x0006EE78 File Offset: 0x0006D078
	private void InternalHide()
	{
		this.m_Loader.color = new Color(1f, 1f, 1f, 0.2f);
		this.m_Loader.enabled = false;
		this.m_Visuals.gameObject.SetActive(false);
	}

	// Token: 0x06001467 RID: 5223 RVA: 0x0006EEC6 File Offset: 0x0006D0C6
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400130B RID: 4875
	[Header("RectTransforms")]
	[SerializeField]
	private RectTransform m_Visuals;

	// Token: 0x0400130C RID: 4876
	[Header("Images")]
	[SerializeField]
	private Image m_Loader;
}
