using System;
using System.Collections;
using DG.Tweening;
using TMG.Controls;
using TMG.UI;
using TMPro;
using UnityEngine;

// Token: 0x020001EF RID: 495
public class AttentionPromptController : BaseUIController
{
	// Token: 0x060014FB RID: 5371 RVA: 0x00072444 File Offset: 0x00070644
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_DataVO = (AttentionDataVO)_data;
		this.m_Header.text = this.m_DataVO.Header;
		this.m_Message.text = this.m_DataVO.Message;
		this.m_CanvasGroup.alpha = 0f;
		this.m_VisualsOriginScale = this.m_Visuals.localScale;
		this.m_VisualsShrinkScale = this.m_VisualsOriginScale * 0.75f;
		this.m_Visuals.localScale = this.m_VisualsShrinkScale;
	}

	// Token: 0x060014FC RID: 5372 RVA: 0x000724D8 File Offset: 0x000706D8
	public override void PlayIn()
	{
		this.m_CanvasGroup.DOFade(1f, 0.45f).SetEase(Ease.InQuad);
		this.m_Visuals.DOScale(this.m_VisualsOriginScale, 0.5f).SetEase(Ease.InQuad).OnComplete(new TweenCallback(this.PlayInComplete));
	}

	// Token: 0x060014FD RID: 5373 RVA: 0x00072530 File Offset: 0x00070730
	public override void PlayInComplete()
	{
		base.PlayInComplete();
		base.StartCoroutine(this.DelayActivate());
	}

	// Token: 0x060014FE RID: 5374 RVA: 0x00072545 File Offset: 0x00070745
	private IEnumerator DelayActivate()
	{
		yield return new WaitForSeconds(0.5f);
		yield return new WaitForEndOfFrame();
		this.m_IsActive = true;
		yield break;
	}

	// Token: 0x060014FF RID: 5375 RVA: 0x00072554 File Offset: 0x00070754
	private void Update()
	{
		if (!this.m_IsActive)
		{
			return;
		}
		if (PlayerInput.Any())
		{
			this.m_IsActive = false;
			base.Kill();
		}
	}

	// Token: 0x06001500 RID: 5376 RVA: 0x00072574 File Offset: 0x00070774
	public override void PlayOut()
	{
		this.m_CanvasGroup.DOFade(0f, 0.45f).SetEase(Ease.InQuad);
		this.m_Visuals.DOScale(this.m_VisualsShrinkScale, 0.5f).SetEase(Ease.InQuad).OnComplete(new TweenCallback(this.PlayOutComplete));
	}

	// Token: 0x06001501 RID: 5377 RVA: 0x000725CC File Offset: 0x000707CC
	public override void PlayOutComplete()
	{
		base.PlayOutComplete();
	}

	// Token: 0x06001502 RID: 5378 RVA: 0x000725D4 File Offset: 0x000707D4
	protected override void OnDisposed()
	{
		this.m_DataVO = null;
		base.OnDisposed();
	}

	// Token: 0x04001391 RID: 5009
	[Header("Visuals")]
	[SerializeField]
	private RectTransform m_Visuals;

	// Token: 0x04001392 RID: 5010
	[SerializeField]
	private CanvasGroup m_CanvasGroup;

	// Token: 0x04001393 RID: 5011
	[Header("TextMeshPro")]
	[SerializeField]
	private TextMeshProUGUI m_Header;

	// Token: 0x04001394 RID: 5012
	[SerializeField]
	private TextMeshProUGUI m_Message;

	// Token: 0x04001395 RID: 5013
	private AttentionDataVO m_DataVO;

	// Token: 0x04001396 RID: 5014
	private Vector3 m_VisualsOriginScale;

	// Token: 0x04001397 RID: 5015
	private Vector3 m_VisualsShrinkScale;

	// Token: 0x04001398 RID: 5016
	private bool m_IsActive;
}
