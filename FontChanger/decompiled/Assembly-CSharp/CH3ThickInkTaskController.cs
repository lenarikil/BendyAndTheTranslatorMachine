using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000099 RID: 153
public class CH3ThickInkTaskController : CH3BaseTaskController
{
	// Token: 0x0600072F RID: 1839 RVA: 0x0002F2F4 File Offset: 0x0002D4F4
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ObjectiveSprite = GameManager.Instance.AssetManager.GetAsset<Sprite>("UI/ObjectiveIcons/thick_ink_icon");
		this.m_BeginTaskClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Alice/TaskThickInkStart/");
		this.m_MissionEndClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Alice/TaskThickInk/");
		this.m_ThickInkPickup = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_thickinkpickup");
		this.m_MissionCompleteClips = new AudioClip[]
		{
			GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Alice/ch3_alice_30_searchermissionendA"),
			GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Alice/ch3_alice_31_searchermissionendB")
		};
		this.m_FinalLiftTrigger.SetActive(false);
		base.SetWeapon(this.m_WeaponStationController.WeaponStation.m_InkTool);
		this.m_Fisher = GameManager.Instance.AssetManager.CreateAsset<FisherAi>("GamePlay/Characters/Ai_Fisher");
		this.m_Fisher.gameObject.SetActive(false);
		this.m_SwollenSearcherPrefab = GameManager.Instance.AssetManager.CreateAsset<SwollenSearcherAi>("GamePlay/Characters/Ai_SwollenSearcher");
		this.m_SwollenSearcherPrefab.gameObject.SetActive(false);
	}

	// Token: 0x06000730 RID: 1840 RVA: 0x0002F408 File Offset: 0x0002D608
	public override void Activate()
	{
		base.Activate();
		this.m_BendyController.SetActive(false);
		this.m_SearcherController.SetActive(true);
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ThickInkTask.Status.IsComplete)
		{
			for (int i = 0; i < this.m_SpawnPositions.Count; i++)
			{
				CH3ThickInkTaskController.SpawnPoints spawnPoints = new CH3ThickInkTaskController.SpawnPoints();
				spawnPoints.SpawnPoint = this.m_SpawnPositions[i];
				this.m_SpawnPoints.Add(spawnPoints);
			}
			for (int j = 0; j < 2; j++)
			{
				this.SpawnSwollenSearcher();
			}
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PowerCoreTask.Status.IsStarted)
		{
			this.GoToNextController();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ThickInkTask.Status.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ThickInkTask.Status.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x06000731 RID: 1841 RVA: 0x0002F530 File Offset: 0x0002D730
	private void GoToNextController()
	{
		if (this.m_SwollenSearchers != null)
		{
			for (int i = 0; i < this.m_SwollenSearchers.Count; i++)
			{
				this.m_SwollenSearchers[i].Dispose();
			}
		}
		if (this.m_Weapon)
		{
			this.m_Weapon.Dispose();
		}
		base.SendOnComplete();
	}

	// Token: 0x06000732 RID: 1842 RVA: 0x0002F58C File Offset: 0x0002D78C
	private void InternalActivate()
	{
		this.CheckForPiper();
		this.m_WeaponStationController.Block();
		for (int i = 0; i < this.m_BeginTaskClips.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_BeginTaskClips[i], SubtitleConstants.DIA_CH3_ALICE_THICK_INK_START[i], true));
			if (i >= this.m_BeginTaskClips.Length - 1)
			{
				audioObject.OnComplete += this.HandleBeginDialogueOnComplete;
			}
		}
		this.m_Weapon.Interaction.SetActive(false);
	}

	// Token: 0x06000733 RID: 1843 RVA: 0x0002F610 File Offset: 0x0002D810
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
	}

	// Token: 0x06000734 RID: 1844 RVA: 0x0002F674 File Offset: 0x0002D874
	private void ForceComplete()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_RETURN_TO_THE_ANGEL", "OBJECTIVES/CH3_OBJECTIVE_TASK_THICK_INK_COMPLETE_TIP", 0f, false, 0f));
		this.m_LiftController.GoToFloor(GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor, false, false);
		DOTween.Sequence().InsertCallback(0.1f, delegate
		{
			this.m_LiftController.ForceCloseLift();
		});
		if (this.m_Fisher)
		{
			this.m_Fisher.Dispose();
		}
		this.m_BendyController.SetActive(true);
		this.GetWeapon();
		if (this.m_SwollenSearchers != null)
		{
			for (int i = 0; i < this.m_SwollenSearchers.Count; i++)
			{
				this.m_SwollenSearchers[i].Dispose();
			}
		}
		this.m_FinalLiftTrigger.OnEnter += this.HandleFinalLiftTriggerOnEnter;
		this.m_FinalLiftTrigger.SetActive(true);
		base.ActivateDropbox();
	}

	// Token: 0x06000735 RID: 1845 RVA: 0x0002F770 File Offset: 0x0002D970
	private void UpdateObjective()
	{
		ObjectiveDataVO objectiveDataVO = ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_TASK_THICK_INK_START", "OBJECTIVES/CH3_OBJECTIVE_TASK_THICK_INK_TIP", 0f, false, 0f);
		for (int i = 0; i < GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ThickInkTask.Object.Length; i++)
		{
			if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ThickInkTask.Object[i].IsComplete)
			{
				this.m_ThickInkCount++;
			}
		}
		objectiveDataVO.AddItemCounter(this.m_ObjectiveSprite, this.m_ThickInkCount);
		GameManager.Instance.UpdateObjective(objectiveDataVO);
	}

	// Token: 0x06000736 RID: 1846 RVA: 0x0002F81C File Offset: 0x0002DA1C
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

	// Token: 0x06000737 RID: 1847 RVA: 0x0002F8AC File Offset: 0x0002DAAC
	private void CheckForPiper()
	{
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ThickInkTask.Object[2].IsComplete)
		{
			this.m_Fisher.gameObject.SetActive(true);
			this.m_Fisher.OnDeath += this.HandleFisherOnDeath;
			this.m_Fisher.ThickInkSetActive(true);
			this.m_Fisher.transform.position = this.m_FisherSpawner.transform.position;
			this.m_Fisher.transform.eulerAngles = new Vector3(0f, Random.Range(0f, 360f), 0f);
			this.m_Fisher.UpdateWaypointList(this.m_RoamingList.Waypoints, false);
		}
	}

	// Token: 0x06000738 RID: 1848 RVA: 0x0002F97C File Offset: 0x0002DB7C
	protected override void BeginTask()
	{
		ObjectiveDataVO objectiveDataVO = ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_TASK_THICK_INK", "OBJECTIVES/CH3_OBJECTIVE_TASK_THICK_INK_TIP", 4f, false, 0f);
		objectiveDataVO.AddItemCounter(this.m_ObjectiveSprite, 0);
		GameManager.Instance.ShowObjective(objectiveDataVO);
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ThickInkTask.Status.IsStarted = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x06000739 RID: 1849 RVA: 0x0002FA1F File Offset: 0x0002DC1F
	private void HandleBeginDialogueOnComplete(object sender, EventArgs e)
	{
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_TASK_THICK_INK_START", "", 4f, false, 0f));
		base.EnableWeapon();
	}

	// Token: 0x0600073A RID: 1850 RVA: 0x0002FA50 File Offset: 0x0002DC50
	private void HandleFisherOnDeath(object sender, EventArgs e)
	{
		this.m_Fisher.OnDeath -= this.HandleFisherOnDeath;
		Vector3 position = this.m_Fisher.transform.position;
		Interactable interactable = Object.Instantiate<Interactable>(GameManager.Instance.AssetManager.GetAsset<Interactable>("GamePlay/CH3/CH3ThickInk"));
		interactable.OnInteracted += this.HandleFisherThickInkOnInteracted;
		interactable.transform.position = position;
		interactable.transform.eulerAngles = new Vector3(0f, Random.Range(0f, 360f), 0f);
		this.m_BendyController.SetActive(true);
	}

	// Token: 0x0600073B RID: 1851 RVA: 0x0002FAF0 File Offset: 0x0002DCF0
	private void SpawnSwollenSearcher()
	{
		SwollenSearcherAi swollenSearcherAi = Object.Instantiate<SwollenSearcherAi>(this.m_SwollenSearcherPrefab);
		swollenSearcherAi.gameObject.SetActive(true);
		swollenSearcherAi.OnDeath += this.HandleSwollenSearcherOnDeath;
		swollenSearcherAi.OnHide += this.HandleSwollenSearcherOnHide;
		this.m_SwollenSearchers.Add(swollenSearcherAi);
		this.GetNewLocation(swollenSearcherAi);
	}

	// Token: 0x0600073C RID: 1852 RVA: 0x0002FB4C File Offset: 0x0002DD4C
	private void GetNewLocation(SwollenSearcherAi swollenSearcher)
	{
		CH3ThickInkTaskController.SpawnPoints spawnPoints = null;
		this.m_SpawnPoints.Shuffle<CH3ThickInkTaskController.SpawnPoints>();
		for (int i = 0; i < this.m_SpawnPoints.Count; i++)
		{
			CH3ThickInkTaskController.SpawnPoints spawnPoints2 = this.m_SpawnPoints[i];
			if (!spawnPoints2.isUsed)
			{
				spawnPoints = spawnPoints2;
				spawnPoints2.isUsed = true;
				spawnPoints2.ActiveAi = swollenSearcher;
				swollenSearcher.transform.position = spawnPoints2.SpawnPoint.position;
				swollenSearcher.transform.eulerAngles = new Vector3(0f, Random.Range(0f, 360f), 0f);
				swollenSearcher.Rise(Random.Range(7f, 18f));
			}
		}
		for (int j = 0; j < this.m_SpawnPoints.Count; j++)
		{
			CH3ThickInkTaskController.SpawnPoints spawnPoints3 = this.m_SpawnPoints[j];
			if (!spawnPoints3.Equals(spawnPoints) && spawnPoints3.ActiveAi.Equals(swollenSearcher))
			{
				spawnPoints3.ActiveAi = null;
				spawnPoints3.isUsed = false;
			}
		}
	}

	// Token: 0x0600073D RID: 1853 RVA: 0x0002FC48 File Offset: 0x0002DE48
	private void HandleSwollenSearcherOnHide(object sender, EventArgs e)
	{
		SwollenSearcherAi swollenSearcherAi = (SwollenSearcherAi)sender;
		this.GetNewLocation(swollenSearcherAi);
	}

	// Token: 0x0600073E RID: 1854 RVA: 0x0002FC64 File Offset: 0x0002DE64
	private void HandleSwollenSearcherOnDeath(object sender, EventArgs e)
	{
		SwollenSearcherAi swollenSearcherAi = (SwollenSearcherAi)sender;
		swollenSearcherAi.OnDeath -= this.HandleSwollenSearcherOnDeath;
		this.m_SwollenSearchers.Remove(swollenSearcherAi);
		Vector3 position = swollenSearcherAi.transform.position;
		Interactable interactable = Object.Instantiate<Interactable>(GameManager.Instance.AssetManager.GetAsset<Interactable>("GamePlay/CH3/CH3ThickInk"));
		interactable.OnInteracted += this.HandleThickInkOnInteracted;
		interactable.transform.position = position;
		interactable.transform.eulerAngles = new Vector3(0f, Random.Range(0f, 360f), 0f);
	}

	// Token: 0x0600073F RID: 1855 RVA: 0x0002FD04 File Offset: 0x0002DF04
	private void HandleThickInkOnInteracted(object sender, EventArgs e)
	{
		Interactable interactable = (Interactable)sender;
		interactable.OnInteracted -= this.HandleThickInkOnInteracted;
		interactable.Dispose();
		GameManager.Instance.AudioManager.Play(this.m_ThickInkPickup, AudioObjectType.SOUND_EFFECT, 0, false);
		int num = -1;
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ThickInkTask.Object[0].IsComplete)
		{
			num = 0;
		}
		else if (!GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ThickInkTask.Object[1].IsComplete)
		{
			num = 1;
		}
		this.m_ThickInkCount++;
		GameManager.Instance.CurrentObjective.ItemCounter++;
		if (num > -1)
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ThickInkTask.Object[num].IsComplete = true;
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
			if (this.m_ThickInkCount < 3)
			{
				GameManager.Instance.GameDataManager.Save(false, true);
			}
		}
		this.CheckStatus();
	}

	// Token: 0x06000740 RID: 1856 RVA: 0x0002FE38 File Offset: 0x0002E038
	private void HandleFisherThickInkOnInteracted(object sender, EventArgs e)
	{
		Interactable interactable = (Interactable)sender;
		interactable.OnInteracted -= this.HandleThickInkOnInteracted;
		interactable.Dispose();
		GameManager.Instance.AudioManager.Play(this.m_ThickInkPickup, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_ThickInkCount++;
		GameManager.Instance.CurrentObjective.ItemCounter++;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ThickInkTask.Object[2].IsComplete = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		if (this.m_ThickInkCount < 3)
		{
			GameManager.Instance.GameDataManager.Save(false, true);
		}
		this.CheckStatus();
	}

	// Token: 0x06000741 RID: 1857 RVA: 0x0002FF10 File Offset: 0x0002E110
	private void CheckStatus()
	{
		if (this.m_ThickInkCount == 2)
		{
			this.m_LiftController.GoToRandomFloor();
			return;
		}
		if (this.m_ThickInkCount >= 3)
		{
			for (int i = 0; i < this.m_MissionCompleteClips.Length; i++)
			{
				AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_MissionCompleteClips[i], SubtitleConstants.DIA_CH3_ALICE_THICK_INK_COMPLETE[i], true));
				if (i >= this.m_MissionCompleteClips.Length - 1)
				{
					audioObject.OnComplete += this.HandleMissionCompleteDialogueOnComplete;
				}
			}
			for (int j = 0; j < this.m_SwollenSearchers.Count; j++)
			{
				this.m_SwollenSearchers[j].FinalHide();
			}
			this.m_SwollenSearchers.Clear();
			this.CollectAllThickInk();
		}
	}

	// Token: 0x06000742 RID: 1858 RVA: 0x0002FFC8 File Offset: 0x0002E1C8
	private void CollectAllThickInk()
	{
		this.m_FinalLiftTrigger.SetActive(true);
		this.m_FinalLiftTrigger.OnEnter += this.HandleFinalLiftTriggerOnEnter;
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.ULTIMATE_STOMACHACHE);
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ThickInkTask.Status.IsComplete = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.ActivateDropbox();
	}

	// Token: 0x06000743 RID: 1859 RVA: 0x00030070 File Offset: 0x0002E270
	private void HandleMissionCompleteDialogueOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleMissionCompleteDialogueOnComplete;
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_RETURN_TO_THE_ANGEL", "OBJECTIVES/CH3_OBJECTIVE_TASK_THICK_INK_COMPLETE_TIP", 4f, false, 0f));
	}

	// Token: 0x06000744 RID: 1860 RVA: 0x000300C0 File Offset: 0x0002E2C0
	private void HandleFinalLiftTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_FinalLiftTrigger.OnEnter -= this.HandleFinalLiftTriggerOnEnter;
		for (int i = 0; i < this.m_MissionEndClips.Length; i++)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_MissionEndClips[i], SubtitleConstants.DIALOGUE_CH3_ALICE_TASK_THICK_INK_LIFT[i], true));
		}
	}

	// Token: 0x06000745 RID: 1861 RVA: 0x00030118 File Offset: 0x0002E318
	protected override void OnDisposed()
	{
		if (this.m_FinalLiftTrigger != null)
		{
			this.m_FinalLiftTrigger.Dispose();
		}
		if (this.m_SwollenSearchers != null)
		{
			this.m_SwollenSearchers.Clear();
			this.m_SwollenSearchers = null;
		}
		this.m_ThickInkPickup = null;
		this.m_Fisher = null;
		this.m_SwollenSearcherPrefab = null;
		this.m_MissionEndClips = null;
		this.m_BeginTaskClips = null;
		this.m_MissionCompleteClips = null;
		this.m_ObjectiveSprite = null;
		base.OnDisposed();
	}

	// Token: 0x0400066C RID: 1644
	private const int THICK_INK_MAX = 3;

	// Token: 0x0400066D RID: 1645
	private const int THICK_INK_ACTIVE = 2;

	// Token: 0x0400066E RID: 1646
	[Header("<Controllers>")]
	[SerializeField]
	private CH3LiftController m_LiftController;

	// Token: 0x0400066F RID: 1647
	[Header("Spawner")]
	[SerializeField]
	private SpecialSpawnerNode m_FisherSpawner;

	// Token: 0x04000670 RID: 1648
	[SerializeField]
	private WaypointList m_RoamingList;

	// Token: 0x04000671 RID: 1649
	[Header("Swollen Searchers")]
	[SerializeField]
	private List<Transform> m_SpawnPositions;

	// Token: 0x04000672 RID: 1650
	[Header("Triggers")]
	[SerializeField]
	private EventTrigger m_FinalLiftTrigger;

	// Token: 0x04000673 RID: 1651
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x04000674 RID: 1652
	private FisherAi m_Fisher;

	// Token: 0x04000675 RID: 1653
	private SwollenSearcherAi m_SwollenSearcherPrefab;

	// Token: 0x04000676 RID: 1654
	private AudioClip[] m_MissionEndClips;

	// Token: 0x04000677 RID: 1655
	private AudioClip[] m_BeginTaskClips;

	// Token: 0x04000678 RID: 1656
	private AudioClip[] m_MissionCompleteClips;

	// Token: 0x04000679 RID: 1657
	private AudioClip m_ThickInkPickup;

	// Token: 0x0400067A RID: 1658
	private List<CH3ThickInkTaskController.SpawnPoints> m_SpawnPoints = new List<CH3ThickInkTaskController.SpawnPoints>();

	// Token: 0x0400067B RID: 1659
	private List<SwollenSearcherAi> m_SwollenSearchers = new List<SwollenSearcherAi>();

	// Token: 0x0400067C RID: 1660
	private Sprite m_ObjectiveSprite;

	// Token: 0x0400067D RID: 1661
	private int m_ThickInkCount;

	// Token: 0x02000537 RID: 1335
	private class SpawnPoints
	{
		// Token: 0x04002137 RID: 8503
		public Transform SpawnPoint;

		// Token: 0x04002138 RID: 8504
		public SwollenSearcherAi ActiveAi;

		// Token: 0x04002139 RID: 8505
		public bool isUsed;
	}
}
