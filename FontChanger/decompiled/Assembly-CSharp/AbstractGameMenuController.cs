using System;
using DG.Tweening;
using TMG.UI;
using UnityEngine;

// Token: 0x020001E4 RID: 484
public abstract class AbstractGameMenuController : BaseUIController
{
	// Token: 0x0600147D RID: 5245 RVA: 0x0006F324 File Offset: 0x0006D524
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_Content = base.GetComponent<RectTransform>();
		this.m_VisualsOriginScale = this.m_Visuals.localScale;
		this.m_VisualsStartScale = this.m_Visuals.localScale;
		this.m_VisualsOriginPosition = this.m_Visuals.anchoredPosition;
		this.m_VisualsStartPosition = this.m_Visuals.anchoredPosition;
		Vector2 zero = Vector2.zero;
		if (this.m_AnchorSizeType == AbstractGameMenuController.AnchorSizeType.CONTENT)
		{
			zero = new Vector2(0f, this.m_Content.sizeDelta.y);
		}
		else if (this.m_AnchorSizeType == AbstractGameMenuController.AnchorSizeType.VISUALS)
		{
			zero = new Vector2(0f, this.m_Visuals.sizeDelta.y);
		}
		if (this.m_PlayInType == AbstractGameMenuController.PlayInType.SCALE)
		{
			this.m_VisualsStartScale = Vector2.zero;
		}
		else if (this.m_PlayInType == AbstractGameMenuController.PlayInType.TOP_BOTTOM)
		{
			this.m_VisualsStartPosition = this.m_Visuals.anchoredPosition + zero;
		}
		else if (this.m_PlayInType == AbstractGameMenuController.PlayInType.BOTTOM_TOP)
		{
			this.m_VisualsStartPosition = this.m_Visuals.anchoredPosition - zero;
		}
		this.m_Visuals.anchoredPosition = this.m_VisualsStartPosition;
		this.m_Visuals.localScale = this.m_VisualsStartScale;
	}

	// Token: 0x0600147E RID: 5246 RVA: 0x0006F458 File Offset: 0x0006D658
	public override void PlayIn()
	{
		if (this.m_PlayInType == AbstractGameMenuController.PlayInType.SCALE)
		{
			this.m_Visuals.DOScale(this.m_VisualsOriginScale, 0.5f).SetEase(Ease.OutQuad).SetDelay(this.m_PlayInDelay)
				.SetUpdate(UpdateType.Normal)
				.OnComplete(new TweenCallback(this.PlayInComplete));
			return;
		}
		this.m_Visuals.DOAnchorPos(this.m_VisualsOriginPosition, 0.5f, false).SetEase(Ease.OutQuad).SetDelay(this.m_PlayInDelay)
			.SetUpdate(UpdateType.Normal)
			.OnComplete(new TweenCallback(this.PlayInComplete));
	}

	// Token: 0x0600147F RID: 5247 RVA: 0x0006F4F0 File Offset: 0x0006D6F0
	public override void PlayOut()
	{
		if (this.m_PlayInType == AbstractGameMenuController.PlayInType.SCALE)
		{
			this.m_Visuals.DOScale(this.m_VisualsStartScale, 0.5f).SetEase(Ease.InQuad).SetDelay(this.m_PlayoutDelay)
				.SetUpdate(UpdateType.Normal)
				.OnComplete(new TweenCallback(this.PlayOutComplete));
			return;
		}
		this.m_Visuals.DOAnchorPos(this.m_VisualsStartPosition, 0.5f, false).SetEase(Ease.InQuad).SetDelay(this.m_PlayoutDelay)
			.SetUpdate(UpdateType.Normal)
			.OnComplete(new TweenCallback(this.PlayOutComplete));
	}

	// Token: 0x06001480 RID: 5248 RVA: 0x0006F587 File Offset: 0x0006D787
	protected override void OnDisposed()
	{
		this.m_Visuals.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x04001320 RID: 4896
	[Header("PlayIn Options")]
	[SerializeField]
	protected AbstractGameMenuController.PlayInType m_PlayInType;

	// Token: 0x04001321 RID: 4897
	[SerializeField]
	protected AbstractGameMenuController.AnchorSizeType m_AnchorSizeType;

	// Token: 0x04001322 RID: 4898
	[Header("Visuals")]
	[SerializeField]
	protected RectTransform m_Visuals;

	// Token: 0x04001323 RID: 4899
	protected RectTransform m_Content;

	// Token: 0x04001324 RID: 4900
	protected Vector2 m_VisualsOriginPosition;

	// Token: 0x04001325 RID: 4901
	protected Vector2 m_VisualsStartPosition;

	// Token: 0x04001326 RID: 4902
	protected Vector3 m_VisualsOriginScale;

	// Token: 0x04001327 RID: 4903
	protected Vector3 m_VisualsStartScale;

	// Token: 0x04001328 RID: 4904
	protected float m_PlayInDelay;

	// Token: 0x04001329 RID: 4905
	protected float m_PlayoutDelay;

	// Token: 0x0200059D RID: 1437
	protected enum PlayInType
	{
		// Token: 0x04002266 RID: 8806
		SCALE,
		// Token: 0x04002267 RID: 8807
		TOP_BOTTOM,
		// Token: 0x04002268 RID: 8808
		BOTTOM_TOP
	}

	// Token: 0x0200059E RID: 1438
	protected enum AnchorSizeType
	{
		// Token: 0x0400226A RID: 8810
		VISUALS,
		// Token: 0x0400226B RID: 8811
		CONTENT
	}
}
