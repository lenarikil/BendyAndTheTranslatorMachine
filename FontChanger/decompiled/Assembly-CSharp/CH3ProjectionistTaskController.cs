using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x02000098 RID: 152
public class CH3ProjectionistTaskController : CH3BaseTaskController
{
	// Token: 0x06000708 RID: 1800 RVA: 0x0002DD74 File Offset: 0x0002BF74
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ObjectiveSprite = GameManager.Instance.AssetManager.GetAsset<Sprite>("UI/ObjectiveIcons/heart_icon");
		this.m_MissionStartDialogue = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Alice/TaskProjectionist/");
		this.m_AliceDialogue01 = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Alice/ch3_alice_44_shhthereheistheprojectionist");
		this.m_AliceDialogue02 = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Alice/ch3_alice_45_besuretostayoutofhislight");
		this.m_AliceTommyGunFakeClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Alice/ch3_alice_43_projectionistmissionintroE");
		this.m_MissionEndClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Alice/ch3_alice_44_projectionistmissionendA");
		this.m_HeartClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_thickinkpickup");
		this.m_ValveTurnClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Valve_Turn_01");
		this.m_ProjectionistScreamClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_projectionist_scream");
		this.m_ProjectionistMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH3/MUS_CH3_reelfearloop");
		this.m_WeaponStationController.OnOpenComplete += this.HandleOnWeaponStationOpen;
		this.m_WeaponFake = this.m_WeaponStationController.WeaponStation.m_TommyGunFake;
		if (this.m_WeaponFake)
		{
			this.m_WeaponFake.gameObject.SetActive(false);
		}
		base.SetWeapon(this.m_WeaponStationController.WeaponStation.m_TommyGun);
		this.m_ProjectionistTrigger.SetActive(false);
		this.m_LightenTrigger.SetActive(false);
		this.m_SlownessTrigger.SetActive(false);
		this.m_HenryValve.SetActive(false);
		for (int i = 0; i < this.m_DarkenTriggers.Count; i++)
		{
			this.m_DarkenTriggers[i].SetActive(false);
		}
		this.m_FirstHeart.SetActive(false);
		for (int j = 0; j < this.m_Hearts.Count; j++)
		{
			this.m_Hearts[j].SetActive(false);
		}
		this.m_Hearts.Shuffle<Interactable>();
		for (int k = 0; k < this.m_Hearts.Count; k++)
		{
			if (k < 4)
			{
				this.m_ActiveHearts.Add(this.m_Hearts[k]);
			}
			else
			{
				this.m_Hearts[k].gameObject.SetActive(false);
			}
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.IsHenryUnlocked)
		{
			this.m_HenryAudioBlocker.SetActive(false);
		}
	}

	// Token: 0x06000709 RID: 1801 RVA: 0x0002DFC8 File Offset: 0x0002C1C8
	public override void Activate()
	{
		base.Activate();
		this.m_ServiceController.Activate();
		this.m_MeatlyController.Activate();
		this.m_LiftController.UnlockBasement();
		this.m_CanHaveTommyGun = this.CheckTommyGun();
		this.m_Weapon.gameObject.SetActive(this.m_CanHaveTommyGun);
		this.m_WeaponFake.gameObject.SetActive(!this.m_CanHaveTommyGun);
		this.m_SlownessTrigger.SetActive(true);
		this.m_SlownessTrigger.OnEnter += this.HandleSlownessTriggerOnEnter;
		this.m_SlownessTrigger.OnExit += this.HandleSlownessTriggerOnExit;
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.AliceTasksObjective.IsStarted)
		{
			this.GoToNextController();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeartTask.Status.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeartTask.Status.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x0600070A RID: 1802 RVA: 0x0002E0F8 File Offset: 0x0002C2F8
	private void GoToNextController()
	{
		for (int i = 0; i < this.m_ActiveHearts.Count; i++)
		{
			Interactable interactable = this.m_ActiveHearts[i];
			if (interactable)
			{
				interactable.Dispose();
			}
		}
		if (this.m_Weapon)
		{
			this.m_Weapon.Dispose();
		}
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH3Data.IsProjectionistKilled)
		{
			this.ActivateProjectionist();
		}
		base.SendOnComplete();
	}

	// Token: 0x0600070B RID: 1803 RVA: 0x0002E178 File Offset: 0x0002C378
	private void InternalActivate()
	{
		this.m_WeaponStationController.Block();
		for (int i = 0; i < this.m_MissionStartDialogue.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_MissionStartDialogue[i], SubtitleConstants.DIA_CH3_ALICE_PROJECTIONIST_START[i], true));
			if (i >= this.m_MissionStartDialogue.Length - 1)
			{
				audioObject.OnComplete += this.HandleMissionStartDialogueOnComplete;
			}
		}
		this.m_Weapon.Interaction.SetActive(false);
		this.m_HenryValve.SetActive(true);
		this.m_HenryValve.OnInteracted += this.HandleHenryLeverOnInteracted;
	}

	// Token: 0x0600070C RID: 1804 RVA: 0x0002E218 File Offset: 0x0002C418
	private void ForceStart()
	{
		this.m_LiftController.GoToFloor(GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor, false, false);
		DOTween.Sequence().InsertCallback(0.1f, delegate
		{
			this.m_LiftController.ForceCloseLift();
		});
		this.UpdateObjective();
		if (this.m_CanHaveTommyGun)
		{
			this.GetWeapon();
		}
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH3Data.IsHenryUnlocked)
		{
			this.m_HenryValve.SetActive(true);
			this.m_HenryValve.OnInteracted += this.HandleHenryLeverOnInteracted;
		}
		this.EnableTask();
	}

	// Token: 0x0600070D RID: 1805 RVA: 0x0002E2C0 File Offset: 0x0002C4C0
	private void ForceComplete()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_RETURN_TO_THE_ANGEL", "OBJECTIVES/CH3_OBJECTIVE_TASK_PROJECTIONIST_COMPLETE_TIP", 0f, false, 0f));
		this.m_LiftController.GoToFloor(GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor, false, false);
		DOTween.Sequence().InsertCallback(0.1f, delegate
		{
			this.m_LiftController.ForceCloseLift();
		});
		this.m_BendyController.SetActive(true);
		if (this.m_CanHaveTommyGun)
		{
			this.GetWeapon();
		}
		for (int i = 0; i < this.m_ActiveHearts.Count; i++)
		{
			Interactable interactable = this.m_ActiveHearts[i];
			if (interactable)
			{
				interactable.Dispose();
			}
		}
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH3Data.IsProjectionistKilled)
		{
			this.ActivateProjectionist();
		}
		base.ActivateDropbox();
	}

	// Token: 0x0600070E RID: 1806 RVA: 0x0002E3AC File Offset: 0x0002C5AC
	private void UpdateObjective()
	{
		ObjectiveDataVO objectiveDataVO = ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_TASK_PROJECTIONIST", "OBJECTIVES/CH3_OBJECTIVE_TASK_PROJECTIONIST_TIP", 0f, false, 0f);
		for (int i = 0; i < GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeartTask.Object.Length; i++)
		{
			if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeartTask.Object[i].IsComplete)
			{
				this.m_HeartCount++;
			}
		}
		objectiveDataVO.AddItemCounter(this.m_ObjectiveSprite, this.m_HeartCount);
		GameManager.Instance.UpdateObjective(objectiveDataVO);
	}

	// Token: 0x0600070F RID: 1807 RVA: 0x0002E458 File Offset: 0x0002C658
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

	// Token: 0x06000710 RID: 1808 RVA: 0x0002E4E8 File Offset: 0x0002C6E8
	protected override void BeginTask()
	{
		ObjectiveDataVO objectiveDataVO = ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_TASK_PROJECTIONIST", "OBJECTIVES/CH3_OBJECTIVE_TASK_PROJECTIONIST_TIP", 4f, false, 0f);
		objectiveDataVO.AddItemCounter(this.m_ObjectiveSprite, this.m_HeartCount);
		GameManager.Instance.ShowObjective(objectiveDataVO);
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeartTask.Status.IsStarted = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x06000711 RID: 1809 RVA: 0x0002E590 File Offset: 0x0002C790
	private void HandleMissionStartDialogueOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleMissionStartDialogueOnComplete;
		ObjectiveDataVO objectiveDataVO = ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_TASK_PROJECTIONIST_START", string.Empty, 4f, false, 0f);
		GameManager.Instance.ShowObjective(objectiveDataVO);
		if (this.m_CanHaveTommyGun)
		{
			this.m_WeaponStationController.OnOpenComplete += this.HandleWeaponStationOnOpenComplete;
		}
		else
		{
			this.m_WeaponFake.SetActive(true);
			this.m_WeaponFake.OnInteracted += this.HandleGunOnInteracted;
		}
		this.m_WeaponStationController.Open();
	}

	// Token: 0x06000712 RID: 1810 RVA: 0x0002E630 File Offset: 0x0002C830
	private void HandleWeaponStationOnOpenComplete(object sender, EventArgs e)
	{
		this.m_WeaponStationController.OnOpenComplete -= this.HandleWeaponStationOnOpenComplete;
		this.m_Weapon.Interaction.OnInteracted += this.HandleGunOnInteracted;
		this.m_Weapon.Interaction.SetActive(true);
	}

	// Token: 0x06000713 RID: 1811 RVA: 0x0002E684 File Offset: 0x0002C884
	private bool CheckTommyGun()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ChoseDevilsPath && !GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HasDied && GameManager.Instance.GameData.CurrentSaveFile.CH3Data.Toy == 3)
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HasTommyGun = true;
			return true;
		}
		return false;
	}

	// Token: 0x06000714 RID: 1812 RVA: 0x0002E700 File Offset: 0x0002C900
	private void HandleOnWeaponStationOpen(object sender, EventArgs e)
	{
		if (this.m_CanHaveTommyGun)
		{
			this.m_Weapon.Interaction.SetActive(true);
		}
	}

	// Token: 0x06000715 RID: 1813 RVA: 0x0002E71B File Offset: 0x0002C91B
	private void HandleSlownessTriggerOnEnter(object sender, EventArgs e)
	{
		GameManager.Instance.Player.SetJump(false);
		GameManager.Instance.Player.SetRun(false);
	}

	// Token: 0x06000716 RID: 1814 RVA: 0x0002E73D File Offset: 0x0002C93D
	private void HandleSlownessTriggerOnExit(object sender, EventArgs e)
	{
		GameManager.Instance.Player.SetJump(true);
		GameManager.Instance.Player.SetRun(true);
	}

	// Token: 0x06000717 RID: 1815 RVA: 0x0002E760 File Offset: 0x0002C960
	private void HandleHenryLeverOnInteracted(object sender, EventArgs e)
	{
		this.m_HenryValve.OnInteracted -= this.HandleHenryLeverOnInteracted;
		GameManager.Instance.AudioManager.Play(this.m_ValveTurnClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_HenryValve.transform.DOLocalRotate(new Vector3(0f, 0f, 180f), 2f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad).OnComplete(delegate
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data.IsHenryUnlocked = true;
			GameManager.Instance.GameDataManager.Save(false, true);
			S13AudioManager.Instance.InvokeEvent("evt_ch3_secret_flood_empty", 0f);
			this.m_HenryAudioBlocker.SetActive(false);
		});
	}

	// Token: 0x06000718 RID: 1816 RVA: 0x0002E7E0 File Offset: 0x0002C9E0
	private void HandleGunOnInteracted(object sender, EventArgs e)
	{
		(sender as Interactable).OnInteracted -= this.HandleGunOnInteracted;
		if (!this.m_CanHaveTommyGun)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AliceTommyGunFakeClip, "DIACH3/DIA_CH3_ALICE_22", false));
		}
		else
		{
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.BLAZING_METAL);
		}
		ObjectiveDataVO objectiveDataVO = ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_TASK_PROJECTIONIST", "OBJECTIVES/CH3_OBJECTIVE_TASK_PROJECTIONIST_TIP", 4f, false, 0f);
		objectiveDataVO.AddItemCounter(this.m_ObjectiveSprite, 0);
		GameManager.Instance.ShowObjective(objectiveDataVO);
		this.m_WeaponStationController.Unblock();
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeartTask.Status.IsStarted = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		GameManager.Instance.GameDataManager.Save(false, true);
		this.EnableTask();
	}

	// Token: 0x06000719 RID: 1817 RVA: 0x0002E8E4 File Offset: 0x0002CAE4
	private void EnableTask()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeartTask.Object[4].IsComplete)
		{
			if (this.m_FirstHeart)
			{
				this.m_FirstHeart.Dispose();
			}
		}
		else if (this.m_FirstHeart)
		{
			this.m_FirstHeart.SetActive(true);
			this.m_FirstHeart.OnInteracted += this.HandleFirstHeartOnInteracted;
		}
		for (int i = 0; i < this.m_ActiveHearts.Count; i++)
		{
			Interactable interactable = this.m_ActiveHearts[i];
			if (interactable)
			{
				if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeartTask.Object[i].ID == i && GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeartTask.Object[i].IsComplete)
				{
					interactable.Dispose();
				}
				else
				{
					interactable.SetActive(true);
					interactable.OnInteracted += this.HandleHeartOnInteracted;
				}
			}
		}
		this.m_LightenTrigger.SetActive(true);
		this.m_LightenTrigger.OnEnter += this.HandleRegularLightOnEnter;
		for (int j = 0; j < this.m_DarkenTriggers.Count; j++)
		{
			this.m_DarkenTriggers[j].SetActive(true);
			this.m_DarkenTriggers[j].OnEnter += this.HandleDarknessOnEnter;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeartTask.Object[4].IsComplete && this.m_HeartCount == 1)
		{
			this.m_ProjectionistTrigger.SetActive(true);
			this.m_ProjectionistTrigger.OnEnter += this.HandleProjectionistTriggerOnEnter;
		}
		if (this.m_HeartCount > 0)
		{
			this.m_WeaponStationController.Close();
			if (!GameManager.Instance.GameData.CurrentSaveFile.CH3Data.IsProjectionistKilled)
			{
				this.ActivateProjectionist();
				return;
			}
		}
		else
		{
			this.m_ProjectionistTrigger.SetActive(true);
			this.m_ProjectionistTrigger.OnEnter += this.HandleProjectionistTriggerOnEnter;
		}
	}

	// Token: 0x0600071A RID: 1818 RVA: 0x0002EB18 File Offset: 0x0002CD18
	private void HandleProjectionistTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_ProjectionistTrigger.OnEnter -= this.HandleProjectionistTriggerOnEnter;
		this.m_WeaponStationController.Close();
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AliceDialogue01, "DIACH3/DIA_CH3_ALICE_23", true));
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AliceDialogue02, "DIACH3/DIA_CH3_ALICE_24", true));
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH3Data.IsProjectionistKilled)
		{
			this.ActivateProjectionist();
		}
	}

	// Token: 0x0600071B RID: 1819 RVA: 0x0002EBA0 File Offset: 0x0002CDA0
	private void ActivateProjectionist()
	{
		this.m_Projectionist.OnDeath += this.HandleProjectionistOnDeath;
		this.m_Projectionist.OnSpotted += this.HandlePlayerOnSpotted;
		this.m_Projectionist.gameObject.SetActive(true);
		this.m_Projectionist.OnWaypointComplete += this.HandleProjectionistWaypointComplete;
		this.m_Projectionist.UpdateWaypointList(this.m_StartWatpointList.Waypoints, true);
	}

	// Token: 0x0600071C RID: 1820 RVA: 0x0002EC1C File Offset: 0x0002CE1C
	private void HandlePlayerOnSpotted(object sender, EventArgs e)
	{
		this.m_Projectionist.OnSpotted -= this.HandlePlayerOnSpotted;
		if (this.m_MusicObject == null)
		{
			this.m_MusicObject = GameManager.Instance.AudioManager.Play(this.m_ProjectionistMusic, AudioObjectType.MUSIC, -1, false);
		}
		else
		{
			this.m_MusicObject.AudioSource.DOKill(false);
			this.m_MusicObject.AudioSource.volume = GameManager.Instance.PlayerSettings.MusicVolume;
		}
		this.m_Projectionist.OnRetreat += this.HandleProjectionistOnRetreat;
	}

	// Token: 0x0600071D RID: 1821 RVA: 0x0002ECB8 File Offset: 0x0002CEB8
	private void HandleProjectionistOnDeath(object sender, EventArgs e)
	{
		this.m_Projectionist.OnDeath -= this.HandleProjectionistOnDeath;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.IsProjectionistKilled = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		if (this.m_MusicObject != null)
		{
			this.m_MusicObject.AudioSource.DOFade(0f, 2f).OnComplete(delegate
			{
				this.m_MusicObject.Clear();
				this.m_MusicObject = null;
			});
		}
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.NORMANS_FATE);
	}

	// Token: 0x0600071E RID: 1822 RVA: 0x0002ED54 File Offset: 0x0002CF54
	private void HandleProjectionistOnRetreat(object sender, EventArgs e)
	{
		this.m_Projectionist.OnRetreat -= this.HandleProjectionistOnRetreat;
		if (this.m_MusicObject != null)
		{
			this.m_MusicObject.AudioSource.DOFade(0f, 2f).OnComplete(delegate
			{
				this.m_MusicObject.Clear();
				this.m_MusicObject = null;
			});
		}
		this.m_Projectionist.OnSpotted += this.HandlePlayerOnSpotted;
	}

	// Token: 0x0600071F RID: 1823 RVA: 0x0002EDCC File Offset: 0x0002CFCC
	private void HandleProjectionistWaypointComplete(object sender, EventArgs e)
	{
		this.m_Projectionist.OnWaypointComplete -= this.HandleProjectionistWaypointComplete;
		this.m_Projectionist.OnWaypointComplete += this.HandleProjectionistWaypointComplete;
		this.m_Projectionist.UpdateWaypointList(this.m_WaypointLists[Random.Range(0, this.m_WaypointLists.Count)].Waypoints, true);
	}

	// Token: 0x06000720 RID: 1824 RVA: 0x0002EE34 File Offset: 0x0002D034
	private void HandleFirstHeartOnInteracted(object sender, EventArgs e)
	{
		Interactable interactable = (Interactable)sender;
		interactable.OnInteracted -= this.HandleHeartOnInteracted;
		interactable.Dispose();
		if (this.m_HeartCount == 0)
		{
			GameManager.Instance.AudioManager.PlayAtPosition(this.m_ProjectionistScreamClip, GameManager.Instance.Player.transform.position - GameManager.Instance.Player.transform.forward * 10f, AudioObjectType.SOUND_EFFECT, 0, false, null);
		}
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeartTask.Object[4].IsComplete = true;
		this.OnHeartCollected();
	}

	// Token: 0x06000721 RID: 1825 RVA: 0x0002EEE4 File Offset: 0x0002D0E4
	private void HandleHeartOnInteracted(object sender, EventArgs e)
	{
		Interactable interactable = (Interactable)sender;
		interactable.OnInteracted -= this.HandleHeartOnInteracted;
		interactable.Dispose();
		if (this.m_Projectionist.CurrentThought != AiThought.Die)
		{
			this.m_Projectionist.SetVectorPoint(interactable.gameObject.transform.position);
			this.m_Projectionist.SetUseRunForWaypoints(true);
			this.m_Projectionist.SetThought(AiThought.MoveToPoint);
		}
		this.OnHeartCollected();
	}

	// Token: 0x06000722 RID: 1826 RVA: 0x0002EF58 File Offset: 0x0002D158
	private void OnHeartCollected()
	{
		GameManager.Instance.AudioManager.Play(this.m_HeartClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_HeartCount++;
		GameManager.Instance.CurrentObjective.ItemCounter++;
		if (this.m_HeartCount - 1 != 4)
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeartTask.Object[this.m_HeartCount - 1].IsComplete = true;
		}
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		if (this.m_HeartCount > 1 && this.m_HeartCount < 5)
		{
			GameManager.Instance.GameDataManager.Save(false, true);
		}
		this.CheckStatus();
	}

	// Token: 0x06000723 RID: 1827 RVA: 0x0002F030 File Offset: 0x0002D230
	private void CheckStatus()
	{
		if (this.m_HeartCount >= 5)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_MissionEndClip, "DIACH3/DIA_CH3_ALICE_25", false)).OnComplete += this.HandleMissionEndDialogueOnComplete;
			for (int i = 0; i < this.m_ActiveHearts.Count; i++)
			{
				if (this.m_ActiveHearts[i])
				{
					this.m_ActiveHearts[i].Dispose();
				}
			}
			this.m_ActiveHearts.Clear();
			this.CollectAllHearts();
		}
	}

	// Token: 0x06000724 RID: 1828 RVA: 0x0002F0C0 File Offset: 0x0002D2C0
	private void CollectAllHearts()
	{
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.DARKER_PLACES);
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeartTask.Status.IsComplete = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.ActivateDropbox();
	}

	// Token: 0x06000725 RID: 1829 RVA: 0x0002F142 File Offset: 0x0002D342
	private void HandleMissionEndDialogueOnComplete(object sender, EventArgs e)
	{
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_RETURN_TO_THE_ANGEL", "OBJECTIVES/CH3_OBJECTIVE_TASK_PROJECTIONIST_COMPLETE_TIP", 4f, false, 0f));
		base.ActivateDropbox();
	}

	// Token: 0x06000726 RID: 1830 RVA: 0x0002F173 File Offset: 0x0002D373
	private void HandleDarknessOnEnter(object sender, EventArgs e)
	{
		DOTweenUtil.DOAmbientLightColor(0.75f, 0.75f, null);
	}

	// Token: 0x06000727 RID: 1831 RVA: 0x0002F186 File Offset: 0x0002D386
	private void HandleRegularLightOnEnter(object sender, EventArgs e)
	{
		DOTweenUtil.DOAmbientLightColor(1f, 0.75f, null);
	}

	// Token: 0x06000728 RID: 1832 RVA: 0x0002F19C File Offset: 0x0002D39C
	protected override void OnDisposed()
	{
		if (this.m_MusicObject != null)
		{
			this.m_MusicObject.Clear();
			this.m_MusicObject = null;
		}
		if (this.m_ActiveHearts != null)
		{
			this.m_ActiveHearts.Clear();
			this.m_ActiveHearts = null;
		}
		this.m_WeaponFake = null;
		this.m_MissionStartDialogue = null;
		this.m_AliceDialogue01 = null;
		this.m_AliceDialogue02 = null;
		this.m_AliceTommyGunFakeClip = null;
		this.m_MissionEndClip = null;
		this.m_HeartClip = null;
		this.m_ValveTurnClip = null;
		this.m_ProjectionistScreamClip = null;
		this.m_ProjectionistMusic = null;
		this.m_MusicObject = null;
		this.m_ObjectiveSprite = null;
		base.OnDisposed();
	}

	// Token: 0x0400064E RID: 1614
	private const int HEART_MAX = 5;

	// Token: 0x0400064F RID: 1615
	[Header("<Controllers>")]
	[SerializeField]
	private MeatlyController m_MeatlyController;

	// Token: 0x04000650 RID: 1616
	[SerializeField]
	private CH3LiftController m_LiftController;

	// Token: 0x04000651 RID: 1617
	[SerializeField]
	private CH3ServiceController m_ServiceController;

	// Token: 0x04000652 RID: 1618
	[Header("Hearts")]
	[SerializeField]
	private Interactable m_FirstHeart;

	// Token: 0x04000653 RID: 1619
	[SerializeField]
	private List<Interactable> m_Hearts;

	// Token: 0x04000654 RID: 1620
	[Header("Projectionist")]
	[SerializeField]
	private WaypointList m_StartWatpointList;

	// Token: 0x04000655 RID: 1621
	[SerializeField]
	private List<WaypointList> m_WaypointLists;

	// Token: 0x04000656 RID: 1622
	[SerializeField]
	private ProjectionistAi m_Projectionist;

	// Token: 0x04000657 RID: 1623
	[SerializeField]
	private EventTrigger m_ProjectionistTrigger;

	// Token: 0x04000658 RID: 1624
	[SerializeField]
	private EventTrigger m_LightenTrigger;

	// Token: 0x04000659 RID: 1625
	[SerializeField]
	private List<EventTrigger> m_DarkenTriggers;

	// Token: 0x0400065A RID: 1626
	[SerializeField]
	private EventTrigger m_SlownessTrigger;

	// Token: 0x0400065B RID: 1627
	[Header("Henry Audio")]
	[SerializeField]
	private Interactable m_HenryValve;

	// Token: 0x0400065C RID: 1628
	[SerializeField]
	private GameObject m_HenryAudioBlocker;

	// Token: 0x0400065D RID: 1629
	private List<Interactable> m_ActiveHearts = new List<Interactable>();

	// Token: 0x0400065E RID: 1630
	private CH3MeltingTommyGun m_WeaponFake;

	// Token: 0x0400065F RID: 1631
	private AudioClip[] m_MissionStartDialogue;

	// Token: 0x04000660 RID: 1632
	private AudioClip m_AliceDialogue01;

	// Token: 0x04000661 RID: 1633
	private AudioClip m_AliceDialogue02;

	// Token: 0x04000662 RID: 1634
	private AudioClip m_AliceTommyGunFakeClip;

	// Token: 0x04000663 RID: 1635
	private AudioClip m_MissionEndClip;

	// Token: 0x04000664 RID: 1636
	private AudioClip m_HeartClip;

	// Token: 0x04000665 RID: 1637
	private AudioClip m_ValveTurnClip;

	// Token: 0x04000666 RID: 1638
	private AudioClip m_ProjectionistScreamClip;

	// Token: 0x04000667 RID: 1639
	private AudioClip m_ProjectionistMusic;

	// Token: 0x04000668 RID: 1640
	private AudioObject m_MusicObject;

	// Token: 0x04000669 RID: 1641
	private Sprite m_ObjectiveSprite;

	// Token: 0x0400066A RID: 1642
	private int m_HeartCount;

	// Token: 0x0400066B RID: 1643
	private bool m_CanHaveTommyGun = true;
}
