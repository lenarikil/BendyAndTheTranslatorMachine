using System;
using DG.Tweening;
using TMG.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001DF RID: 479
public class MainCrosshairController : BaseUIController
{
	// Token: 0x06001454 RID: 5204 RVA: 0x0006E950 File Offset: 0x0006CB50
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_Crosshair.color = new Color(this.m_Crosshair.color.r, this.m_Crosshair.color.g, this.m_Crosshair.color.b, 0f);
	}

	// Token: 0x06001455 RID: 5205 RVA: 0x0006E9A9 File Offset: 0x0006CBA9
	public override void PlayIn()
	{
		this.Show();
		this.PlayInComplete();
	}

	// Token: 0x06001456 RID: 5206 RVA: 0x0006E9B7 File Offset: 0x0006CBB7
	public void Show()
	{
		this.m_Crosshair.gameObject.SetActive(true);
		this.m_Crosshair.DOKill(false);
		this.m_Crosshair.DOFade(0.25f, 0.5f);
	}

	// Token: 0x06001457 RID: 5207 RVA: 0x0006E9ED File Offset: 0x0006CBED
	public void Hide()
	{
		this.m_Crosshair.DOKill(false);
		this.m_Crosshair.DOFade(0f, 0.5f).OnComplete(delegate
		{
			this.m_Crosshair.gameObject.SetActive(false);
		});
	}

	// Token: 0x06001458 RID: 5208 RVA: 0x0006EA23 File Offset: 0x0006CC23
	protected override void OnDisposed()
	{
		this.m_Crosshair.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x040012FE RID: 4862
	[SerializeField]
	private Image m_Crosshair;
}
