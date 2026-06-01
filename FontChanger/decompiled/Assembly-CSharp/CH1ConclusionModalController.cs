using System;
using System.Collections.Generic;
using DG.Tweening;
using TMG.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001E8 RID: 488
public class CH1ConclusionModalController : BaseUIController
{
	// Token: 0x060014D1 RID: 5329 RVA: 0x0007194C File Offset: 0x0006FB4C
	public override void InitController(object _data)
	{
		base.InitController(_data);
		for (int i = 0; i < this.m_Images.Count; i++)
		{
			this.m_Images[i].enabled = false;
		}
	}

	// Token: 0x060014D2 RID: 5330 RVA: 0x00071988 File Offset: 0x0006FB88
	public void ShowImage(int index)
	{
		Image image = this.m_Images[index];
		image.enabled = true;
		image.transform.DOScale(1.05f, 0.25f).SetEase(Ease.Linear);
		image.DOFade(0f, 0.125f).SetDelay(0.15f).OnComplete(delegate
		{
			image.enabled = false;
		});
	}

	// Token: 0x060014D3 RID: 5331 RVA: 0x00071A0B File Offset: 0x0006FC0B
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04001370 RID: 4976
	[Header("RectTransforms")]
	[SerializeField]
	private List<Image> m_Images;
}
