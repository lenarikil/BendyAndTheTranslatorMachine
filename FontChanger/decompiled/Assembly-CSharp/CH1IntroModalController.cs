using System;
using DG.Tweening;
using TMG.Controls;
using TMG.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001E9 RID: 489
public class CH1IntroModalController : BaseUIController
{
	// Token: 0x060014D5 RID: 5333 RVA: 0x00071A1C File Offset: 0x0006FC1C
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_TouchArea.SetActive(false);
		this.m_Visuals.localScale = Vector3.one * 1.5f;
		this.m_ContinueLbl.alpha = 0f;
		this.m_BlackOut.color = new Color(this.m_BlackOut.color.r, this.m_BlackOut.color.g, this.m_BlackOut.color.b, 1f);
	}

	// Token: 0x060014D6 RID: 5334 RVA: 0x00071AAC File Offset: 0x0006FCAC
	public override void PlayIn()
	{
		this.m_BlackOut.DOFade(0f, 1f);
		this.m_LightFlickerImage.DOFade(0.1f, 0.1f).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);
		this.m_Visuals.DOScale(1.55f, 10f).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
		base.PlayIn();
	}

	// Token: 0x060014D7 RID: 5335 RVA: 0x00071B1B File Offset: 0x0006FD1B
	public override void PlayInComplete()
	{
		this.m_ContinueLbl.DOFade(0.7f, 0.5f).SetDelay(2f).OnComplete(delegate
		{
			this.m_TouchArea.SetActive(true);
			this.m_CanContinue = true;
			this.m_ContinueLbl.DOFade(0.5f, 0.25f).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
		});
		base.PlayInComplete();
	}

	// Token: 0x060014D8 RID: 5336 RVA: 0x00071B54 File Offset: 0x0006FD54
	private void Update()
	{
		if (base.IsDisposed || !this.m_CanContinue)
		{
			return;
		}
		if (PlayerInput.Any())
		{
			this.BeginPlayOut();
		}
	}

	// Token: 0x060014D9 RID: 5337 RVA: 0x00071B74 File Offset: 0x0006FD74
	public void BeginPlayOut()
	{
		this.m_CanContinue = false;
		this.m_TouchArea.SetActive(false);
		base.Kill();
	}

	// Token: 0x060014DA RID: 5338 RVA: 0x00071B90 File Offset: 0x0006FD90
	public override void PlayOut()
	{
		this.m_ContinueLbl.DOKill(false);
		this.m_ContinueLbl.DOFade(0f, 0.5f);
		this.m_BlackOut.DOFade(1f, 0.5f).OnComplete(new TweenCallback(this.PlayOutComplete));
	}

	// Token: 0x060014DB RID: 5339 RVA: 0x00071BE8 File Offset: 0x0006FDE8
	protected override void OnDisposed()
	{
		this.m_Visuals.DOKill(false);
		this.m_BlackOut.DOKill(false);
		this.m_LightFlickerImage.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x04001371 RID: 4977
	[Header("RectTransfrm")]
	[SerializeField]
	private RectTransform m_Visuals;

	// Token: 0x04001372 RID: 4978
	[Header("Image")]
	[SerializeField]
	private Image m_Blocker;

	// Token: 0x04001373 RID: 4979
	[SerializeField]
	private Image m_Paper;

	// Token: 0x04001374 RID: 4980
	[SerializeField]
	private Image m_LightFlickerImage;

	// Token: 0x04001375 RID: 4981
	[SerializeField]
	private Image m_BlackOut;

	// Token: 0x04001376 RID: 4982
	[Header("TextMeshPro")]
	[SerializeField]
	private TextMeshProUGUI m_Message;

	// Token: 0x04001377 RID: 4983
	[SerializeField]
	private TextMeshProUGUI m_ContinueLbl;

	// Token: 0x04001378 RID: 4984
	[Header("Touch Controls")]
	[SerializeField]
	private GameObject m_TouchArea;

	// Token: 0x04001379 RID: 4985
	private bool m_CanContinue;
}
