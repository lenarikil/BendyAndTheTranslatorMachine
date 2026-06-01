using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200015D RID: 349
public class MeatlyController : BaseController
{
	// Token: 0x060010DC RID: 4316 RVA: 0x0006013C File Offset: 0x0005E33C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_HenryClip09 = GameManager.Instance.GetAudioClip("Audio/DIA/CH1/Henry/DIA_CH1_HENRY_09");
		this.m_AchievementTrigger.SetActive(false);
	}

	// Token: 0x060010DD RID: 4317 RVA: 0x00060168 File Offset: 0x0005E368
	public override void Activate()
	{
		for (int i = 0; i < this.m_FakeWalls.Count; i++)
		{
			this.m_FakeWalls[i].enabled = false;
		}
		this.m_AchievementTrigger.SetActive(true);
		this.m_AchievementTrigger.OnEnter += this.HandleMeatlyAchievementTrigger;
	}

	// Token: 0x060010DE RID: 4318 RVA: 0x000601C0 File Offset: 0x0005E3C0
	private void HandleMeatlyAchievementTrigger(object sender, EventArgs e)
	{
		this.m_AchievementTrigger.OnEnter -= this.HandleMeatlyAchievementTrigger;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip09, "DIACH1/DIA_CH1_HENRY_09", false)).OnComplete += delegate(object _sender, EventArgs _e)
		{
			switch (this.m_Chapter)
			{
			case Chapters.ONE:
				GameManager.Instance.AchievementManager.SetAchievement(AchievementName.THE_CREATOR);
				break;
			case Chapters.TWO:
				GameManager.Instance.AchievementManager.SetAchievement(AchievementName.MAN_BEHIND_THE_CURTAIN);
				break;
			case Chapters.THREE:
				GameManager.Instance.AchievementManager.SetAchievement(AchievementName.TEA_TIME);
				break;
			case Chapters.FOUR:
				GameManager.Instance.AchievementManager.SetAchievement(AchievementName.BARBECUED);
				break;
			case Chapters.FIVE:
				GameManager.Instance.AchievementManager.SetAchievement(AchievementName.A_SWEET_DISCOVERY);
				break;
			}
			this.CheckAllMeatlyAchievements();
		};
	}

	// Token: 0x060010DF RID: 4319 RVA: 0x00060210 File Offset: 0x0005E410
	private void CheckAllMeatlyAchievements()
	{
		if (GameManager.Instance.AchievementManager.GetAchievement(AchievementName.THE_CREATOR) && GameManager.Instance.AchievementManager.GetAchievement(AchievementName.MAN_BEHIND_THE_CURTAIN) && GameManager.Instance.AchievementManager.GetAchievement(AchievementName.TEA_TIME) && GameManager.Instance.AchievementManager.GetAchievement(AchievementName.BARBECUED) && GameManager.Instance.AchievementManager.GetAchievement(AchievementName.A_SWEET_DISCOVERY))
		{
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.GRAND_PUPPETEER);
		}
	}

	// Token: 0x060010E0 RID: 4320 RVA: 0x0006028C File Offset: 0x0005E48C
	protected override void OnDisposed()
	{
		this.m_HenryClip09 = null;
		base.OnDisposed();
	}

	// Token: 0x04000E0C RID: 3596
	[SerializeField]
	private Chapters m_Chapter;

	// Token: 0x04000E0D RID: 3597
	[SerializeField]
	private List<Collider> m_FakeWalls;

	// Token: 0x04000E0E RID: 3598
	[SerializeField]
	private EventTrigger m_AchievementTrigger;

	// Token: 0x04000E0F RID: 3599
	private AudioClip m_HenryClip09;
}
