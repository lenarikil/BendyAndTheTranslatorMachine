using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200004A RID: 74
public class CH1CollectableController : BaseController
{
	// Token: 0x060002E8 RID: 744 RVA: 0x00011244 File Offset: 0x0000F444
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_HenryClip04 = GameManager.Instance.GetAudioClip("Audio/DIA/CH1/Henry/DIA_CH1_HENRY_04");
		this.m_HenryClip05 = GameManager.Instance.GetAudioClip("Audio/DIA/CH1/Henry/DIA_CH1_HENRY_05");
		this.m_MainPowerTrigger.SetActive(false);
		for (int i = 0; i < this.m_Pedestals.Count; i++)
		{
			this.m_Pedestals[i].Initialize(this.m_Locations[i]);
		}
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH1Data.CollectablesObjective.IsComplete)
		{
			for (int j = 0; j < this.m_Pedestals.Count; j++)
			{
				if (!this.m_Pedestals[j].isComplete)
				{
					return;
				}
			}
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data.CollectablesObjective.IsComplete = true;
			GameManager.Instance.GameDataManager.Save(true, true);
		}
	}

	// Token: 0x060002E9 RID: 745 RVA: 0x0001133C File Offset: 0x0000F53C
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Record.IsStarted)
		{
			this.m_SammysRoomController.ForceOpen();
		}
		else
		{
			this.m_SammysRoomController.Activate();
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.CollectablesObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.CollectablesObjective.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x060002EA RID: 746 RVA: 0x000113D5 File Offset: 0x0000F5D5
	private void InternalActivate()
	{
		this.m_JumpscareController.Activate();
		this.m_MainPowerTrigger.OnEnter += this.HandleMainPowerTriggerOnEnter;
		this.m_MainPowerTrigger.SetActive(true);
	}

	// Token: 0x060002EB RID: 747 RVA: 0x00011408 File Offset: 0x0000F608
	private void ForceStart()
	{
		this.UpdateObjective(false);
		for (int i = 0; i < this.m_Pedestals.Count; i++)
		{
			CH1Pedestal ch1Pedestal = this.m_Pedestals[i];
			if (!ch1Pedestal.isCollected && !ch1Pedestal.isComplete)
			{
				ch1Pedestal.OnCollect += this.HandleCollectableOnCollect;
				ch1Pedestal.OnComplete += this.HandlePedestalOnComplete;
				ch1Pedestal.Activate();
			}
			else if (ch1Pedestal.isCollected && !ch1Pedestal.isComplete)
			{
				ch1Pedestal.OnComplete += this.HandlePedestalOnComplete;
				ch1Pedestal.Activate();
			}
		}
	}

	// Token: 0x060002EC RID: 748 RVA: 0x000114A6 File Offset: 0x0000F6A6
	private void ForceComplete()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH1_OBJ_04", "OBJECTIVES/CH1_OBJ_04_TIP", 4f, false, 0f));
		base.SendOnComplete();
	}

	// Token: 0x060002ED RID: 749 RVA: 0x000114D8 File Offset: 0x0000F6D8
	private void HandleMainPowerTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_MainPowerTrigger.OnEnter -= this.HandleMainPowerTriggerOnEnter;
		this.m_MainPowerTrigger.Dispose();
		GameManager.Instance.GameData.CurrentSaveFile.CH1Data.CollectablesObjective.IsStarted = true;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip04, "DIACH1/DIA_CH1_HENRY_04", false)).OnComplete += delegate(object _sender, EventArgs _e)
		{
			this.UpdateObjective(true);
		};
		for (int i = 0; i < this.m_Pedestals.Count; i++)
		{
			CH1Pedestal ch1Pedestal = this.m_Pedestals[i];
			ch1Pedestal.Activate();
			ch1Pedestal.OnCollect += this.HandleCollectableOnCollect;
			ch1Pedestal.OnComplete += this.HandlePedestalOnComplete;
		}
	}

	// Token: 0x060002EE RID: 750 RVA: 0x000115A0 File Offset: 0x0000F7A0
	private void UpdateObjective(bool isShow = false)
	{
		ObjectiveDataVO objectiveDataVO = ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH1_OBJ_03", "OBJECTIVES/CH1_OBJ_03_TIP", 4f, false, 0f);
		List<Sprite> list = new List<Sprite>();
		for (int i = 0; i < this.m_Pedestals.Count; i++)
		{
			list.Add(this.m_Pedestals[i].MenuSprite);
		}
		objectiveDataVO.AddItems(list);
		if (isShow)
		{
			GameManager.Instance.ShowObjective(objectiveDataVO);
			return;
		}
		GameManager.Instance.UpdateObjective(objectiveDataVO);
		for (int j = 0; j < this.m_Pedestals.Count; j++)
		{
			this.m_Pedestals[j].UpdateObjective();
		}
	}

	// Token: 0x060002EF RID: 751 RVA: 0x00011648 File Offset: 0x0000F848
	private void HandleCollectableOnCollect(object sender, EventArgs e)
	{
		((CH1Pedestal)sender).OnCollect -= this.HandleCollectableOnCollect;
		for (int i = 0; i < this.m_Pedestals.Count; i++)
		{
			if (!this.m_Pedestals[i].isCollected)
			{
				return;
			}
		}
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip05, "DIACH1/DIA_CH1_HENRY_05", false));
	}

	// Token: 0x060002F0 RID: 752 RVA: 0x000116B4 File Offset: 0x0000F8B4
	private void HandlePedestalOnComplete(object sender, EventArgs e)
	{
		CH1Pedestal ch1Pedestal = sender as CH1Pedestal;
		if (ch1Pedestal == null)
		{
			return;
		}
		ch1Pedestal.OnComplete -= this.HandlePedestalOnComplete;
		for (int i = 0; i < this.m_Pedestals.Count; i++)
		{
			if (!this.m_Pedestals[i].isComplete)
			{
				return;
			}
		}
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.PICKING_UP_THE_PIECES);
		base.SendOnComplete();
	}

	// Token: 0x060002F1 RID: 753 RVA: 0x00011724 File Offset: 0x0000F924
	public void TurnOffLights()
	{
		for (int i = 0; i < this.m_Pedestals.Count; i++)
		{
			this.m_Pedestals[i].TurnLightOff();
		}
	}

	// Token: 0x060002F2 RID: 754 RVA: 0x00011758 File Offset: 0x0000F958
	protected override void OnDisposed()
	{
		if (this.m_MainPowerTrigger)
		{
			this.m_MainPowerTrigger.OnEnter -= this.HandleMainPowerTriggerOnEnter;
		}
		if (this.m_Pedestals != null)
		{
			this.m_Pedestals.Clear();
			this.m_Pedestals = null;
		}
		this.m_HenryClip04 = null;
		this.m_HenryClip05 = null;
		base.OnDisposed();
	}

	// Token: 0x0400024D RID: 589
	[Header("<Controllers>")]
	[SerializeField]
	private CH1JumpScareController m_JumpscareController;

	// Token: 0x0400024E RID: 590
	[SerializeField]
	private CH1SammysRoomController m_SammysRoomController;

	// Token: 0x0400024F RID: 591
	[Header("Objectives")]
	[SerializeField]
	private EventTrigger m_MainPowerTrigger;

	// Token: 0x04000250 RID: 592
	[Header("Collectables")]
	[SerializeField]
	private List<CH1Pedestal> m_Pedestals;

	// Token: 0x04000251 RID: 593
	[SerializeField]
	private List<Transform> m_Locations;

	// Token: 0x04000252 RID: 594
	[Header("DEV CHEATS")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x04000253 RID: 595
	private AudioClip m_HenryClip04;

	// Token: 0x04000254 RID: 596
	private AudioClip m_HenryClip05;
}
