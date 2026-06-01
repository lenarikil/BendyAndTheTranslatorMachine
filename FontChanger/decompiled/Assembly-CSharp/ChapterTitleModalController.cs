using System;
using DG.Tweening;
using TMG.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001EA RID: 490
public class ChapterTitleModalController : BaseUIController
{
	// Token: 0x060014DE RID: 5342 RVA: 0x00071C58 File Offset: 0x0006FE58
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_DataVO = (ChapterTitleDataVO)_data;
		this.m_ChapterLbl.text = this.m_DataVO.Chapter;
		this.m_TitleLbl.text = this.m_DataVO.Title;
		this.m_Blocker.gameObject.SetActive(this.m_DataVO.ShowBlocker);
		this.m_TitleLbl.ForceMeshUpdate();
		float num = this.m_TitleLbl.renderedWidth / 2f;
		float num2 = this.m_QuoteStart.sizeDelta.x / 2f;
		this.m_QuoteStart.anchoredPosition = new Vector2(-num - num2, 0f);
		this.m_QuoteEnd.anchoredPosition = new Vector2(num + num2, 0f);
		this.m_CanvasGroup.alpha = 0f;
		this.m_TitleAnchor.localScale = Vector3.one * 0.8f;
	}

	// Token: 0x060014DF RID: 5343 RVA: 0x00071D50 File Offset: 0x0006FF50
	public override void PlayIn()
	{
		this.m_Sequence = DOTween.Sequence();
		this.m_Sequence.Insert(0f, this.m_CanvasGroup.DOFade(1f, 2f));
		this.m_Sequence.Insert(0f, this.m_TitleAnchor.DOScale(1f, 5f));
		if (this.m_DataVO.ShowBlocker)
		{
			this.m_Sequence.Insert(2f, this.m_Blocker.DOFade(0f, 2.5f));
		}
		this.m_Sequence.Insert(4f, this.m_CanvasGroup.DOFade(0f, 1f));
		this.m_Sequence.OnComplete(new TweenCallback(this.PlayInComplete));
	}

	// Token: 0x060014E0 RID: 5344 RVA: 0x00071E26 File Offset: 0x00070026
	public override void PlayInComplete()
	{
		base.Kill();
	}

	// Token: 0x060014E1 RID: 5345 RVA: 0x00071E2E File Offset: 0x0007002E
	public override void PlayOutComplete()
	{
		base.PlayOutComplete();
	}

	// Token: 0x060014E2 RID: 5346 RVA: 0x00071E36 File Offset: 0x00070036
	protected override void OnDisposed()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
		base.OnDisposed();
	}

	// Token: 0x0400137A RID: 4986
	[Header("RectTransforms")]
	[SerializeField]
	private RectTransform m_TitleAnchor;

	// Token: 0x0400137B RID: 4987
	[SerializeField]
	private RectTransform m_QuoteStart;

	// Token: 0x0400137C RID: 4988
	[SerializeField]
	private RectTransform m_QuoteEnd;

	// Token: 0x0400137D RID: 4989
	[Header("CanvasGroup")]
	[SerializeField]
	private CanvasGroup m_CanvasGroup;

	// Token: 0x0400137E RID: 4990
	[Header("Images")]
	[SerializeField]
	private Image m_Blocker;

	// Token: 0x0400137F RID: 4991
	[Header("TextMeshProUGUI")]
	[SerializeField]
	private TextMeshProUGUI m_ChapterLbl;

	// Token: 0x04001380 RID: 4992
	[SerializeField]
	private TextMeshProUGUI m_TitleLbl;

	// Token: 0x04001381 RID: 4993
	private ChapterTitleDataVO m_DataVO;

	// Token: 0x04001382 RID: 4994
	private Sequence m_Sequence;
}
