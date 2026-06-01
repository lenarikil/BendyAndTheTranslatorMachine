using System;
using DG.Tweening;
using TMG.UI;
using UnityEngine;

// Token: 0x020001DD RID: 477
public class ScreenBlockerController : BaseUIController
{
	// Token: 0x140000A3 RID: 163
	// (add) Token: 0x0600143D RID: 5181 RVA: 0x0006E2D4 File Offset: 0x0006C4D4
	// (remove) Token: 0x0600143E RID: 5182 RVA: 0x0006E30C File Offset: 0x0006C50C
	public event EventHandler OnShow;

	// Token: 0x140000A4 RID: 164
	// (add) Token: 0x0600143F RID: 5183 RVA: 0x0006E344 File Offset: 0x0006C544
	// (remove) Token: 0x06001440 RID: 5184 RVA: 0x0006E37C File Offset: 0x0006C57C
	public event EventHandler OnHide;

	// Token: 0x06001441 RID: 5185 RVA: 0x0006E3B1 File Offset: 0x0006C5B1
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_Blocker.alpha = 0f;
		this.m_Blocker.gameObject.SetActive(false);
	}

	// Token: 0x06001442 RID: 5186 RVA: 0x0006E3DB File Offset: 0x0006C5DB
	public void Show(float duration = 0.5f, float delay = 0f)
	{
		this.DOFade(1f, duration, delay).OnComplete(delegate
		{
			this.OnShow.Send(this);
		});
	}

	// Token: 0x06001443 RID: 5187 RVA: 0x0006E3FC File Offset: 0x0006C5FC
	public void Hide(float duration = 0.5f, float delay = 0f)
	{
		this.DOFade(0f, duration, delay).OnComplete(new TweenCallback(this.DisableBlocker));
	}

	// Token: 0x06001444 RID: 5188 RVA: 0x0006E41D File Offset: 0x0006C61D
	public void KillFadeTween()
	{
		this.m_Blocker.DOKill(false);
		this.OnShow = null;
		this.OnHide = null;
	}

	// Token: 0x06001445 RID: 5189 RVA: 0x0006E43A File Offset: 0x0006C63A
	private Tweener DOFade(float alpha, float duration, float delay)
	{
		this.m_Blocker.DOKill(false);
		this.m_Blocker.gameObject.SetActive(true);
		return this.m_Blocker.DOFade(alpha, duration).SetDelay(delay).SetEase(Ease.Linear);
	}

	// Token: 0x06001446 RID: 5190 RVA: 0x0006E473 File Offset: 0x0006C673
	private void DisableBlocker()
	{
		this.m_Blocker.gameObject.SetActive(false);
		this.OnHide.Send(this);
		base.Kill();
	}

	// Token: 0x06001447 RID: 5191 RVA: 0x0006E498 File Offset: 0x0006C698
	protected override void OnDisposed()
	{
		this.m_Blocker.DOKill(false);
		this.OnShow = null;
		this.OnHide = null;
		base.OnDisposed();
	}

	// Token: 0x040012F2 RID: 4850
	[Header("Canvas Groups")]
	[SerializeField]
	private CanvasGroup m_Blocker;
}
