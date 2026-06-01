using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x02000157 RID: 343
public class InkWaterController : TMGMonoBehaviour
{
	// Token: 0x0600109F RID: 4255 RVA: 0x0005EF9C File Offset: 0x0005D19C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		for (int i = 0; i < this.m_EventTriggers.Count; i++)
		{
			this.m_EventTriggers[i].OnEnter += this.HandleEventTriggerOnEnter;
			this.m_EventTriggers[i].OnExit += this.HandleEventTriggerOnExit;
		}
	}

	// Token: 0x060010A0 RID: 4256 RVA: 0x0005EFFF File Offset: 0x0005D1FF
	private void HandleEventTriggerOnEnter(object sender, EventArgs e)
	{
		this.Enter((EventTrigger)sender);
	}

	// Token: 0x060010A1 RID: 4257 RVA: 0x0005F00D File Offset: 0x0005D20D
	private void HandleEventTriggerOnExit(object sender, EventArgs e)
	{
		this.Exit((EventTrigger)sender);
	}

	// Token: 0x060010A2 RID: 4258 RVA: 0x0005F01B File Offset: 0x0005D21B
	private void Enter(EventTrigger trigger)
	{
		GameManager.Instance.Player.SetSlowed(true);
		GameManager.Instance.Player.SetJump(false);
	}

	// Token: 0x060010A3 RID: 4259 RVA: 0x0005F03D File Offset: 0x0005D23D
	private void Exit(EventTrigger trigger)
	{
		GameManager.Instance.Player.SetSlowed(false);
		GameManager.Instance.Player.SetJump(true);
	}

	// Token: 0x060010A4 RID: 4260 RVA: 0x0005F060 File Offset: 0x0005D260
	private void RemoveListeners()
	{
		for (int i = 0; i < this.m_EventTriggers.Count; i++)
		{
			this.m_EventTriggers[i].OnEnter -= this.HandleEventTriggerOnEnter;
			this.m_EventTriggers[i].OnExit -= this.HandleEventTriggerOnExit;
		}
	}

	// Token: 0x060010A5 RID: 4261 RVA: 0x0005F0BD File Offset: 0x0005D2BD
	protected override void OnDisposed()
	{
		this.RemoveListeners();
		base.OnDisposed();
	}

	// Token: 0x04000DE9 RID: 3561
	[Header("Event Triggers")]
	[SerializeField]
	private List<EventTrigger> m_EventTriggers;
}
