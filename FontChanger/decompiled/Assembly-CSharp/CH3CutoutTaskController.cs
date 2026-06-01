using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000095 RID: 149
public class CH3CutoutTaskController : CH3BaseTaskController
{
	// Token: 0x060006C4 RID: 1732 RVA: 0x0002B77C File Offset: 0x0002997C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ObjectiveSprite = GameManager.Instance.AssetManager.GetAsset<Sprite>("UI/ObjectiveIcons/cutout_icon");
		this.m_BeginTaskClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Alice/TaskCutoutStart/");
		this.m_MissionEndClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Alice/TaskCutoutEnd/");
		this.m_CutoutMax = this.m_Cutouts.Count;
		base.SetWeapon(this.m_WeaponStationController.WeaponStation.m_Axe);
	}

	// Token: 0x060006C5 RID: 1733 RVA: 0x0002B7FC File Offset: 0x000299FC
	public override void Activate()
	{
		base.Activate();
		this.m_SearcherController.SetActive(true);
		this.m_GangsterController.SetActive(true);
		for (int i = 0; i < this.m_Cutouts.Count; i++)
		{
			Breakable breakable = this.m_Cutouts[i];
			if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.CutoutTask.Object[i].ID == i && GameManager.Instance.GameData.CurrentSaveFile.CH3Data.CutoutTask.Object[i].IsComplete)
			{
				breakable.Dispose();
			}
		}
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH3Data.CutoutTask.Status.IsComplete)
		{
			for (int j = 0; j < this.m_Cutouts.Count; j++)
			{
				Breakable breakable2 = this.m_Cutouts[j];
				if (breakable2)
				{
					breakable2.OnBroken += this.HandleCutoutOnBroken;
				}
			}
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ButcherGangTask.IsStarted)
		{
			this.GoToNextController();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.CutoutTask.Status.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.CutoutTask.Status.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x060006C6 RID: 1734 RVA: 0x0002B988 File Offset: 0x00029B88
	private void GoToNextController()
	{
		for (int i = 0; i < this.m_Cutouts.Count; i++)
		{
			Breakable breakable = this.m_Cutouts[i];
			if (breakable)
			{
				breakable.Dispose();
			}
		}
		if (this.m_Weapon)
		{
			this.m_Weapon.Dispose();
		}
		base.SendOnComplete();
	}

	// Token: 0x060006C7 RID: 1735 RVA: 0x0002B9E4 File Offset: 0x00029BE4
	private void InternalActivate()
	{
		this.m_WeaponStationController.Block();
		for (int i = 0; i < this.m_BeginTaskClips.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_BeginTaskClips[i], SubtitleConstants.DIA_CH3_ALICE_CUTOUTS_START[i], true));
			if (i >= this.m_BeginTaskClips.Length - 1)
			{
				audioObject.OnComplete += this.HandleBeginDialogueOnComplete;
			}
		}
		this.m_Weapon.Interaction.SetActive(false);
	}

	// Token: 0x060006C8 RID: 1736 RVA: 0x0002BA60 File Offset: 0x00029C60
	private void ForceStart()
	{
		this.m_LiftController.GoToFloor(GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor, false, false);
		DOTween.Sequence().InsertCallback(0.1f, delegate
		{
			this.m_LiftController.ForceCloseLift();
		});
		this.UpdateObjective();
		this.GetWeapon();
	}

	// Token: 0x060006C9 RID: 1737 RVA: 0x0002BABC File Offset: 0x00029CBC
	private void ForceComplete()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_RETURN_TO_THE_ANGEL", "OBJECTIVES/CH3_OBJECTIVE_TASK_CUTOUT_COMPLETE_TIP", 0f, false, 0f));
		this.m_LiftController.GoToFloor(GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor, false, false);
		DOTween.Sequence().InsertCallback(0.1f, delegate
		{
			this.m_LiftController.ForceCloseLift();
		});
		this.m_BendyController.SetActive(true);
		this.GetWeapon();
		for (int i = 0; i < this.m_Cutouts.Count; i++)
		{
			Breakable breakable = this.m_Cutouts[i];
			if (breakable)
			{
				breakable.Dispose();
			}
		}
		base.ActivateDropbox();
	}

	// Token: 0x060006CA RID: 1738 RVA: 0x0002BB80 File Offset: 0x00029D80
	private void UpdateObjective()
	{
		ObjectiveDataVO objectiveDataVO = ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_TASK_CUTOUT_START", "OBJECTIVES/CH3_OBJECTIVE_TASK_CUTOUT_TIP", 0f, false, 0f);
		for (int i = 0; i < GameManager.Instance.GameData.CurrentSaveFile.CH3Data.CutoutTask.Object.Length; i++)
		{
			if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.CutoutTask.Object[i].IsComplete)
			{
				this.m_CutoutCount++;
			}
		}
		objectiveDataVO.AddItemCounter(this.m_ObjectiveSprite, this.m_CutoutMax - this.m_CutoutCount);
		GameManager.Instance.UpdateObjective(objectiveDataVO);
	}

	// Token: 0x060006CB RID: 1739 RVA: 0x0002BC34 File Offset: 0x00029E34
	private void GetWeapon()
	{
		if (this.m_Weapon)
		{
			PlayerController player = GameManager.Instance.Player;
			player.InactiveWeapon = player.WeaponGameObject;
			player.InactiveWeapon.gameObject.SetActive(false);
			player.WeaponGameObject = this.m_Weapon.gameObject;
			this.m_Weapon.SetParentAndAlign(player.WeaponParent);
			this.m_Weapon.Equip();
			this.m_Weapon.Interaction.SetActive(false);
			this.m_Weapon.Interaction.Dispose();
		}
	}

	// Token: 0x060006CC RID: 1740 RVA: 0x0002BCC4 File Offset: 0x00029EC4
	protected override void BeginTask()
	{
		ObjectiveDataVO objectiveDataVO = ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_TASK_CUTOUT", "OBJECTIVES/CH3_OBJECTIVE_TASK_CUTOUT_TIP", 4f, false, 0f);
		objectiveDataVO.AddItemCounter(this.m_ObjectiveSprite, this.m_CutoutMax);
		GameManager.Instance.ShowObjective(objectiveDataVO);
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.CutoutTask.Status.IsStarted = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x060006CD RID: 1741 RVA: 0x0002BD6C File Offset: 0x00029F6C
	private void HandleBeginDialogueOnComplete(object sender, EventArgs e)
	{
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_TASK_CUTOUT_START", string.Empty, 4f, false, 0f));
		base.EnableWeapon();
	}

	// Token: 0x060006CE RID: 1742 RVA: 0x0002BDA0 File Offset: 0x00029FA0
	private void HandleCutoutOnBroken(object sender, EventArgs e)
	{
		Breakable breakable = (Breakable)sender;
		breakable.OnBroken -= this.HandleCutoutOnBroken;
		int num = -1;
		if (this.m_Cutouts.Contains(breakable))
		{
			num = this.m_Cutouts.IndexOf(breakable);
			this.m_CutoutCount++;
			GameManager.Instance.CurrentObjective.ItemCounter--;
		}
		if (num > -1)
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data.CutoutTask.Object[num].IsComplete = true;
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
			if (this.m_CutoutCount == 6 || this.m_CutoutCount == 12)
			{
				GameManager.Instance.GameDataManager.Save(false, true);
			}
		}
		this.CheckStatus();
	}

	// Token: 0x060006CF RID: 1743 RVA: 0x0002BE88 File Offset: 0x0002A088
	private void CheckStatus()
	{
		if (this.m_CutoutCount == 2)
		{
			this.m_LiftController.GoToRandomFloor();
			return;
		}
		if (this.m_CutoutCount >= this.m_CutoutMax)
		{
			this.m_LiftController.GoToRandomFloor();
			for (int i = 0; i < this.m_MissionEndClips.Length; i++)
			{
				AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_MissionEndClips[i], SubtitleConstants.DIA_CH3_ALICE_CUTOUTS_END[i], true));
				if (i >= this.m_MissionEndClips.Length - 1)
				{
					audioObject.OnComplete += this.HandleMissionEndClipsOnComplete;
				}
			}
			this.BreakAllCutouts();
		}
	}

	// Token: 0x060006D0 RID: 1744 RVA: 0x0002BF1C File Offset: 0x0002A11C
	private void BreakAllCutouts()
	{
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.ANGER_MANAGEMENT);
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.CutoutTask.Status.IsComplete = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x060006D1 RID: 1745 RVA: 0x0002BF98 File Offset: 0x0002A198
	private void HandleMissionEndClipsOnComplete(object sender, EventArgs e)
	{
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_RETURN_TO_THE_ANGEL", "OBJECTIVES/CH3_OBJECTIVE_TASK_CUTOUT_COMPLETE_TIP", 4f, false, 0f));
		this.m_BendyController.GoToCutout();
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.ANGER_MANAGEMENT);
		base.ActivateDropbox();
	}

	// Token: 0x060006D2 RID: 1746 RVA: 0x0002BFF0 File Offset: 0x0002A1F0
	protected override void OnDisposed()
	{
		this.m_ObjectiveSprite = null;
		this.m_MissionEndClips = null;
		this.m_BeginTaskClips = null;
		base.OnDisposed();
	}

	// Token: 0x0400061F RID: 1567
	[Header("<Controllers>")]
	[SerializeField]
	private CH3LiftController m_LiftController;

	// Token: 0x04000620 RID: 1568
	[Header("Task Objective")]
	[SerializeField]
	private List<Breakable> m_Cutouts;

	// Token: 0x04000621 RID: 1569
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x04000622 RID: 1570
	private int m_CutoutMax;

	// Token: 0x04000623 RID: 1571
	private int m_CutoutCount;

	// Token: 0x04000624 RID: 1572
	private Sprite m_ObjectiveSprite;

	// Token: 0x04000625 RID: 1573
	private AudioClip[] m_MissionEndClips;

	// Token: 0x04000626 RID: 1574
	private AudioClip[] m_BeginTaskClips;
}
