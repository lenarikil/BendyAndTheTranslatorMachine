using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000097 RID: 151
public class CH3PowerCoreTaskController : CH3BaseTaskController
{
	// Token: 0x060006F1 RID: 1777 RVA: 0x0002D120 File Offset: 0x0002B320
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ObjectiveSprite = GameManager.Instance.AssetManager.GetAsset<Sprite>("UI/ObjectiveIcons/power_core_icon");
		this.m_BeginTaskClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Alice/TaskValveStart/");
		this.m_MissionEndClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Alice/TaskValve/");
		this.m_PowerCorePickupClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_valvepanelcorepickup");
		this.m_AliceMissionEndClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Alice/ch3_alice_34_valvemissionend");
		this.m_FinalLiftTrigger.SetActive(false);
		base.SetWeapon(this.m_WeaponStationController.WeaponStation.m_Plunger);
		this.m_Striker = GameManager.Instance.AssetManager.CreateAsset<StrikerAi>("GamePlay/Characters/Ai_Striker");
		this.m_Striker.gameObject.SetActive(false);
		for (int i = 0; i < this.m_InkPressurePuzzles.Count; i++)
		{
			CH3InkPressurePuzzle ch3InkPressurePuzzle = this.m_InkPressurePuzzles[i];
			ch3InkPressurePuzzle.ID = i;
			if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PowerCoreTask.Object[i].ID == i && GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PowerCoreTask.Object[i].IsComplete)
			{
				ch3InkPressurePuzzle.ForceComplete();
			}
			else
			{
				ch3InkPressurePuzzle.Activate();
			}
		}
	}

	// Token: 0x060006F2 RID: 1778 RVA: 0x0002D278 File Offset: 0x0002B478
	public override void Activate()
	{
		base.Activate();
		this.m_BendyController.SetActive(false);
		this.m_SearcherController.SetActive(true);
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PowerCoreTask.Status.IsComplete)
		{
			for (int i = 0; i < this.m_InkPressurePuzzles.Count; i++)
			{
				CH3InkPressurePuzzle ch3InkPressurePuzzle = this.m_InkPressurePuzzles[i];
				ch3InkPressurePuzzle.ActivateInteraction();
				ch3InkPressurePuzzle.OnComplete += this.HandleValveOnComplete;
			}
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.CutoutTask.Status.IsStarted)
		{
			this.GoToNextController();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PowerCoreTask.Status.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PowerCoreTask.Status.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x060006F3 RID: 1779 RVA: 0x0002D38C File Offset: 0x0002B58C
	private void GoToNextController()
	{
		for (int i = 0; i < this.m_InkPressurePuzzles.Count; i++)
		{
			CH3InkPressurePuzzle ch3InkPressurePuzzle = this.m_InkPressurePuzzles[i];
			if (ch3InkPressurePuzzle)
			{
				ch3InkPressurePuzzle.ForceComplete();
			}
		}
		if (this.m_Weapon)
		{
			this.m_Weapon.Dispose();
		}
		base.SendOnComplete();
	}

	// Token: 0x060006F4 RID: 1780 RVA: 0x0002D3E8 File Offset: 0x0002B5E8
	private void InternalActivate()
	{
		this.CheckForStriker();
		this.m_WeaponStationController.Block();
		for (int i = 0; i < this.m_BeginTaskClips.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_BeginTaskClips[i], SubtitleConstants.DIA_CH3_ALICE_VALVES_START[i], true));
			if (i >= this.m_BeginTaskClips.Length - 1)
			{
				audioObject.OnComplete += this.HandleBeginDialogueOnComplete;
			}
		}
		this.m_Weapon.Interaction.SetActive(false);
	}

	// Token: 0x060006F5 RID: 1781 RVA: 0x0002D46C File Offset: 0x0002B66C
	private void ForceStart()
	{
		this.m_LiftController.GoToFloor(GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor, false, false);
		DOTween.Sequence().InsertCallback(0.1f, delegate
		{
			this.m_LiftController.ForceCloseLift();
		});
		this.UpdateObjective();
		this.CheckForStriker();
		this.GetWeapon();
	}

	// Token: 0x060006F6 RID: 1782 RVA: 0x0002D4D0 File Offset: 0x0002B6D0
	private void ForceComplete()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_RETURN_TO_THE_ANGEL", "OBJECTIVES/CH3_OBJECTIVE_TASK_VALVE_CORES_COMPLETE_TIP", 0f, false, 0f));
		this.m_LiftController.GoToFloor(GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor, false, false);
		DOTween.Sequence().InsertCallback(0.1f, delegate
		{
			this.m_LiftController.ForceCloseLift();
		});
		if (this.m_Striker)
		{
			this.m_Striker.Dispose();
		}
		this.m_BendyController.SetActive(true);
		this.GetWeapon();
		for (int i = 0; i < this.m_InkPressurePuzzles.Count; i++)
		{
			CH3InkPressurePuzzle ch3InkPressurePuzzle = this.m_InkPressurePuzzles[i];
			if (ch3InkPressurePuzzle)
			{
				ch3InkPressurePuzzle.ForceComplete();
			}
		}
		this.m_FinalLiftTrigger.OnEnter += this.HandleFinalLiftTriggerOnEnter;
		this.m_FinalLiftTrigger.SetActive(true);
		base.ActivateDropbox();
	}

	// Token: 0x060006F7 RID: 1783 RVA: 0x0002D5CC File Offset: 0x0002B7CC
	private void UpdateObjective()
	{
		ObjectiveDataVO objectiveDataVO = ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_TASK_VALVE_CORES_START", "OBJECTIVES/CH3_OBJECTIVE_TASK_VALVE_CORES_TIP", 0f, false, 0f);
		for (int i = 0; i < GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PowerCoreTask.Object.Length; i++)
		{
			if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PowerCoreTask.Object[i].IsComplete)
			{
				this.m_PowerCoreCount++;
			}
		}
		objectiveDataVO.AddItemCounter(this.m_ObjectiveSprite, this.m_PowerCoreCount);
		GameManager.Instance.UpdateObjective(objectiveDataVO);
	}

	// Token: 0x060006F8 RID: 1784 RVA: 0x0002D678 File Offset: 0x0002B878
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

	// Token: 0x060006F9 RID: 1785 RVA: 0x0002D708 File Offset: 0x0002B908
	private void CheckForStriker()
	{
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PowerCoreTask.Object[2].IsComplete)
		{
			this.m_Striker.gameObject.SetActive(true);
			this.m_Striker.OnDeath += this.HandleStrikerOnDeath;
			this.m_Striker.PowerCoreSetActive(true);
			this.m_Striker.transform.position = this.m_StrikerSpawner.transform.position;
			this.m_Striker.transform.eulerAngles = new Vector3(0f, Random.Range(0f, 360f), 0f);
			this.m_Striker.UpdateWaypointList(this.m_RoamingList.Waypoints, false);
		}
	}

	// Token: 0x060006FA RID: 1786 RVA: 0x0002D7D8 File Offset: 0x0002B9D8
	protected override void BeginTask()
	{
		ObjectiveDataVO objectiveDataVO = ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_TASK_VALVE_CORES", "OBJECTIVES/CH3_OBJECTIVE_TASK_VALVE_CORES_TIP", 4f, false, 0f);
		objectiveDataVO.AddItemCounter(this.m_ObjectiveSprite, 0);
		GameManager.Instance.ShowObjective(objectiveDataVO);
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PowerCoreTask.Status.IsStarted = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x060006FB RID: 1787 RVA: 0x0002D87B File Offset: 0x0002BA7B
	private void HandleBeginDialogueOnComplete(object sender, EventArgs e)
	{
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_TASK_VALVE_CORES_START", "", 4f, false, 0f));
		base.EnableWeapon();
	}

	// Token: 0x060006FC RID: 1788 RVA: 0x0002D8AC File Offset: 0x0002BAAC
	private void HandleStrikerOnDeath(object sender, EventArgs e)
	{
		this.m_Striker.OnDeath -= this.HandleStrikerOnDeath;
		this.m_Striker.PowerCoreSetActive(false);
		Vector3 position = this.m_Striker.transform.position;
		Vector3 vector = position + Vector3.up * 5f;
		Interactable powerCore = GameManager.Instance.AssetManager.CreateAsset<Interactable>("GamePlay/CH3/CH3PowerCore");
		powerCore.transform.position = vector;
		powerCore.transform.DOMove(position, 0.5f, false).SetEase(Ease.OutBounce).OnComplete(delegate
		{
			this.GearDropOnComplete(powerCore);
		});
		this.m_BendyController.SetActive(true);
	}

	// Token: 0x060006FD RID: 1789 RVA: 0x0002D977 File Offset: 0x0002BB77
	private void GearDropOnComplete(Interactable powerCore)
	{
		powerCore.SetActive(true);
		powerCore.OnInteracted += this.HandleStrikerPowerCoreOnInteracted;
	}

	// Token: 0x060006FE RID: 1790 RVA: 0x0002D994 File Offset: 0x0002BB94
	private void HandleStrikerPowerCoreOnInteracted(object sender, EventArgs e)
	{
		Interactable interactable = (Interactable)sender;
		interactable.OnInteracted -= this.HandleStrikerPowerCoreOnInteracted;
		GameManager.Instance.AudioManager.Play(this.m_PowerCorePickupClip, AudioObjectType.SOUND_EFFECT, 0, false);
		interactable.Dispose();
		this.m_PowerCoreCount++;
		GameManager.Instance.CurrentObjective.ItemCounter++;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PowerCoreTask.Object[2].IsComplete = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		if (this.m_PowerCoreCount < 3)
		{
			GameManager.Instance.GameDataManager.Save(false, true);
		}
		this.CheckStatus();
	}

	// Token: 0x060006FF RID: 1791 RVA: 0x0002DA6C File Offset: 0x0002BC6C
	private void HandleValveOnComplete(object sender, EventArgs e)
	{
		CH3InkPressurePuzzle ch3InkPressurePuzzle = (CH3InkPressurePuzzle)sender;
		ch3InkPressurePuzzle.OnComplete -= this.HandleValveOnComplete;
		if (this.m_InkPressurePuzzles.Contains(ch3InkPressurePuzzle))
		{
			this.m_InkPressurePuzzles.Remove(ch3InkPressurePuzzle);
			this.m_PowerCoreCount++;
			GameManager.Instance.CurrentObjective.ItemCounter++;
		}
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PowerCoreTask.Object[ch3InkPressurePuzzle.ID].IsComplete = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		if (this.m_PowerCoreCount < 3)
		{
			GameManager.Instance.GameDataManager.Save(false, true);
		}
		this.CheckStatus();
	}

	// Token: 0x06000700 RID: 1792 RVA: 0x0002DB48 File Offset: 0x0002BD48
	private void CheckStatus()
	{
		if (this.m_PowerCoreCount == 2)
		{
			this.m_LiftController.GoToRandomFloor();
			return;
		}
		if (this.m_PowerCoreCount >= 3)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AliceMissionEndClip, "DIACH3/DIA_CH3_ALICE_13", false)).OnComplete += this.HandleMissionEndClipOnComplete;
			this.CollectAllPowerCores();
		}
	}

	// Token: 0x06000701 RID: 1793 RVA: 0x0002DBA8 File Offset: 0x0002BDA8
	private void CollectAllPowerCores()
	{
		this.m_FinalLiftTrigger.SetActive(true);
		this.m_FinalLiftTrigger.OnEnter += this.HandleFinalLiftTriggerOnEnter;
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.FEELING_THE_PRESSURE);
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PowerCoreTask.Status.IsComplete = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.ActivateDropbox();
	}

	// Token: 0x06000702 RID: 1794 RVA: 0x0002DC50 File Offset: 0x0002BE50
	private void HandleMissionEndClipOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleMissionEndClipOnComplete;
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_RETURN_TO_THE_ANGEL", "OBJECTIVES/CH3_OBJECTIVE_TASK_VALVE_CORES_COMPLETE_TIP", 4f, false, 0f));
	}

	// Token: 0x06000703 RID: 1795 RVA: 0x0002DCA0 File Offset: 0x0002BEA0
	private void HandleFinalLiftTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_FinalLiftTrigger.OnEnter -= this.HandleFinalLiftTriggerOnEnter;
		for (int i = 0; i < this.m_MissionEndClips.Length; i++)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_MissionEndClips[i], SubtitleConstants.DIALOGUE_CH3_ALICE_TASK_VALVES_LIFT[i], true));
		}
	}

	// Token: 0x06000704 RID: 1796 RVA: 0x0002DCF8 File Offset: 0x0002BEF8
	protected override void OnDisposed()
	{
		if (this.m_FinalLiftTrigger)
		{
			this.m_FinalLiftTrigger.OnEnter -= this.HandleFinalLiftTriggerOnEnter;
		}
		this.m_Striker = null;
		this.m_MissionEndClips = null;
		this.m_AliceMissionEndClip = null;
		this.m_PowerCorePickupClip = null;
		this.m_ObjectiveSprite = null;
		base.OnDisposed();
	}

	// Token: 0x0400063F RID: 1599
	private const int POWER_CORE_MAX = 3;

	// Token: 0x04000640 RID: 1600
	private const int POWER_CORE_ACTIVE = 2;

	// Token: 0x04000641 RID: 1601
	[Header("<Controllers>")]
	[SerializeField]
	private CH3LiftController m_LiftController;

	// Token: 0x04000642 RID: 1602
	[Header("Spawner")]
	[SerializeField]
	private SpecialSpawnerNode m_StrikerSpawner;

	// Token: 0x04000643 RID: 1603
	[SerializeField]
	private WaypointList m_RoamingList;

	// Token: 0x04000644 RID: 1604
	[Header("Puzzles")]
	[SerializeField]
	private List<CH3InkPressurePuzzle> m_InkPressurePuzzles;

	// Token: 0x04000645 RID: 1605
	[Header("Triggers")]
	[SerializeField]
	private EventTrigger m_FinalLiftTrigger;

	// Token: 0x04000646 RID: 1606
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x04000647 RID: 1607
	private StrikerAi m_Striker;

	// Token: 0x04000648 RID: 1608
	private AudioClip[] m_MissionEndClips;

	// Token: 0x04000649 RID: 1609
	private AudioClip[] m_BeginTaskClips;

	// Token: 0x0400064A RID: 1610
	private AudioClip m_PowerCorePickupClip;

	// Token: 0x0400064B RID: 1611
	private AudioClip m_AliceMissionEndClip;

	// Token: 0x0400064C RID: 1612
	private Sprite m_ObjectiveSprite;

	// Token: 0x0400064D RID: 1613
	private int m_PowerCoreCount;
}
