using System;
using DG.Tweening;
using TMG.UI;
using TMPro;
using UnityEngine;

// Token: 0x020001E7 RID: 487
public class AudioLogModalController : BaseUIController
{
	// Token: 0x060014C7 RID: 5319 RVA: 0x000716F7 File Offset: 0x0006F8F7
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_DataVO = (AudioLogDataVO)_data;
		this.m_CanvasGroup.alpha = 0f;
		this.m_IsInRange = true;
		this.m_IsComplete = false;
		this.InitText();
	}

	// Token: 0x060014C8 RID: 5320 RVA: 0x00071730 File Offset: 0x0006F930
	private void InitText()
	{
		if (this.m_DataVO.NameString == string.Empty)
		{
			this.m_NameLbl.text = this.m_DataVO.Name;
		}
		else
		{
			this.m_NameLbl.text = this.m_DataVO.NameString;
		}
		if (this.m_DataVO.LogString == string.Empty)
		{
			this.m_LogLbl.text = this.m_DataVO.Log;
			return;
		}
		this.m_LogLbl.text = this.m_DataVO.LogString;
	}

	// Token: 0x060014C9 RID: 5321 RVA: 0x000717D0 File Offset: 0x0006F9D0
	public override void PlayIn()
	{
		this.m_CanvasGroup.DOKill(false);
		this.m_CanvasGroup.DOFade(1f, 0.5f);
	}

	// Token: 0x060014CA RID: 5322 RVA: 0x000717F8 File Offset: 0x0006F9F8
	private void Update()
	{
		if (this.m_IsComplete)
		{
			return;
		}
		if (GameManager.Instance.Player != null && Vector3.Distance(GameManager.Instance.Player.transform.position, this.m_DataVO.LogWorldPosition) > 15f)
		{
			this.Hide();
			return;
		}
		this.Show();
	}

	// Token: 0x060014CB RID: 5323 RVA: 0x00071858 File Offset: 0x0006FA58
	private void Show()
	{
		if (!this.m_IsInRange && !this.m_IsComplete)
		{
			this.m_IsInRange = true;
			this.m_CanvasGroup.DOKill(false);
			this.m_CanvasGroup.DOFade(1f, 0.5f);
		}
	}

	// Token: 0x060014CC RID: 5324 RVA: 0x00071894 File Offset: 0x0006FA94
	private void Hide()
	{
		if (this.m_IsInRange && !this.m_IsComplete)
		{
			this.m_IsInRange = false;
			this.m_CanvasGroup.DOKill(false);
			this.m_CanvasGroup.DOFade(0f, 0.5f);
		}
	}

	// Token: 0x060014CD RID: 5325 RVA: 0x000718D0 File Offset: 0x0006FAD0
	public override void PlayOut()
	{
		this.m_IsComplete = true;
		this.m_IsInRange = false;
		this.m_CanvasGroup.DOKill(false);
		this.m_CanvasGroup.DOFade(0f, 0.5f).OnComplete(new TweenCallback(this.PlayOutComplete));
	}

	// Token: 0x060014CE RID: 5326 RVA: 0x00071920 File Offset: 0x0006FB20
	public override void PlayOutComplete()
	{
		base.PlayOutComplete();
	}

	// Token: 0x060014CF RID: 5327 RVA: 0x00071928 File Offset: 0x0006FB28
	protected override void OnDisposed()
	{
		this.m_DataVO = null;
		this.m_CanvasGroup.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x04001369 RID: 4969
	private const float MAX_DISTANCE = 15f;

	// Token: 0x0400136A RID: 4970
	[Header("Canvas")]
	[SerializeField]
	private CanvasGroup m_CanvasGroup;

	// Token: 0x0400136B RID: 4971
	[Header("Text")]
	[SerializeField]
	private TextMeshProUGUI m_NameLbl;

	// Token: 0x0400136C RID: 4972
	[SerializeField]
	private TextMeshProUGUI m_LogLbl;

	// Token: 0x0400136D RID: 4973
	private AudioLogDataVO m_DataVO;

	// Token: 0x0400136E RID: 4974
	private bool m_IsInRange;

	// Token: 0x0400136F RID: 4975
	private bool m_IsComplete;
}
