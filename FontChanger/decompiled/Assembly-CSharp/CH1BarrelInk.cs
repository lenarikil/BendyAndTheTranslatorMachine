using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x02000058 RID: 88
public class CH1BarrelInk : TMGMonoBehaviour
{
	// Token: 0x0600036E RID: 878 RVA: 0x0001475C File Offset: 0x0001295C
	public void Activate(ImpactType impactType)
	{
		if (impactType == ImpactType.NONE)
		{
			return;
		}
		this.m_AxeDecal.SetActive(impactType == ImpactType.AXE);
		this.m_BluntDecal.SetActive(impactType == ImpactType.BLUNT);
		Sequence sequence = DOTween.Sequence();
		sequence.Insert(3.5f, this.m_AudioSource.DOFade(0f, 1f));
		sequence.InsertCallback(10f, new TweenCallback(this.Dispose));
	}

	// Token: 0x0600036F RID: 879 RVA: 0x000147C9 File Offset: 0x000129C9
	protected override void OnDisposed()
	{
		this.m_AudioSource.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x040002D4 RID: 724
	[SerializeField]
	private AudioSource m_AudioSource;

	// Token: 0x040002D5 RID: 725
	[SerializeField]
	private GameObject m_AxeDecal;

	// Token: 0x040002D6 RID: 726
	[SerializeField]
	private GameObject m_BluntDecal;
}
