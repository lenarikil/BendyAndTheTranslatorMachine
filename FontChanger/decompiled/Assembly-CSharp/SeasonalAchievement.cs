using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020001D3 RID: 467
public class SeasonalAchievement : TMGMonoBehaviour
{
	// Token: 0x06001409 RID: 5129 RVA: 0x0006D76F File Offset: 0x0006B96F
	public override void InitOnComplete()
	{
		this.m_EventTrigger.OnEnter += this.HandleEventTriggerOnEnter;
	}

	// Token: 0x0600140A RID: 5130 RVA: 0x0006D788 File Offset: 0x0006B988
	private void HandleEventTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_EventTrigger.OnEnter -= this.HandleEventTriggerOnEnter;
		GameManager.Instance.AchievementManager.SetAchievement(this.m_Achievement);
	}

	// Token: 0x0600140B RID: 5131 RVA: 0x0006D7B6 File Offset: 0x0006B9B6
	protected override void OnDisposed()
	{
		if (this.m_EventTrigger != null)
		{
			this.m_EventTrigger.OnEnter -= this.HandleEventTriggerOnEnter;
		}
		base.OnDisposed();
	}

	// Token: 0x040012CB RID: 4811
	[SerializeField]
	private AchievementName m_Achievement;

	// Token: 0x040012CC RID: 4812
	[SerializeField]
	private EventTrigger m_EventTrigger;
}
