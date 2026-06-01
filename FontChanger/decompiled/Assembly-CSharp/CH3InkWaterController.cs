using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000083 RID: 131
public class CH3InkWaterController : BaseController
{
	// Token: 0x060005C7 RID: 1479 RVA: 0x00025844 File Offset: 0x00023A44
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		for (int i = 0; i < this.m_InkWaters.Count; i++)
		{
			this.m_InkWaters[i].OnEnter += this.HandleWaterTriggerOnEnter;
			this.m_InkWaters[i].OnExit += this.HandleWaterTriggerOnExit;
		}
	}

	// Token: 0x060005C8 RID: 1480 RVA: 0x000258A7 File Offset: 0x00023AA7
	private void HandleWaterTriggerOnEnter(object sender, EventArgs e)
	{
		GameManager.Instance.Player.SetRun(false);
	}

	// Token: 0x060005C9 RID: 1481 RVA: 0x000258B9 File Offset: 0x00023AB9
	private void HandleWaterTriggerOnExit(object sender, EventArgs e)
	{
		GameManager.Instance.Player.SetRun(true);
	}

	// Token: 0x060005CA RID: 1482 RVA: 0x000258CB File Offset: 0x00023ACB
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000560 RID: 1376
	[SerializeField]
	private List<EventTrigger> m_InkWaters;
}
