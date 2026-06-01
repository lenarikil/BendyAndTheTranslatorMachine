using System;
using DG.Tweening;
using TMG.UI;
using UnityEngine;

// Token: 0x020001DC RID: 476
public abstract class AbstractPlayInUIController : BaseUIController
{
	// Token: 0x06001438 RID: 5176 RVA: 0x0006DF88 File Offset: 0x0006C188
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_Content = base.GetComponent<RectTransform>();
		this.m_VisualsOriginScale = this.m_Visuals.localScale;
		this.m_VisualsStartScale = this.m_Visuals.localScale;
		this.m_VisualsOriginPosition = this.m_Visuals.anchoredPosition;
		this.m_VisualsStartPosition = this.m_Visuals.anchoredPosition;
		if (this.m_PlayInType == AbstractPlayInUIController.PlayInType.NONE)
		{
			return;
		}
		Vector2 zero = Vector2.zero;
		if (this.m_AnchorSizeType == AbstractPlayInUIController.AnchorSizeType.CONTENT)
		{
			zero = new Vector2(0f, this.m_Content.sizeDelta.y);
		}
		else if (this.m_AnchorSizeType == AbstractPlayInUIController.AnchorSizeType.VISUALS)
		{
			zero = new Vector2(0f, this.m_Visuals.sizeDelta.y);
		}
		if (this.m_PlayInType == AbstractPlayInUIController.PlayInType.SCALE)
		{
			this.m_VisualsStartScale = Vector2.zero;
		}
		else if (this.m_PlayInType == AbstractPlayInUIController.PlayInType.TOP_BOTTOM)
		{
			this.m_VisualsStartPosition = this.m_Visuals.anchoredPosition + zero;
		}
		else if (this.m_PlayInType == AbstractPlayInUIController.PlayInType.BOTTOM_TOP)
		{
			this.m_VisualsStartPosition = this.m_Visuals.anchoredPosition - zero;
		}
		else if (this.m_PlayInType == AbstractPlayInUIController.PlayInType.FADE)
		{
			this.m_CanvasGroup = this.m_Visuals.GetComponent<CanvasGroup>();
			if (this.m_CanvasGroup != null)
			{
				this.m_CanvasGroup.alpha = 0f;
			}
		}
		this.m_Visuals.anchoredPosition = this.m_VisualsStartPosition;
		this.m_Visuals.localScale = this.m_VisualsStartScale;
	}

	// Token: 0x06001439 RID: 5177 RVA: 0x0006E100 File Offset: 0x0006C300
	public override void PlayIn()
	{
		if (this.m_PlayInType == AbstractPlayInUIController.PlayInType.NONE)
		{
			this.PlayInComplete();
			return;
		}
		if (this.m_PlayInType == AbstractPlayInUIController.PlayInType.SCALE)
		{
			this.m_Visuals.DOScale(this.m_VisualsOriginScale, 0.5f).SetEase(Ease.OutBack).OnComplete(new TweenCallback(this.PlayInComplete));
			return;
		}
		if (this.m_PlayInType != AbstractPlayInUIController.PlayInType.FADE)
		{
			this.m_Visuals.DOAnchorPos(this.m_VisualsOriginPosition, 0.5f, false).SetEase(Ease.OutBack).OnComplete(new TweenCallback(this.PlayInComplete));
			return;
		}
		if (this.m_CanvasGroup != null)
		{
			this.m_CanvasGroup.DOFade(1f, 0.5f).SetEase(Ease.Linear).OnComplete(new TweenCallback(this.PlayInComplete));
			return;
		}
		this.PlayInComplete();
	}

	// Token: 0x0600143A RID: 5178 RVA: 0x0006E1D4 File Offset: 0x0006C3D4
	public override void PlayOut()
	{
		if (this.m_PlayInType == AbstractPlayInUIController.PlayInType.NONE)
		{
			this.PlayInComplete();
			return;
		}
		if (this.m_PlayInType == AbstractPlayInUIController.PlayInType.SCALE)
		{
			this.m_Visuals.DOScale(this.m_VisualsStartScale, 0.5f).SetEase(Ease.InBack).OnComplete(new TweenCallback(this.PlayOutComplete));
			return;
		}
		if (this.m_PlayInType != AbstractPlayInUIController.PlayInType.FADE)
		{
			this.m_Visuals.DOAnchorPos(this.m_VisualsStartPosition, 0.5f, false).SetEase(Ease.InBack).OnComplete(new TweenCallback(this.PlayOutComplete));
			return;
		}
		if (this.m_CanvasGroup != null)
		{
			this.m_CanvasGroup.DOFade(0f, 0.5f).SetEase(Ease.Linear).OnComplete(new TweenCallback(this.PlayOutComplete));
			return;
		}
		this.PlayOutComplete();
	}

	// Token: 0x0600143B RID: 5179 RVA: 0x0006E2A8 File Offset: 0x0006C4A8
	protected override void OnDisposed()
	{
		this.m_Visuals.DOKill(false);
		this.m_Content = null;
		this.m_CanvasGroup = null;
		base.OnDisposed();
	}

	// Token: 0x040012E7 RID: 4839
	[Header("PlayIn Options")]
	[SerializeField]
	protected AbstractPlayInUIController.PlayInType m_PlayInType;

	// Token: 0x040012E8 RID: 4840
	[SerializeField]
	protected AbstractPlayInUIController.AnchorSizeType m_AnchorSizeType;

	// Token: 0x040012E9 RID: 4841
	[Header("Visuals")]
	[SerializeField]
	protected RectTransform m_Visuals;

	// Token: 0x040012EA RID: 4842
	protected RectTransform m_Content;

	// Token: 0x040012EB RID: 4843
	protected Vector2 m_VisualsOriginPosition;

	// Token: 0x040012EC RID: 4844
	protected Vector2 m_VisualsStartPosition;

	// Token: 0x040012ED RID: 4845
	protected Vector3 m_VisualsOriginScale;

	// Token: 0x040012EE RID: 4846
	protected Vector3 m_VisualsStartScale;

	// Token: 0x040012EF RID: 4847
	private CanvasGroup m_CanvasGroup;

	// Token: 0x02000595 RID: 1429
	protected enum PlayInType
	{
		// Token: 0x0400224E RID: 8782
		SCALE,
		// Token: 0x0400224F RID: 8783
		TOP_BOTTOM,
		// Token: 0x04002250 RID: 8784
		BOTTOM_TOP,
		// Token: 0x04002251 RID: 8785
		FADE,
		// Token: 0x04002252 RID: 8786
		NONE
	}

	// Token: 0x02000596 RID: 1430
	protected enum AnchorSizeType
	{
		// Token: 0x04002254 RID: 8788
		VISUALS,
		// Token: 0x04002255 RID: 8789
		CONTENT
	}
}
