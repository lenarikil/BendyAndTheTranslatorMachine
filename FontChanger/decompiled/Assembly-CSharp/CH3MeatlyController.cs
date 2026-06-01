using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000088 RID: 136
public class CH3MeatlyController : BaseController
{
	// Token: 0x06000619 RID: 1561 RVA: 0x000279EC File Offset: 0x00025BEC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_HenryClip09 = GameManager.Instance.GetAudioClip("Audio/DIA/CH1/Henry/DIA_CH1_HENRY_09");
		this.m_AchievementTrigger.SetActive(false);
	}

	// Token: 0x0600061A RID: 1562 RVA: 0x00027A18 File Offset: 0x00025C18
	public override void Activate()
	{
		for (int i = 0; i < this.m_FakeWalls.Count; i++)
		{
			this.m_FakeWalls[i].enabled = false;
		}
		this.m_AchievementTrigger.SetActive(true);
		this.m_AchievementTrigger.OnEnter += this.HandleMeatlyAchievementTrigger;
	}

	// Token: 0x0600061B RID: 1563 RVA: 0x00027A70 File Offset: 0x00025C70
	private void HandleMeatlyAchievementTrigger(object sender, EventArgs e)
	{
		this.m_AchievementTrigger.OnEnter -= this.HandleMeatlyAchievementTrigger;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip09, "DIACH1/DIA_CH1_HENRY_07", false)).OnComplete += delegate(object _sender, EventArgs _e)
		{
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.TEA_TIME);
		};
	}

	// Token: 0x0600061C RID: 1564 RVA: 0x00027AD3 File Offset: 0x00025CD3
	protected override void OnDisposed()
	{
		this.m_HenryClip09 = null;
		base.OnDisposed();
	}

	// Token: 0x040005A2 RID: 1442
	[SerializeField]
	private List<Collider> m_FakeWalls;

	// Token: 0x040005A3 RID: 1443
	[SerializeField]
	private EventTrigger m_AchievementTrigger;

	// Token: 0x040005A4 RID: 1444
	private AudioClip m_HenryClip09;
}
