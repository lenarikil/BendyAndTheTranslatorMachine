using System;
using System.Collections;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000094 RID: 148
public class CH3ButcherGangTaskController : CH3BaseTaskController
{
	// Token: 0x060006AA RID: 1706 RVA: 0x0002AB50 File Offset: 0x00028D50
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_BeginTaskClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Alice/TaskButcherGangStart/");
		this.m_MusicSlow = GameManager.Instance.GetAudioClip("Audio/MUS/CH3/MUS_CH3_theoldgangslow");
		this.m_MusicFast = GameManager.Instance.GetAudioClip("Audio/MUS/CH3/MUS_CH3_theoldgangfaster");
		this.m_MusicEnd = GameManager.Instance.GetAudioClip("Audio/MUS/CH3/MUS_CH3_theoldgangending");
		this.m_ButcherGangBreakInClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_theyrebreakingin");
		this.m_ReturnClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Alice/ch3_alice_spawnreturn");
		this.m_AliceMissionEndClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Alice/ch3_alice_68_enemymissionendA");
		foreach (object obj in this.m_SearcherSpawnerParent)
		{
			Transform transform = (Transform)obj;
			CH3ButcherGangTaskController.SpawnPoint spawnPoint = new CH3ButcherGangTaskController.SpawnPoint();
			spawnPoint.Spawner = transform;
			this.m_SearcherSpawners.Add(spawnPoint);
		}
		this.m_EndMissionEventTrigger.SetActive(false);
	}

	// Token: 0x060006AB RID: 1707 RVA: 0x0002AC60 File Offset: 0x00028E60
	public override void Activate()
	{
		base.Activate();
		this.m_AccountingDoor.Activate();
		this.m_AccountingDoor.ActivateAxe();
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeartTask.Status.IsStarted)
		{
			this.GoToNextController();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ButcherGangTask.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x060006AC RID: 1708 RVA: 0x0002ACE2 File Offset: 0x00028EE2
	private void GoToNextController()
	{
		base.SendOnComplete();
	}

	// Token: 0x060006AD RID: 1709 RVA: 0x0002ACEC File Offset: 0x00028EEC
	private void InternalActivate()
	{
		this.m_StairwellController.CloseAllFloors();
		this.m_LiftController.DisableLift();
		this.m_BendyController.SetActive(false);
		this.m_SearcherController.SetActive(false);
		this.m_GangsterController.SetActive(false);
		this.ActivateSearchers();
		for (int i = 0; i < this.m_BeginTaskClips.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_BeginTaskClips[i], SubtitleConstants.DIA_CH3_ALICE_TASK_BUTCHER_GANG_START[i], true));
			if (i == 1)
			{
				audioObject.OnComplete += this.HandleBeginDialogueMiddleOnComplete;
			}
			else if (i >= this.m_BeginTaskClips.Length - 1)
			{
				audioObject.OnComplete += this.HandleBeginDialogueOnComplete;
			}
		}
		this.m_MusicAudio = GameManager.Instance.AudioManager.Play(this.m_MusicSlow, AudioObjectType.MUSIC, -1, false);
		this.m_MusicAudio.AudioSource.volume = 0f;
		this.m_MusicAudio.AudioSource.DOFade(1f, 30f);
		GameManager.Instance.CurrentChapter.DeathController.OnSpawned += this.HandlePlayerOnSpawned;
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ButcherGangTask.IsStarted)
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ButcherGangTask.IsStarted = true;
			GameManager.Instance.GameDataManager.Save(false, true);
		}
	}

	// Token: 0x060006AE RID: 1710 RVA: 0x0002AE64 File Offset: 0x00029064
	private void ForceComplete()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_RETURN_TO_THE_ANGEL", string.Empty, 0f, false, 0f));
		this.m_BendyController.SetActive(true);
		this.m_SearcherController.SetActive(true);
		this.m_GangsterController.SetActive(true);
		this.m_StairwellController.OpenAllFloors();
		this.m_LiftController.EnableLift();
		this.m_EndMissionEventTrigger.OnEnter += this.HandleEndMissionEventTriggerOnEnter;
		this.m_EndMissionEventTrigger.SetActive(true);
	}

	// Token: 0x060006AF RID: 1711 RVA: 0x0002AEF8 File Offset: 0x000290F8
	private void HandleEndMissionEventTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_EndMissionEventTrigger.OnEnter -= this.HandleEndMissionEventTriggerOnEnter;
		if (GameManager.Instance.Player.InactiveWeapon)
		{
			Object.Destroy(GameManager.Instance.Player.InactiveWeapon);
			GameManager.Instance.Player.InactiveWeapon = null;
		}
		base.SendOnComplete();
	}

	// Token: 0x060006B0 RID: 1712 RVA: 0x0002AF5C File Offset: 0x0002915C
	private void HandleBeginDialogueMiddleOnComplete(object sender, EventArgs e)
	{
		this.m_ButchGangAudio = GameManager.Instance.AudioManager.Play(this.m_ButcherGangBreakInClip, AudioObjectType.SOUND_EFFECT, -1, false);
	}

	// Token: 0x060006B1 RID: 1713 RVA: 0x0002AF7C File Offset: 0x0002917C
	private void HandleBeginDialogueOnComplete(object sender, EventArgs e)
	{
		this.ActivateButcherGang();
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_TASK_KILL_START", "OBJECTIVES/CH3_OBJECTIVE_TASK_KILL_START_TIP", 4f, false, 0f));
	}

	// Token: 0x060006B2 RID: 1714 RVA: 0x0002AFB0 File Offset: 0x000291B0
	private void ActivateSearchers()
	{
		for (int i = 0; i < this.m_SearcherSpawners.Count; i++)
		{
			CH3ButcherGangTaskController.SpawnPoint spawnPoint = this.m_SearcherSpawners[i];
			spawnPoint.Ai = null;
			spawnPoint.isInUse = false;
		}
		base.StartCoroutine(this.SpawnSearchers(7, null));
	}

	// Token: 0x060006B3 RID: 1715 RVA: 0x0002AFFB File Offset: 0x000291FB
	private IEnumerator SpawnSearchers(int count, CH3ButcherGangTaskController.SpawnPoint ignoreSpawner = null)
	{
		if (base.IsDisposed)
		{
			yield break;
		}
		int num;
		for (int i = 0; i < count; i = num + 1)
		{
			yield return new WaitForSeconds(1f);
			yield return new WaitForEndOfFrame();
			if (base.IsDisposed || this.m_Searchers == null)
			{
				yield return null;
			}
			BaseAiController baseAiController = GameManager.Instance.AssetManager.CreateAsset<BaseAiController>("GamePlay/Characters/Ai_Searcher");
			this.m_SearcherSpawners.Shuffle<CH3ButcherGangTaskController.SpawnPoint>();
			for (int j = 0; j < this.m_SearcherSpawners.Count; j++)
			{
				CH3ButcherGangTaskController.SpawnPoint spawnPoint = this.m_SearcherSpawners[j];
				if (!spawnPoint.isInUse && !spawnPoint.Equals(ignoreSpawner))
				{
					spawnPoint.Ai = baseAiController;
					spawnPoint.isInUse = true;
					baseAiController.transform.position = spawnPoint.Spawner.position;
					baseAiController.OnRespawn += this.HandleSearcherOnRespawn;
					break;
				}
			}
			this.m_Searchers.Add(baseAiController);
			num = i;
		}
		yield break;
	}

	// Token: 0x060006B4 RID: 1716 RVA: 0x0002B018 File Offset: 0x00029218
	private void HandleSearcherOnRespawn(object sender, EventArgs e)
	{
		BaseAiController baseAiController = (BaseAiController)sender;
		baseAiController.OnRespawn -= this.HandleSearcherOnRespawn;
		if (this.m_IsCompleted)
		{
			return;
		}
		if (this.m_Searchers.Contains(baseAiController))
		{
			this.m_Searchers.Remove(baseAiController);
		}
		this.m_SearcherSpawners.Shuffle<CH3ButcherGangTaskController.SpawnPoint>();
		foreach (CH3ButcherGangTaskController.SpawnPoint spawnPoint in this.m_SearcherSpawners)
		{
			if (spawnPoint.Ai != null && spawnPoint.Ai.Equals(baseAiController))
			{
				spawnPoint.Ai = null;
				spawnPoint.isInUse = false;
				base.StartCoroutine(this.SpawnSearchers(1, spawnPoint));
				break;
			}
		}
	}

	// Token: 0x060006B5 RID: 1717 RVA: 0x0002B0E8 File Offset: 0x000292E8
	private void ActivateButcherGang()
	{
		for (int i = 0; i < this.m_Gangsters.Count; i++)
		{
			ButcherGangAi butcherGangAi = this.m_Gangsters[i];
			if (butcherGangAi)
			{
				butcherGangAi.Dispose();
			}
		}
		this.m_Gangsters.Clear();
		base.StartCoroutine(this.SpawnButcherGang("GamePlay/Characters/Ai_Striker", this.m_GangsterSpawners[0], 0f));
		base.StartCoroutine(this.SpawnButcherGang("GamePlay/Characters/Ai_Piper", this.m_GangsterSpawners[1], 4f));
		base.StartCoroutine(this.SpawnButcherGang("GamePlay/Characters/Ai_Fisher", this.m_GangsterSpawners[2], 8f));
	}

	// Token: 0x060006B6 RID: 1718 RVA: 0x0002B19A File Offset: 0x0002939A
	private IEnumerator SpawnButcherGang(string prefab, Transform spawnPosition, float delay = 0f)
	{
		if (base.IsDisposed)
		{
			yield return null;
		}
		yield return new WaitForSeconds(0.1f + delay);
		yield return new WaitForEndOfFrame();
		if (base.IsDisposed || this.m_Gangsters == null)
		{
			yield return null;
		}
		ButcherGangAi butcherGangAi = GameManager.Instance.AssetManager.CreateAsset<ButcherGangAi>(prefab);
		butcherGangAi.OnDeath += this.HandleButcherGangOnDeath;
		butcherGangAi.transform.position = spawnPosition.position;
		butcherGangAi.transform.eulerAngles = new Vector3(0f, 90f, 0f);
		butcherGangAi.SetTarget(GameManager.Instance.Player.transform);
		butcherGangAi.SetThought(AiThought.Follow);
		this.m_Gangsters.Add(butcherGangAi);
		yield break;
	}

	// Token: 0x060006B7 RID: 1719 RVA: 0x0002B1C0 File Offset: 0x000293C0
	private void HandleButcherGangOnDeath(object sender, EventArgs e)
	{
		ButcherGangAi butcherGangAi = (ButcherGangAi)sender;
		butcherGangAi.OnDeath -= this.HandleButcherGangOnDeath;
		this.m_ButcherGangDeaths++;
		if (this.m_Gangsters.Contains(butcherGangAi))
		{
			this.m_Gangsters.Remove(butcherGangAi);
		}
		if (this.m_ButcherGangDeaths >= this.m_ButcherGangCount)
		{
			this.StartComplete();
			return;
		}
		if (this.m_ButcherGangDeaths == 2)
		{
			this.QuickenMusic();
		}
	}

	// Token: 0x060006B8 RID: 1720 RVA: 0x0002B234 File Offset: 0x00029434
	private void QuickenMusic()
	{
		float num = this.m_MusicAudio.AudioSource.time - this.m_MusicSlow.length / this.m_MusicFast.length;
		this.m_MusicAudio.Clear();
		this.m_MusicAudio = GameManager.Instance.AudioManager.Play(this.m_MusicFast, AudioObjectType.MUSIC, -1, false);
		if (num <= 0f || num > this.m_MusicAudio.AudioSource.time)
		{
			num = 0f;
		}
		this.m_MusicAudio.AudioSource.time = num;
	}

	// Token: 0x060006B9 RID: 1721 RVA: 0x0002B2C8 File Offset: 0x000294C8
	private void StartComplete()
	{
		GameManager.Instance.Player.OnDeath -= this.HandlePlayerOnSpawned;
		this.m_IsCompleted = true;
		for (int i = 0; i < this.m_Searchers.Count; i++)
		{
			this.m_Searchers[i].SetThought(AiThought.Die);
		}
		this.ClearEnemies();
		this.m_ButchGangAudio.Clear();
		this.m_MusicAudio.Clear();
		this.m_MusicEndAudio = GameManager.Instance.AudioManager.Play(this.m_MusicEnd, AudioObjectType.MUSIC, 0, false);
		this.m_MusicEndAudio.OnComplete += this.HandleMusicEndOnComplete;
	}

	// Token: 0x060006BA RID: 1722 RVA: 0x0002B374 File Offset: 0x00029574
	private void HandleMusicEndOnComplete(object sender, EventArgs e)
	{
		this.m_MusicEndAudio.OnComplete -= this.HandleMusicEndOnComplete;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AliceMissionEndClip, "DIACH3/DIA_CH3_ALICE_29", false)).OnComplete += this.HandleAliceEndDialogueOnComplete;
	}

	// Token: 0x060006BB RID: 1723 RVA: 0x0002B3C4 File Offset: 0x000295C4
	private void HandleAliceEndDialogueOnComplete(object sender, EventArgs e)
	{
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_RETURN_TO_THE_ANGEL", string.Empty, 4f, false, 0f));
		this.m_BendyController.SetActive(true);
		this.m_SearcherController.SetActive(true);
		this.m_GangsterController.SetActive(true);
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.FRONT_LINES);
		this.m_StairwellController.UnlockAllFloors();
		this.m_LiftController.EnableLift();
		this.m_ServiceController.Activate();
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ButcherGangTask.IsComplete = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.LiftFloor = this.m_LiftController.CurrentFloor.ID;
		GameManager.Instance.GameDataManager.Save(false, true);
		this.m_EndMissionEventTrigger.OnEnter += this.HandleEndMissionEventTriggerOnEnter;
		this.m_EndMissionEventTrigger.SetActive(true);
	}

	// Token: 0x060006BC RID: 1724 RVA: 0x0002B4CC File Offset: 0x000296CC
	private void HandlePlayerOnSpawned(object sender, EventArgs e)
	{
		GameManager.Instance.CurrentChapter.DeathController.OnSpawned -= this.HandlePlayerOnSpawned;
		this.m_ButcherGangDeaths = 0;
		this.m_BendyController.SetActive(true);
		base.StartCoroutine(this.RestartTask());
	}

	// Token: 0x060006BD RID: 1725 RVA: 0x0002B519 File Offset: 0x00029719
	private IEnumerator RestartTask()
	{
		this.KillAllEnemies();
		if (GameManager.Instance.Player.WeaponGameObject)
		{
			Object.Destroy(GameManager.Instance.Player.WeaponGameObject);
		}
		if (GameManager.Instance.Player.InactiveWeapon)
		{
			Object.Destroy(GameManager.Instance.Player.InactiveWeapon);
		}
		MeleeWeapon meleeWeapon = GameManager.Instance.AssetManager.CreateAsset<MeleeWeapon>("GamePlay/Weapons/Weapon_Axe");
		MeleeWeapon meleeWeapon2 = GameManager.Instance.AssetManager.CreateAsset<MeleeWeapon>("GamePlay/Weapons/Weapon_Gent");
		this.m_AccountingDoor.Reset();
		this.m_AccountingDoor.DisableAxe();
		meleeWeapon2.KillInteraction();
		meleeWeapon2.Equip();
		GameManager.Instance.Player.InactiveWeapon = meleeWeapon2.gameObject;
		meleeWeapon2.SetParentAndAlign(GameManager.Instance.Player.WeaponParent);
		meleeWeapon2.gameObject.SetActive(false);
		meleeWeapon.KillInteraction();
		meleeWeapon.Equip();
		GameManager.Instance.Player.WeaponGameObject = meleeWeapon.gameObject;
		GameManager.Instance.Player.EquipWeapon();
		meleeWeapon.SetParentAndAlign(GameManager.Instance.Player.WeaponParent);
		this.ClearAudio();
		yield return new WaitForSeconds(1.5f);
		yield return new WaitForEndOfFrame();
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_ReturnClip, "DIACH3/DIA_CH3_ALICE_SPAWN", false));
		this.m_WeaponStationController.OnTaskComplete += this.HandleDropboxOnInteracted;
		this.m_WeaponStationController.ActivateDropbox();
		yield break;
	}

	// Token: 0x060006BE RID: 1726 RVA: 0x0002B528 File Offset: 0x00029728
	private void HandleDropboxOnInteracted(object sender, EventArgs e)
	{
		this.m_WeaponStationController.OnTaskComplete -= this.HandleDropboxOnInteracted;
		PlayerController player = GameManager.Instance.Player;
		if (player.InactiveWeapon != null)
		{
			Object.Destroy(player.WeaponGameObject);
			player.WeaponGameObject = player.InactiveWeapon;
			player.WeaponGameObject.SetActive(true);
			player.WeaponGameObject.transform.localPosition = Vector3.zero;
			player.WeaponGameObject.transform.localEulerAngles = Vector3.zero;
			player.InactiveWeapon = null;
		}
		this.Activate();
	}

	// Token: 0x060006BF RID: 1727 RVA: 0x0002B5C0 File Offset: 0x000297C0
	public void KillAllEnemies()
	{
		for (int i = 0; i < this.m_Gangsters.Count; i++)
		{
			this.m_Gangsters[i].Dispose();
		}
		this.m_Gangsters.Clear();
		for (int j = 0; j < this.m_Searchers.Count; j++)
		{
			this.m_Searchers[j].Dispose();
		}
		this.m_Searchers.Clear();
	}

	// Token: 0x060006C0 RID: 1728 RVA: 0x0002B631 File Offset: 0x00029831
	private void ClearEnemies()
	{
		if (this.m_Gangsters != null)
		{
			this.m_Gangsters.Clear();
			this.m_Gangsters = null;
		}
		if (this.m_Searchers != null)
		{
			this.m_Searchers.Clear();
			this.m_Searchers = null;
		}
	}

	// Token: 0x060006C1 RID: 1729 RVA: 0x0002B668 File Offset: 0x00029868
	private void ClearAudio()
	{
		if (this.m_MusicAudio != null)
		{
			this.m_MusicAudio.Clear();
			this.m_MusicAudio = null;
		}
		if (this.m_MusicEndAudio != null)
		{
			this.m_MusicEndAudio.Clear();
			this.m_MusicEndAudio = null;
		}
		if (this.m_ButchGangAudio != null)
		{
			this.m_ButchGangAudio.Clear();
			this.m_ButchGangAudio = null;
		}
	}

	// Token: 0x060006C2 RID: 1730 RVA: 0x0002B6D8 File Offset: 0x000298D8
	protected override void OnDisposed()
	{
		this.ClearEnemies();
		this.ClearAudio();
		if (this.m_EndMissionEventTrigger)
		{
			this.m_EndMissionEventTrigger.OnEnter += this.HandleEndMissionEventTriggerOnEnter;
		}
		this.m_BeginTaskClips = null;
		this.m_MusicSlow = null;
		this.m_MusicFast = null;
		this.m_MusicEnd = null;
		this.m_ButcherGangBreakInClip = null;
		this.m_ReturnClip = null;
		this.m_AliceMissionEndClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000607 RID: 1543
	[Header("<Controllers>")]
	[SerializeField]
	private CH3ServiceController m_ServiceController;

	// Token: 0x04000608 RID: 1544
	[SerializeField]
	private CH3LiftController m_LiftController;

	// Token: 0x04000609 RID: 1545
	[SerializeField]
	private CH3StairwellController m_StairwellController;

	// Token: 0x0400060A RID: 1546
	[SerializeField]
	private CH3AccountingController m_AccountingDoor;

	// Token: 0x0400060B RID: 1547
	[Header("Spawners")]
	[SerializeField]
	private List<Transform> m_GangsterSpawners;

	// Token: 0x0400060C RID: 1548
	[SerializeField]
	private Transform m_SearcherSpawnerParent;

	// Token: 0x0400060D RID: 1549
	[Header("Event Triggers")]
	[SerializeField]
	private EventTrigger m_EndMissionEventTrigger;

	// Token: 0x0400060E RID: 1550
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x0400060F RID: 1551
	private List<ButcherGangAi> m_Gangsters = new List<ButcherGangAi>();

	// Token: 0x04000610 RID: 1552
	private List<BaseAiController> m_Searchers = new List<BaseAiController>();

	// Token: 0x04000611 RID: 1553
	private List<CH3ButcherGangTaskController.SpawnPoint> m_SearcherSpawners = new List<CH3ButcherGangTaskController.SpawnPoint>();

	// Token: 0x04000612 RID: 1554
	private AudioClip[] m_BeginTaskClips;

	// Token: 0x04000613 RID: 1555
	private AudioObject m_MusicAudio;

	// Token: 0x04000614 RID: 1556
	private AudioObject m_MusicEndAudio;

	// Token: 0x04000615 RID: 1557
	private AudioObject m_ButchGangAudio;

	// Token: 0x04000616 RID: 1558
	private AudioClip m_MusicSlow;

	// Token: 0x04000617 RID: 1559
	private AudioClip m_MusicFast;

	// Token: 0x04000618 RID: 1560
	private AudioClip m_MusicEnd;

	// Token: 0x04000619 RID: 1561
	private AudioClip m_ButcherGangBreakInClip;

	// Token: 0x0400061A RID: 1562
	private AudioClip m_ReturnClip;

	// Token: 0x0400061B RID: 1563
	private AudioClip m_AliceMissionEndClip;

	// Token: 0x0400061C RID: 1564
	private int m_ButcherGangCount = 3;

	// Token: 0x0400061D RID: 1565
	private int m_ButcherGangDeaths;

	// Token: 0x0400061E RID: 1566
	private bool m_IsCompleted;

	// Token: 0x02000531 RID: 1329
	private class SpawnPoint
	{
		// Token: 0x04002121 RID: 8481
		public Transform Spawner;

		// Token: 0x04002122 RID: 8482
		public BaseAiController Ai;

		// Token: 0x04002123 RID: 8483
		public bool isInUse;
	}
}
