using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

// Token: 0x020001ED RID: 493
public class ObjectivesController : AbstractGameMenuController
{
	// Token: 0x060014F1 RID: 5361 RVA: 0x00072148 File Offset: 0x00070348
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_DataVO = (ObjectiveDataVO)_data;
		this.m_Header.text = this.m_DataVO.Header;
		this.m_Objective.text = this.m_DataVO.Objective;
		this.m_Tip.text = this.m_DataVO.Tip;
		this.m_PlayoutDelay = this.m_DataVO.Delay;
		this.m_PlayInDelay = this.m_DataVO.PlayInDelay;
	}

	// Token: 0x060014F2 RID: 5362 RVA: 0x000721DB File Offset: 0x000703DB
	public override void PlayInComplete()
	{
		base.PlayInComplete();
		if (!this.m_DataVO.IsCurrentObjective)
		{
			base.Kill();
		}
	}

	// Token: 0x060014F3 RID: 5363 RVA: 0x000721F6 File Offset: 0x000703F6
	public void Hide()
	{
		this.m_PlayoutDelay = 0f;
		this.m_Visuals.DOKill(false);
		base.Kill();
	}

	// Token: 0x060014F4 RID: 5364 RVA: 0x00072216 File Offset: 0x00070416
	public override void PlayOutComplete()
	{
		base.PlayOutComplete();
	}

	// Token: 0x060014F5 RID: 5365 RVA: 0x0007221E File Offset: 0x0007041E
	protected override void OnDisposed()
	{
		this.m_DataVO = null;
		base.OnDisposed();
	}

	// Token: 0x04001386 RID: 4998
	[Header("TextMeshProUGUIs")]
	[SerializeField]
	private TextMeshProUGUI m_Header;

	// Token: 0x04001387 RID: 4999
	[SerializeField]
	private TextMeshProUGUI m_Objective;

	// Token: 0x04001388 RID: 5000
	[SerializeField]
	private TextMeshProUGUI m_Tip;

	// Token: 0x04001389 RID: 5001
	private ObjectiveDataVO m_DataVO;
}
