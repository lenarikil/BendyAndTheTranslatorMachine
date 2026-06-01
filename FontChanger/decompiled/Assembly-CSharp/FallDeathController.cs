using System;
using TMG.Core;

// Token: 0x02000152 RID: 338
public class FallDeathController : TMGMonoBehaviour
{
	// Token: 0x06001068 RID: 4200 RVA: 0x0005DFA5 File Offset: 0x0005C1A5
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_EventTrigger = base.GetComponent<EventTrigger>();
		this.m_EventTrigger.OnEnter += this.HandleEventTriggerOnEnter;
	}

	// Token: 0x06001069 RID: 4201 RVA: 0x0005DFD0 File Offset: 0x0005C1D0
	private void HandleEventTriggerOnEnter(object sender, EventArgs e)
	{
		for (int i = 0; i < 7; i++)
		{
			GameManager.Instance.ShowHurtBorder(false);
		}
		this.m_EventTrigger.ResetTrigger();
	}

	// Token: 0x0600106A RID: 4202 RVA: 0x0005DFFF File Offset: 0x0005C1FF
	protected override void OnDisposed()
	{
		if (this.m_EventTrigger)
		{
			this.m_EventTrigger.OnEnter -= this.HandleEventTriggerOnEnter;
		}
		base.OnDisposed();
	}

	// Token: 0x04000DBB RID: 3515
	private EventTrigger m_EventTrigger;
}
