using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000096 RID: 150
public class CH3GearTaskController : CH3BaseTaskController
{
	// Token: 0x060006D6 RID: 1750 RVA: 0x0002C030 File Offset: 0x0002A230
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ObjectiveSprite = GameManager.Instance.AssetManager.GetAsset<Sprite>("UI/ObjectiveIcons/gear_icon");
		this.m_BeginTaskClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Alice/TasksBegin/");
		this.m_MissionCompleteClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Alice/TaskGearEnd/");
		this.m_MissionEndClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Alice/TaskGear/");
		this.m_TakeGearClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_gearmission_takegear");
		this.m_AliceMissionIntroClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Alice/ch3_alice_22_gearmissionintro");
		this.m_HenryTrueClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Henry/ch3_henry_27_valvepuzzle_trueA");
		this.m_HenryFalseClip_01 = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Henry/ch3_henry_25_valvepuzzle_falseA");
		this.m_HenryFalseClip_02 = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Henry/ch3_henry_26_valvepuzzle_falseB");
		this.m_FinalLiftTrigger.SetActive(false);
		this.m_Piper = GameManager.Instance.AssetManager.CreateAsset<PiperAi>("GamePlay/Characters/Ai_Piper");
		this.m_Piper.gameObject.SetActive(false);
		base.SetWeapon(this.m_WeaponStationController.WeaponStation.m_Wrench);
		for (int i = 0; i < this.m_GearPanels.Count; i++)
		{
			CH3GearPanel ch3GearPanel = this.m_GearPanels[i];
			ch3GearPanel.ID = i;
			if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.GearTask.Object[i].ID == i && GameManager.Instance.GameData.CurrentSaveFile.CH3Data.GearTask.Object[i].IsComplete)
			{
				ch3GearPanel.ForceComplete();
			}
			else
			{
				ch3GearPanel.Activate();
			}
		}
		for (int j = 0; j < this.m_EmptyGearPanels.Count; j++)
		{
			if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.GearTask.Status.IsComplete)
			{
				this.m_EmptyGearPanels[j].ForceComplete();
			}
			else
			{
				this.m_EmptyGearPanels[j].Activate();
			}
		}
		this.m_InkDemonWarningTrigger.SetActive(false);
		this.m_BendyDontRunTrigger.SetActive(false);
		this.m_DontRunClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Alice/InkDemon/");
	}

	// Token: 0x060006D7 RID: 1751 RVA: 0x0002C268 File Offset: 0x0002A468
	public override void Activate()
	{
		base.Activate();
		this.m_BendyController.SetActive(false);
		this.m_SearcherController.SetActive(true);
		this.m_ProjectionistScareController.Activate();
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH3Data.GearTask.Status.IsComplete)
		{
			for (int i = 0; i < this.m_GearPanels.Count; i++)
			{
				CH3GearPanel ch3GearPanel = this.m_GearPanels[i];
				ch3GearPanel.RotateGears();
				ch3GearPanel.ActivateInteraction();
				ch3GearPanel.OnComplete += this.HandleGearPanelOnComplete;
			}
			for (int j = 0; j < this.m_EmptyGearPanels.Count; j++)
			{
				CH3GearPanel ch3GearPanel2 = this.m_EmptyGearPanels[j];
				ch3GearPanel2.RotateGears();
				ch3GearPanel2.ActivateInteraction();
				ch3GearPanel2.OnComplete += this.HandleEmptyGearPanelOnComplete;
			}
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ThickInkTask.Status.IsStarted)
		{
			this.GoToNextController();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.GearTask.Status.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.GearTask.Status.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x060006D8 RID: 1752 RVA: 0x0002C3CC File Offset: 0x0002A5CC
	private void GoToNextController()
	{
		for (int i = 0; i < this.m_GearPanels.Count; i++)
		{
			CH3GearPanel ch3GearPanel = this.m_GearPanels[i];
			if (ch3GearPanel)
			{
				ch3GearPanel.ForceComplete();
			}
		}
		for (int j = 0; j < this.m_EmptyGearPanels.Count; j++)
		{
			CH3GearPanel ch3GearPanel2 = this.m_EmptyGearPanels[j];
			if (ch3GearPanel2)
			{
				ch3GearPanel2.ForceComplete();
			}
		}
		if (this.m_Weapon)
		{
			this.m_Weapon.Dispose();
		}
		base.SendOnComplete();
	}

	// Token: 0x060006D9 RID: 1753 RVA: 0x0002C45C File Offset: 0x0002A65C
	private void InternalActivate()
	{
		this.CheckForPiper();
		this.m_WeaponStationController.Block();
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AliceMissionIntroClip, "DIACH3/DIA_CH3_ALICE_01", false)).OnComplete += this.HandleBeginDialogueOnComplete;
		this.m_InkDemonWarningTrigger.OnEnter -= this.HandleInkDemonWarningTriggerOnEnter;
		this.m_InkDemonWarningTrigger.OnEnter += this.HandleInkDemonWarningTriggerOnEnter;
		this.m_InkDemonWarningTrigger.SetActive(true);
		this.m_BendyDontRunTrigger.OnEnter -= this.HandleBendyDontRunTriggerOnEnter;
		this.m_BendyDontRunTrigger.OnEnter += this.HandleBendyDontRunTriggerOnEnter;
		this.m_BendyDontRunTrigger.SetActive(true);
		this.m_Weapon.Interaction.SetActive(false);
	}

	// Token: 0x060006DA RID: 1754 RVA: 0x0002C52C File Offset: 0x0002A72C
	private void ForceStart()
	{
		this.m_LiftController.GoToFloor(GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor, false, false);
		DOTween.Sequence().InsertCallback(0.1f, delegate
		{
			this.m_LiftController.ForceCloseLift();
		});
		this.UpdateObjective();
		this.CheckForPiper();
		this.GetWeapon();
		if (this.m_GearCount < 1)
		{
			this.m_InkDemonWarningTrigger.OnEnter -= this.HandleInkDemonWarningTriggerOnEnter;
			this.m_InkDemonWarningTrigger.OnEnter += this.HandleInkDemonWarningTriggerOnEnter;
			this.m_InkDemonWarningTrigger.SetActive(true);
			this.m_BendyDontRunTrigger.OnEnter -= this.HandleBendyDontRunTriggerOnEnter;
			this.m_BendyDontRunTrigger.OnEnter += this.HandleBendyDontRunTriggerOnEnter;
			this.m_BendyDontRunTrigger.SetActive(true);
		}
	}

	// Token: 0x060006DB RID: 1755 RVA: 0x0002C60C File Offset: 0x0002A80C
	private void ForceComplete()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_RETURN_TO_THE_ANGEL", "OBJECTIVES/CH3_OBJECTIVE_TASK_GEARS_COMPLETE_TIP", 0f, false, 0f));
		this.m_LiftController.GoToFloor(GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor, false, false);
		DOTween.Sequence().InsertCallback(0.1f, delegate
		{
			this.m_LiftController.ForceCloseLift();
		});
		if (this.m_Piper)
		{
			this.m_Piper.Dispose();
		}
		this.m_BendyController.SetActive(true);
		this.GetWeapon();
		for (int i = 0; i < this.m_GearPanels.Count; i++)
		{
			CH3GearPanel ch3GearPanel = this.m_GearPanels[i];
			if (ch3GearPanel)
			{
				ch3GearPanel.ForceComplete();
			}
		}
		for (int j = 0; j < this.m_EmptyGearPanels.Count; j++)
		{
			CH3GearPanel ch3GearPanel2 = this.m_EmptyGearPanels[j];
			if (ch3GearPanel2)
			{
				ch3GearPanel2.ForceComplete();
			}
		}
		this.m_FinalLiftTrigger.OnEnter += this.HandleFinalLiftTriggerOnEnter;
		this.m_FinalLiftTrigger.SetActive(true);
		base.ActivateDropbox();
	}

	// Token: 0x060006DC RID: 1756 RVA: 0x0002C73C File Offset: 0x0002A93C
	private void UpdateObjective()
	{
		ObjectiveDataVO objectiveDataVO = ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_TASK_GEARS_START", "OBJECTIVES/CH3_OBJECTIVE_TASK_GEARS_TIP", 0f, false, 0f);
		for (int i = 0; i < GameManager.Instance.GameData.CurrentSaveFile.CH3Data.GearTask.Object.Length; i++)
		{
			if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.GearTask.Object[i].IsComplete)
			{
				this.m_GearCount++;
			}
		}
		objectiveDataVO.AddItemCounter(this.m_ObjectiveSprite, this.m_GearCount);
		GameManager.Instance.UpdateObjective(objectiveDataVO);
	}

	// Token: 0x060006DD RID: 1757 RVA: 0x0002C7E8 File Offset: 0x0002A9E8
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

	// Token: 0x060006DE RID: 1758 RVA: 0x0002C878 File Offset: 0x0002AA78
	private void CheckForPiper()
	{
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH3Data.GearTask.Object[2].IsComplete)
		{
			this.m_Piper.gameObject.SetActive(true);
			this.m_Piper.OnDeath += this.HandlePiperOnDeath;
			this.m_Piper.GearSetActive(true);
			this.m_Piper.transform.position = this.m_PiperSpawner.transform.position;
			this.m_Piper.transform.eulerAngles = new Vector3(0f, Random.Range(0f, 360f), 0f);
			this.m_Piper.UpdateWaypointList(this.m_RoamingList.Waypoints, false);
		}
	}

	// Token: 0x060006DF RID: 1759 RVA: 0x0002C948 File Offset: 0x0002AB48
	private void HandleBeginDialogueOnComplete(object sender, EventArgs e)
	{
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_TASK_GEARS_START", string.Empty, 4f, false, 0f));
		base.EnableWeapon();
	}

	// Token: 0x060006E0 RID: 1760 RVA: 0x0002C97C File Offset: 0x0002AB7C
	protected override void BeginTask()
	{
		ObjectiveDataVO objectiveDataVO = ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_TASK_GEARS", "OBJECTIVES/CH3_OBJECTIVE_TASK_GEARS_TIP", 4f, false, 0f);
		objectiveDataVO.AddItemCounter(this.m_ObjectiveSprite, 0);
		GameManager.Instance.ShowObjective(objectiveDataVO);
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.GearTask.Status.IsStarted = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x060006E1 RID: 1761 RVA: 0x0002CA20 File Offset: 0x0002AC20
	private void HandleInkDemonWarningTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_InkDemonWarningTrigger.OnEnter -= this.HandleInkDemonWarningTriggerOnEnter;
		for (int i = 0; i < this.m_BeginTaskClips.Length; i++)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_BeginTaskClips[i], SubtitleConstants.DIALOGUE_CH3_ALICE_BEGIN_TASKS[i], true));
		}
	}

	// Token: 0x060006E2 RID: 1762 RVA: 0x0002CA78 File Offset: 0x0002AC78
	private void HandleBendyDontRunTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_BendyDontRunTrigger.OnEnter -= this.HandleBendyDontRunTriggerOnEnter;
		for (int i = 0; i < this.m_DontRunClips.Length; i++)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_DontRunClips[i], SubtitleConstants.DIALOGUE_CH3_ALICE_INK_DEMON[i], true));
		}
	}

	// Token: 0x060006E3 RID: 1763 RVA: 0x0002CAD0 File Offset: 0x0002ACD0
	private void HandlePiperOnDeath(object sender, EventArgs e)
	{
		this.m_Piper.OnDeath -= this.HandlePiperOnDeath;
		this.m_Piper.GearSetActive(false);
		Vector3 position = this.m_Piper.transform.position;
		Vector3 vector = position + Vector3.up * 5f;
		Interactable gear = GameManager.Instance.AssetManager.CreateAsset<Interactable>("GamePlay/CH3/CH3Gear");
		gear.transform.position = vector;
		gear.transform.DOMove(position, 0.5f, false).SetEase(Ease.OutBounce).OnComplete(delegate
		{
			this.GearDropOnComplete(gear);
		});
		this.m_BendyController.SetActive(true);
	}

	// Token: 0x060006E4 RID: 1764 RVA: 0x0002CB9B File Offset: 0x0002AD9B
	private void GearDropOnComplete(Interactable gear)
	{
		gear.SetActive(true);
		gear.OnInteracted += this.HandlePiperGearOnInteracted;
	}

	// Token: 0x060006E5 RID: 1765 RVA: 0x0002CBB8 File Offset: 0x0002ADB8
	private void HandlePiperGearOnInteracted(object sender, EventArgs e)
	{
		Interactable interactable = (Interactable)sender;
		interactable.OnInteracted -= this.HandlePiperGearOnInteracted;
		GameManager.Instance.AudioManager.Play(this.m_TakeGearClip, AudioObjectType.SOUND_EFFECT, 0, false);
		interactable.Dispose();
		this.m_GearCount++;
		GameManager.Instance.CurrentObjective.ItemCounter++;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.GearTask.Object[2].IsComplete = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		if (this.m_GearCount < 3)
		{
			GameManager.Instance.GameDataManager.Save(false, true);
		}
		this.CheckStatus();
	}

	// Token: 0x060006E6 RID: 1766 RVA: 0x0002CC90 File Offset: 0x0002AE90
	private void HandleGearPanelOnComplete(object sender, EventArgs e)
	{
		CH3GearPanel ch3GearPanel = (CH3GearPanel)sender;
		ch3GearPanel.OnComplete -= this.HandleGearPanelOnComplete;
		if (this.m_GearPanels.Contains(ch3GearPanel))
		{
			this.m_GearPanels.Remove(ch3GearPanel);
			this.m_GearCount++;
			GameManager.Instance.CurrentObjective.ItemCounter++;
		}
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.GearTask.Object[ch3GearPanel.ID].IsComplete = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		if (this.m_GearCount < 3)
		{
			GameManager.Instance.GameDataManager.Save(false, true);
		}
		this.CheckStatus();
	}

	// Token: 0x060006E7 RID: 1767 RVA: 0x0002CD6C File Offset: 0x0002AF6C
	private void CheckStatus()
	{
		if (this.m_GearCount == 1)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryTrueClip, "DIACH3/DIA_CH3_HENRY_28", false));
			return;
		}
		if (this.m_GearCount == 2)
		{
			this.m_LiftController.GoToRandomFloor();
			return;
		}
		if (this.m_GearCount >= 3)
		{
			for (int i = 0; i < this.m_MissionCompleteClips.Length; i++)
			{
				AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_MissionCompleteClips[i], SubtitleConstants.DIA_CH3_ALICE_GEAR_END[i], true));
				if (i >= this.m_MissionCompleteClips.Length - 1)
				{
					audioObject.OnComplete += this.HandleMissionCompleteDialogueOnComplete;
				}
			}
			this.CollectAllGears();
		}
	}

	// Token: 0x060006E8 RID: 1768 RVA: 0x0002CE18 File Offset: 0x0002B018
	private void CollectAllGears()
	{
		for (int i = 0; i < this.m_GearPanels.Count; i++)
		{
			this.m_GearPanels[i].DisableInteraction();
		}
		this.m_FinalLiftTrigger.SetActive(true);
		this.m_FinalLiftTrigger.OnEnter += this.HandleFinalLiftTriggerOnEnter;
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.SPARE_PARTS);
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.GearTask.Status.IsComplete = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.ActivateDropbox();
	}

	// Token: 0x060006E9 RID: 1769 RVA: 0x0002CEE4 File Offset: 0x0002B0E4
	private void HandleEmptyGearPanelOnComplete(object sender, EventArgs e)
	{
		(sender as CH3GearPanel).OnComplete -= this.HandleEmptyGearPanelOnComplete;
		if (this.m_FalseCount == 0)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryFalseClip_01, "DIACH3/DIA_CH3_HENRY_26", false));
		}
		else if (this.m_FalseCount == 1)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryFalseClip_02, "DIACH3/DIA_CH3_HENRY_27", false));
		}
		this.m_FalseCount++;
	}

	// Token: 0x060006EA RID: 1770 RVA: 0x0002CF64 File Offset: 0x0002B164
	private void HandleMissionCompleteDialogueOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleMissionCompleteDialogueOnComplete;
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_RETURN_TO_THE_ANGEL", "OBJECTIVES/CH3_OBJECTIVE_TASK_GEARS_COMPLETE_TIP", 4f, false, 0f));
	}

	// Token: 0x060006EB RID: 1771 RVA: 0x0002CFB4 File Offset: 0x0002B1B4
	private void HandleFinalLiftTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_FinalLiftTrigger.OnEnter -= this.HandleFinalLiftTriggerOnEnter;
		for (int i = 0; i < this.m_MissionEndClips.Length; i++)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_MissionEndClips[i], SubtitleConstants.DIALOGUE_CH3_ALICE_TASK_GEARS_LIFT[i], true));
		}
	}

	// Token: 0x060006EC RID: 1772 RVA: 0x0002D00C File Offset: 0x0002B20C
	private void ClearWarningDialogues()
	{
		if (this.m_InkDemonWarningTrigger)
		{
			this.m_InkDemonWarningTrigger.SetActive(false);
			this.m_InkDemonWarningTrigger.OnEnter -= this.HandleInkDemonWarningTriggerOnEnter;
		}
		if (this.m_BendyDontRunTrigger)
		{
			this.m_BendyDontRunTrigger.SetActive(false);
			this.m_BendyDontRunTrigger.OnEnter -= this.HandleBendyDontRunTriggerOnEnter;
		}
	}

	// Token: 0x060006ED RID: 1773 RVA: 0x0002D07C File Offset: 0x0002B27C
	protected override void OnDisposed()
	{
		this.ClearWarningDialogues();
		if (this.m_FinalLiftTrigger != null)
		{
			this.m_FinalLiftTrigger.Dispose();
		}
		this.m_Piper = null;
		this.m_MissionEndClips = null;
		this.m_BeginTaskClips = null;
		this.m_DontRunClips = null;
		this.m_TakeGearClip = null;
		this.m_AliceMissionIntroClip = null;
		this.m_HenryTrueClip = null;
		this.m_HenryFalseClip_01 = null;
		this.m_HenryFalseClip_02 = null;
		this.m_MissionCompleteClips = null;
		this.m_ObjectiveSprite = null;
		base.OnDisposed();
	}

	// Token: 0x04000627 RID: 1575
	private const int GEAR_MAX = 3;

	// Token: 0x04000628 RID: 1576
	private const int GEAR_ACTIVE = 2;

	// Token: 0x04000629 RID: 1577
	[Header("<Controllers>")]
	[SerializeField]
	private CH3LiftController m_LiftController;

	// Token: 0x0400062A RID: 1578
	[SerializeField]
	private CH3ProjectionistScareController m_ProjectionistScareController;

	// Token: 0x0400062B RID: 1579
	[Header("Spawner")]
	[SerializeField]
	private SpecialSpawnerNode m_PiperSpawner;

	// Token: 0x0400062C RID: 1580
	[SerializeField]
	private WaypointList m_RoamingList;

	// Token: 0x0400062D RID: 1581
	[Header("Puzzles")]
	[SerializeField]
	private List<CH3GearPanel> m_GearPanels;

	// Token: 0x0400062E RID: 1582
	[SerializeField]
	private List<CH3GearPanel> m_EmptyGearPanels;

	// Token: 0x0400062F RID: 1583
	[Header("Triggers")]
	[SerializeField]
	private EventTrigger m_FinalLiftTrigger;

	// Token: 0x04000630 RID: 1584
	[Header("Alice Angel Dialogue")]
	[SerializeField]
	private EventTrigger m_InkDemonWarningTrigger;

	// Token: 0x04000631 RID: 1585
	[SerializeField]
	private EventTrigger m_BendyDontRunTrigger;

	// Token: 0x04000632 RID: 1586
	private PiperAi m_Piper;

	// Token: 0x04000633 RID: 1587
	private AudioClip[] m_MissionEndClips;

	// Token: 0x04000634 RID: 1588
	private AudioClip[] m_BeginTaskClips;

	// Token: 0x04000635 RID: 1589
	private AudioClip[] m_DontRunClips;

	// Token: 0x04000636 RID: 1590
	private AudioClip m_TakeGearClip;

	// Token: 0x04000637 RID: 1591
	private AudioClip m_AliceMissionIntroClip;

	// Token: 0x04000638 RID: 1592
	private AudioClip m_HenryTrueClip;

	// Token: 0x04000639 RID: 1593
	private AudioClip m_HenryFalseClip_01;

	// Token: 0x0400063A RID: 1594
	private AudioClip m_HenryFalseClip_02;

	// Token: 0x0400063B RID: 1595
	private AudioClip[] m_MissionCompleteClips;

	// Token: 0x0400063C RID: 1596
	private int m_FalseCount;

	// Token: 0x0400063D RID: 1597
	private Sprite m_ObjectiveSprite;

	// Token: 0x0400063E RID: 1598
	private int m_GearCount;
}
