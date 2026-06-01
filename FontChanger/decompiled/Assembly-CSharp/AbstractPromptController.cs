using System;
using DG.Tweening;
using TMG.UI;
using UnityEngine;

// Token: 0x020001EE RID: 494
public abstract class AbstractPromptController : BaseUIController
{
	// Token: 0x060014F7 RID: 5367 RVA: 0x00072238 File Offset: 0x00070438
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_Content = base.GetComponent<RectTransform>();
		this.m_VisualsOriginScale = this.m_Visuals.localScale;
		this.m_VisualsStartScale = this.m_Visuals.localScale;
		this.m_VisualsOriginPosition = this.m_Visuals.anchoredPosition;
		this.m_VisualsStartPosition = this.m_Visuals.anchoredPosition;
		if (this.m_PlayInType == AbstractPromptController.PlayInType.SCALE)
		{
			this.m_VisualsStartScale = Vector2.zero;
		}
		else if (this.m_PlayInType == AbstractPromptController.PlayInType.TOP_BOTTOM)
		{
			this.m_VisualsStartPosition = this.m_Visuals.anchoredPosition + new Vector2(0f, this.m_Content.sizeDelta.y);
		}
		else if (this.m_PlayInType == AbstractPromptController.PlayInType.BOTTOM_TOP)
		{
			this.m_VisualsStartPosition = this.m_Visuals.anchoredPosition - new Vector2(0f, this.m_Content.sizeDelta.y);
		}
		this.m_Visuals.anchoredPosition = this.m_VisualsStartPosition;
		this.m_Visuals.localScale = this.m_VisualsStartScale;
	}

	// Token: 0x060014F8 RID: 5368 RVA: 0x0007234C File Offset: 0x0007054C
	public override void PlayIn()
	{
		if (this.m_PlayInType == AbstractPromptController.PlayInType.SCALE)
		{
			this.m_Visuals.DOScale(this.m_VisualsOriginScale, 0.5f).SetEase(Ease.OutBack).OnComplete(new TweenCallback(this.PlayInComplete));
			return;
		}
		this.m_Visuals.DOAnchorPos(this.m_VisualsOriginPosition, 0.5f, false).SetEase(Ease.OutBack).OnComplete(new TweenCallback(this.PlayInComplete));
	}

	// Token: 0x060014F9 RID: 5369 RVA: 0x000723C4 File Offset: 0x000705C4
	public override void PlayOut()
	{
		if (this.m_PlayInType == AbstractPromptController.PlayInType.SCALE)
		{
			this.m_Visuals.DOScale(this.m_VisualsStartScale, 0.5f).SetEase(Ease.InBack).OnComplete(new TweenCallback(this.PlayOutComplete));
			return;
		}
		this.m_Visuals.DOAnchorPos(this.m_VisualsStartPosition, 0.5f, false).SetEase(Ease.InBack).OnComplete(new TweenCallback(this.PlayOutComplete));
	}

	// Token: 0x0400138A RID: 5002
	[Header("PlayIn Options")]
	[SerializeField]
	protected AbstractPromptController.PlayInType m_PlayInType;

	// Token: 0x0400138B RID: 5003
	[Header("Visuals")]
	[SerializeField]
	protected RectTransform m_Visuals;

	// Token: 0x0400138C RID: 5004
	protected RectTransform m_Content;

	// Token: 0x0400138D RID: 5005
	protected Vector2 m_VisualsOriginPosition;

	// Token: 0x0400138E RID: 5006
	protected Vector2 m_VisualsStartPosition;

	// Token: 0x0400138F RID: 5007
	protected Vector3 m_VisualsOriginScale;

	// Token: 0x04001390 RID: 5008
	protected Vector3 m_VisualsStartScale;

	// Token: 0x020005A4 RID: 1444
	protected enum PlayInType
	{
		// Token: 0x0400227E RID: 8830
		SCALE,
		// Token: 0x0400227F RID: 8831
		TOP_BOTTOM,
		// Token: 0x04002280 RID: 8832
		BOTTOM_TOP
	}
}
