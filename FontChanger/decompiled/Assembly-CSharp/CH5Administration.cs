using System;
using Ai;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000DE RID: 222
public class CH5Administration : BaseController
{
	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x06000A7E RID: 2686 RVA: 0x00042038 File Offset: 0x00040238
	// (set) Token: 0x06000A7F RID: 2687 RVA: 0x00042040 File Offset: 0x00040240
	public BendyAi Bendy { get; private set; }

	// Token: 0x06000A80 RID: 2688 RVA: 0x0004204C File Offset: 0x0004024C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_PipePickupClip = GameManager.Instance.GetAudioClip("Audio/SFX/Weapons/GentPipe/SFX_GentPipe_Pickup");
		this.m_PipePlace1Clip = GameManager.Instance.GetAudioClip("Audio/SFX/Weapons/GentPipe/SFX_GentPipe_Hit_06");
		this.m_PipePlace2Clip = GameManager.Instance.GetAudioClip("Audio/SFX/Weapons/GentPipe/SFX_GentPipe_Hit_07");
		this.m_PipePlace3Clip = GameManager.Instance.GetAudioClip("Audio/SFX/Weapons/GentPipe/SFX_GentPipe_Hit_08");
		this.m_HenryButcherGangClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH5/Henry/DIA_CH5_henry_nottheseguysagainibetterstayoutofsight");
		this.m_HenryInterestingClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH5/Henry/DIA_CH5_henry_nowthatsinteresting");
		this.m_ThickInkPickup = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_swollensearcherpop");
		this.m_LonelyMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_LonelyAngelClarinetEdition");
		this.m_Lever.Disable();
		this.m_MusicTrigger.SetActive(false);
		this.m_PuzzleTrigger.SetActive(false);
		this.m_PipeBasicEmpty.gameObject.SetActive(false);
		this.m_PipeCornerEmpty.gameObject.SetActive(false);
		this.m_PipeThreeWayEmpty.gameObject.SetActive(false);
		this.m_PipeBasicObject.SetActive(GameManager.Instance.GameData.CurrentSaveFile.CH5Data.PipePuzzleBasic.IsComplete);
		this.m_PipeCornerObject.SetActive(GameManager.Instance.GameData.CurrentSaveFile.CH5Data.PipePuzzleCorner.IsComplete);
		this.m_PipeThreeWayObject.SetActive(GameManager.Instance.GameData.CurrentSaveFile.CH5Data.PipePuzzleThreeWay.IsComplete);
		this.m_ButcherGang[0] = this.m_Piper;
		this.m_ButcherGang[1] = this.m_Striker;
		this.m_ButcherGang[2] = this.m_Fisher;
		this.m_BlockedDoor.Lock();
		for (int i = 0; i < this.m_AdminFrontDoors.Length; i++)
		{
			this.m_AdminFrontDoors[i].Lock();
		}
	}

	// Token: 0x06000A81 RID: 2689 RVA: 0x00042230 File Offset: 0x00040430
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.AdministrationObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.AdministrationObjective.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x06000A82 RID: 2690 RVA: 0x00042294 File Offset: 0x00040494
	private void InternalActivate()
	{
		this.CheckPipePuzzle();
		this.m_MusicTrigger.OnEnter += this.HandleMusicTriggerOnEnter;
		this.m_MusicTrigger.SetActive(true);
		this.m_PuzzleTrigger.OnEnter += this.HandlePuzzleTriggerOnEnter;
		this.m_PuzzleTrigger.SetActive(true);
		this.m_IsActive = true;
	}

	// Token: 0x06000A83 RID: 2691 RVA: 0x000422F4 File Offset: 0x000404F4
	private void ForceStart()
	{
		this.m_HasSeenButcherGang = true;
		this.OpenDoors();
		this.m_MusicObject = GameManager.Instance.AudioManager.Play(this.m_LonelyMusic, AudioObjectType.MUSIC, 1, false);
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/CURRENT_OBJECTIVE_HEADER", "OBJECTIVES/CH5_OBJECTIVE_DRAIN_THE_PASSAGE", "OBJECTIVES/CH5_OBJECTIVE_DRAIN_THE_PASSAGE_TIP", 0f, false, 0f));
		this.CheckPipePuzzle();
		this.GetThickInk();
		this.EnableButcherGang();
	}

	// Token: 0x06000A84 RID: 2692 RVA: 0x00042368 File Offset: 0x00040568
	private void ForceComplete()
	{
		this.OpenDoors();
		this.m_InkBlockage.gameObject.SetActive(false);
		this.GetThickInk();
		this.EnableButcherGang();
		this.CheckPipePuzzle();
		this.m_BlockedDoor.ForceOpen(-145f);
		this.m_MeatlyController.Activate();
		base.SendOnComplete();
	}

	// Token: 0x06000A85 RID: 2693 RVA: 0x000423C0 File Offset: 0x000405C0
	private void Update()
	{
		if (!this.m_IsActive || this.m_HasSeenButcherGang)
		{
			return;
		}
		for (int i = 0; i < this.m_ButcherGang.Length; i++)
		{
			Vector3 vector = this.m_ButcherGang[i].transform.position + Vector3.up * 3f;
			RaycastHit raycastHit;
			if (Physics.Linecast(GameManager.Instance.GameCamera.transform.position, vector, out raycastHit))
			{
				ButcherGangAi component = raycastHit.collider.GetComponent<ButcherGangAi>();
				if (component)
				{
					foreach (object obj in component.AnimationController.transform)
					{
						SkinnedMeshRenderer component2 = ((Transform)obj).GetComponent<SkinnedMeshRenderer>();
						if (component2 && component2.isVisible)
						{
							this.m_HasSeenButcherGang = true;
							GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryButcherGangClip, "DIACH5/DIA_CH5_HENRY_BUTCHER_GANG", false));
							return;
						}
					}
				}
			}
		}
	}

	// Token: 0x06000A86 RID: 2694 RVA: 0x000424E4 File Offset: 0x000406E4
	private void OpenDoors()
	{
		this.m_AdminDoor.ForceOpen();
		for (int i = 0; i < this.m_AdminFrontDoors.Length; i++)
		{
			this.m_AdminFrontDoors[i].ForceOpen(-145f);
		}
		for (int j = 0; j < this.m_AdminValutDoors.Length; j++)
		{
			this.m_AdminValutDoors[j].ForceOpen(145f);
		}
	}

	// Token: 0x06000A87 RID: 2695 RVA: 0x00042546 File Offset: 0x00040746
	private void HandleMusicTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_MusicTrigger.OnEnter -= this.HandleMusicTriggerOnEnter;
		this.m_MusicObject = GameManager.Instance.AudioManager.Play(this.m_LonelyMusic, AudioObjectType.MUSIC, 1, false);
	}

	// Token: 0x06000A88 RID: 2696 RVA: 0x00042580 File Offset: 0x00040780
	private void HandlePuzzleTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_PuzzleTrigger.OnEnter -= this.HandlePuzzleTriggerOnEnter;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryInterestingClip, "DIACH5/DIA_CH5_HENRY_INTERESTING", false)).OnComplete += this.HandleHenryInterestingOnComplete;
	}

	// Token: 0x06000A89 RID: 2697 RVA: 0x000425D0 File Offset: 0x000407D0
	private void HandleHenryInterestingOnComplete(object sender, EventArgs e)
	{
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH5_OBJECTIVE_DRAIN_THE_PASSAGE", "OBJECTIVES/CH5_OBJECTIVE_DRAIN_THE_PASSAGE_TIP", 4f, false, 0f));
		for (int i = 0; i < this.m_AdminFrontDoors.Length; i++)
		{
			this.m_AdminFrontDoors[i].Unlock();
		}
		this.m_Lever.OnComplete += this.HandleLeverOnComplete;
		this.m_Lever.Activate(false);
	}

	// Token: 0x06000A8A RID: 2698 RVA: 0x0004264C File Offset: 0x0004084C
	private void HandleLeverOnComplete(object sender, EventArgs e)
	{
		this.m_Lever.OnComplete -= this.HandleLeverOnComplete;
		this.GetThickInk();
		this.EnableButcherGang();
		this.m_AdminDoor.OnOpened += this.HandleAdminDoorOnOpened;
		this.m_AdminDoor.Open();
	}

	// Token: 0x06000A8B RID: 2699 RVA: 0x000426A0 File Offset: 0x000408A0
	private void HandleAdminDoorOnOpened(object sender, EventArgs e)
	{
		this.m_AdminDoor.OnOpened -= this.HandleAdminDoorOnOpened;
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.AdministrationObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x06000A8C RID: 2700 RVA: 0x000426F4 File Offset: 0x000408F4
	private void CheckPipePuzzle()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.PipePuzzleBasic.IsComplete)
		{
			this.m_PipePuzzlePieces++;
			this.m_PipeBasicObject.SetActive(true);
		}
		else
		{
			this.m_PipeBasicEmpty.gameObject.SetActive(true);
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.PipePuzzleCorner.IsComplete)
		{
			this.m_PipePuzzlePieces++;
			this.m_PipeCornerObject.SetActive(true);
		}
		else
		{
			this.m_PipeCornerEmpty.gameObject.SetActive(true);
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.PipePuzzleThreeWay.IsComplete)
		{
			this.m_PipePuzzlePieces++;
			this.m_PipeThreeWayObject.SetActive(true);
		}
		else
		{
			this.m_PipeThreeWayEmpty.gameObject.SetActive(true);
		}
		if (this.m_PipePuzzlePieces >= this.m_PipePuzzlePiecesNeeded)
		{
			this.m_InkBlockage.gameObject.SetActive(false);
			this.m_BlockedDoor.Unlock();
		}
	}

	// Token: 0x06000A8D RID: 2701 RVA: 0x00042814 File Offset: 0x00040A14
	private void CheckBlockage()
	{
		this.m_PipePuzzlePieces++;
		if (this.m_PipePuzzlePieces >= this.m_PipePuzzlePiecesNeeded)
		{
			this.m_InkBlockage.DOLocalMoveY(-15f, 5f, false).SetEase(Ease.InQuad).SetRelative<Tweener>()
				.OnComplete(new TweenCallback(this.BlockageOnComplete));
			S13AudioManager.Instance.InvokeEvent("evt_film_vault_door_cleared", 0f);
		}
		S13AudioManager.Instance.InvokeEvent("evt_ch5_puzzle_piece_added", 0f);
	}

	// Token: 0x06000A8E RID: 2702 RVA: 0x00042898 File Offset: 0x00040A98
	private void BlockageOnComplete()
	{
		this.m_InkBlockage.gameObject.SetActive(false);
		if (!this.m_WasSeen)
		{
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.VALUED_EMPLOYEE);
		}
		this.m_BlockedDoor.OnOpen += this.HandleBlockedDoorOnOpen;
		this.m_BlockedDoor.Unlock();
	}

	// Token: 0x06000A8F RID: 2703 RVA: 0x000428F4 File Offset: 0x00040AF4
	private void HandleBlockedDoorOnOpen(object sender, EventArgs e)
	{
		this.m_BlockedDoor.OnOpen -= this.HandleBlockedDoorOnOpen;
		this.m_MeatlyController.Activate();
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.AdministrationObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.PIPES_AND_PROBLEMS);
		if (this.m_MusicObject)
		{
			this.m_MusicObject.AudioSource.DOFade(0f, 2f).OnComplete(delegate
			{
				this.m_MusicObject.Clear();
				this.m_MusicObject = null;
				base.SendOnComplete();
			});
			return;
		}
		base.SendOnComplete();
	}

	// Token: 0x06000A90 RID: 2704 RVA: 0x000429A4 File Offset: 0x00040BA4
	private void GetThickInk()
	{
		this.m_ThickInk = Object.Instantiate<Holdable>(this.m_ThickInkPrefab);
		this.m_ThickInk.transform.SetParent(this.m_ThickInkLocation);
		this.m_ThickInk.transform.localPosition = Vector3.zero;
		this.m_ThickInk.transform.localEulerAngles = Vector3.zero;
		this.m_ThickInk.transform.localScale = Vector3.one;
		this.m_ThickInk.OnInteracted += this.HandleThickInkOnInteracted;
		this.m_ThickInk.SetActive(true);
	}

	// Token: 0x06000A91 RID: 2705 RVA: 0x00042A3C File Offset: 0x00040C3C
	private void HandleThickInkOnInteracted(object sender, EventArgs e)
	{
		this.m_ThickInk.OnInteracted -= this.HandleThickInkOnInteracted;
		GameManager.Instance.AudioManager.Play(this.m_ThickInkPickup, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_InkMaker.OnPipeBasicInteracted -= this.HandlePipeBasicOnInteracted;
		this.m_InkMaker.OnPipeBasicInteracted += this.HandlePipeBasicOnInteracted;
		this.m_InkMaker.OnPipeCornerInteracted -= this.HandlePipeCornerOnInteracted;
		this.m_InkMaker.OnPipeCornerInteracted += this.HandlePipeCornerOnInteracted;
		this.m_InkMaker.OnPipeThreeWayInteracted -= this.HandlePipeThreeWayOnInteracted;
		this.m_InkMaker.OnPipeThreeWayInteracted += this.HandlePipeThreeWayOnInteracted;
		this.m_InkMaker.OnTrayInteracted += this.HandleInkMakerOnTrayInteracted;
		this.m_InkMaker.OnComplete += this.HandleInkMakerOnComplete;
		this.m_InkMaker.Activate();
	}

	// Token: 0x06000A92 RID: 2706 RVA: 0x00042B3C File Offset: 0x00040D3C
	private void HandleInkMakerOnTrayInteracted(object sender, EventArgs e)
	{
		this.m_InkMaker.OnTrayInteracted -= this.HandleInkMakerOnTrayInteracted;
		this.m_ThickInk.Remove();
		this.m_ThickInk.Dispose();
	}

	// Token: 0x06000A93 RID: 2707 RVA: 0x00042B6C File Offset: 0x00040D6C
	private void HandleInkMakerOnComplete(object sender, EventArgs e)
	{
		this.m_InkMaker.OnComplete -= this.HandleInkMakerOnComplete;
		this.m_InkMaker.Deactivate();
		if (!this.m_HasUsedMachine)
		{
			this.m_HasUsedMachine = true;
			this.Bendy = Object.Instantiate<BendyAi>(this.m_BendyPrefab);
			BendySpawner bendySpawner = this.m_BendySpawners.BendySpawners[0];
			BendySpawner bendySpawner2 = this.m_BendySpawners.BendySpawners[1];
			this.m_BendySpawners.Use();
			this.Bendy.transform.position = bendySpawner.Watpoints[0].transform.position;
			this.Bendy.transform.eulerAngles = bendySpawner.Watpoints[0].transform.eulerAngles;
			this.Bendy.OnWaypointComplete += this.HandleBendyOnWaypointComplete;
			this.Bendy.UpdateWaypointList(bendySpawner2.Watpoints, false);
			this.Bendy.SetPassive(true);
		}
		this.GetThickInk();
	}

	// Token: 0x06000A94 RID: 2708 RVA: 0x00042C74 File Offset: 0x00040E74
	private void HandleBendyOnWaypointComplete(object sender, EventArgs e)
	{
		this.Bendy.OnWaypointComplete -= this.HandleBendyOnWaypointComplete;
		this.m_BendySpawners.Reset();
		if (this.Bendy)
		{
			this.Bendy.Dispose();
			this.Bendy = null;
		}
	}

	// Token: 0x06000A95 RID: 2709 RVA: 0x00042CC4 File Offset: 0x00040EC4
	private void HandlePipeBasicOnInteracted(object sender, EventArgs e)
	{
		this.m_InkMaker.OnPipeBasicInteracted -= this.HandlePipeBasicOnInteracted;
		GameManager.Instance.AudioManager.Play(this.m_PipePickupClip, AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.PipePuzzleBasic.IsStarted = true;
		this.m_PipeBasicEmpty.OnInteracted += this.HandlePipeBasicEmptyOnInteracted;
		this.m_PipeBasicEmpty.GetComponent<Collider>().enabled = true;
	}

	// Token: 0x06000A96 RID: 2710 RVA: 0x00042D48 File Offset: 0x00040F48
	private void HandlePipeBasicEmptyOnInteracted(object sender, EventArgs e)
	{
		this.m_PipeBasicEmpty.OnInteracted -= this.HandlePipeBasicEmptyOnInteracted;
		this.m_PipeBasicEmpty.Dispose();
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_PipePlace1Clip, this.m_PipeBasicObject.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.PipePuzzleBasic.IsComplete = true;
		this.m_PipeBasicObject.SetActive(true);
		this.CheckBlockage();
	}

	// Token: 0x06000A97 RID: 2711 RVA: 0x00042DD4 File Offset: 0x00040FD4
	private void HandlePipeCornerOnInteracted(object sender, EventArgs e)
	{
		this.m_InkMaker.OnPipeCornerInteracted -= this.HandlePipeCornerOnInteracted;
		GameManager.Instance.AudioManager.Play(this.m_PipePickupClip, AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.PipePuzzleCorner.IsStarted = true;
		this.m_PipeCornerEmpty.OnInteracted += this.HandlePipeCornerEmptyOnInteracted;
		this.m_PipeCornerEmpty.GetComponent<Collider>().enabled = true;
	}

	// Token: 0x06000A98 RID: 2712 RVA: 0x00042E58 File Offset: 0x00041058
	private void HandlePipeCornerEmptyOnInteracted(object sender, EventArgs e)
	{
		this.m_PipeCornerEmpty.OnInteracted -= this.HandlePipeCornerEmptyOnInteracted;
		this.m_PipeCornerEmpty.Dispose();
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_PipePlace2Clip, this.m_PipeCornerObject.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.PipePuzzleCorner.IsComplete = true;
		this.m_PipeCornerObject.SetActive(true);
		this.CheckBlockage();
	}

	// Token: 0x06000A99 RID: 2713 RVA: 0x00042EE4 File Offset: 0x000410E4
	private void HandlePipeThreeWayOnInteracted(object sender, EventArgs e)
	{
		this.m_InkMaker.OnPipeThreeWayInteracted -= this.HandlePipeThreeWayOnInteracted;
		GameManager.Instance.AudioManager.Play(this.m_PipePickupClip, AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.PipePuzzleThreeWay.IsStarted = true;
		this.m_PipeThreeWayEmpty.OnInteracted += this.HandlePipeThreeWayEmptyOnInteracted;
		this.m_PipeThreeWayEmpty.GetComponent<Collider>().enabled = true;
	}

	// Token: 0x06000A9A RID: 2714 RVA: 0x00042F68 File Offset: 0x00041168
	private void HandlePipeThreeWayEmptyOnInteracted(object sender, EventArgs e)
	{
		this.m_PipeThreeWayEmpty.OnInteracted -= this.HandlePipeThreeWayEmptyOnInteracted;
		this.m_PipeThreeWayEmpty.Dispose();
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_PipePlace3Clip, this.m_PipeThreeWayObject.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.PipePuzzleThreeWay.IsComplete = true;
		this.m_PipeThreeWayObject.SetActive(true);
		this.CheckBlockage();
	}

	// Token: 0x06000A9B RID: 2715 RVA: 0x00042FF4 File Offset: 0x000411F4
	private void EnableButcherGang()
	{
		this.m_Piper.OnSpotted += this.HandlePlayerOnSpotted;
		this.m_Piper.OnRetreat += this.HandleButcherGangOnRetreat;
		this.m_Piper.gameObject.SetActive(true);
		this.m_Piper.UpdateWaypointList(this.m_PiperPath.Waypoints, false);
		this.m_Striker.OnSpotted += this.HandlePlayerOnSpotted;
		this.m_Striker.OnRetreat += this.HandleButcherGangOnRetreat;
		this.m_Striker.gameObject.SetActive(true);
		this.m_Striker.UpdateWaypointList(this.m_StrikerPath.Waypoints, false);
		this.m_Fisher.OnSpotted += this.HandlePlayerOnSpotted;
		this.m_Fisher.OnRetreat += this.HandleButcherGangOnRetreat;
		this.m_Fisher.gameObject.SetActive(true);
		this.m_Fisher.UpdateWaypointList(this.m_FisherPath.Waypoints, false);
		GameManager.Instance.CurrentChapter.DeathController.OnSpawned += this.HandlePlayerOnDeath;
	}

	// Token: 0x06000A9C RID: 2716 RVA: 0x00043123 File Offset: 0x00041323
	private void HandlePlayerOnSpotted(object sender, EventArgs e)
	{
		this.m_WasSeen = true;
		this.m_DoorBlockers.SetActive(false);
	}

	// Token: 0x06000A9D RID: 2717 RVA: 0x00043138 File Offset: 0x00041338
	private void HandleButcherGangOnRetreat(object sender, EventArgs e)
	{
		this.m_DoorBlockers.SetActive(true);
	}

	// Token: 0x06000A9E RID: 2718 RVA: 0x00043146 File Offset: 0x00041346
	private void HandlePlayerOnDeath(object sender, EventArgs e)
	{
		this.m_DoorBlockers.SetActive(true);
	}

	// Token: 0x06000A9F RID: 2719 RVA: 0x00043154 File Offset: 0x00041354
	protected override void OnDisposed()
	{
		this.m_ThickInkPickup = null;
		this.m_ThickInk = null;
		this.m_LonelyMusic = null;
		this.m_MusicObject = null;
		base.OnDisposed();
	}

	// Token: 0x04000940 RID: 2368
	[Header("Objective: Open Administration!")]
	[SerializeField]
	private EventTrigger m_MusicTrigger;

	// Token: 0x04000941 RID: 2369
	[SerializeField]
	private EventTrigger m_PuzzleTrigger;

	// Token: 0x04000942 RID: 2370
	[SerializeField]
	private CH3LeverLight m_Lever;

	// Token: 0x04000943 RID: 2371
	[SerializeField]
	private GenericDoorController m_AdminDoor;

	// Token: 0x04000944 RID: 2372
	[SerializeField]
	private BaseDoorController[] m_AdminFrontDoors;

	// Token: 0x04000945 RID: 2373
	[SerializeField]
	private BaseDoorController[] m_AdminValutDoors;

	// Token: 0x04000946 RID: 2374
	[Header("[PIPE PUZZLE]")]
	[Header("Ink Maker")]
	[SerializeField]
	private CH5InkMakerController m_InkMaker;

	// Token: 0x04000947 RID: 2375
	[SerializeField]
	private Transform m_InkBlockage;

	// Token: 0x04000948 RID: 2376
	[SerializeField]
	private BaseDoorController m_BlockedDoor;

	// Token: 0x04000949 RID: 2377
	[SerializeField]
	private Transform m_ThickInkLocation;

	// Token: 0x0400094A RID: 2378
	[SerializeField]
	private Holdable m_ThickInkPrefab;

	// Token: 0x0400094B RID: 2379
	[Header("Maker Objects")]
	[SerializeField]
	private Interactable m_PipeBasicEmpty;

	// Token: 0x0400094C RID: 2380
	[SerializeField]
	private Interactable m_PipeCornerEmpty;

	// Token: 0x0400094D RID: 2381
	[SerializeField]
	private Interactable m_PipeThreeWayEmpty;

	// Token: 0x0400094E RID: 2382
	[Header("Solid Pipes")]
	[SerializeField]
	private GameObject m_PipeBasicObject;

	// Token: 0x0400094F RID: 2383
	[SerializeField]
	private GameObject m_PipeCornerObject;

	// Token: 0x04000950 RID: 2384
	[SerializeField]
	private GameObject m_PipeThreeWayObject;

	// Token: 0x04000951 RID: 2385
	[Header("Butcher Gang")]
	[SerializeField]
	private GameObject m_DoorBlockers;

	// Token: 0x04000952 RID: 2386
	[SerializeField]
	private ButcherGangAi m_Piper;

	// Token: 0x04000953 RID: 2387
	[SerializeField]
	private WaypointList m_PiperPath;

	// Token: 0x04000954 RID: 2388
	[SerializeField]
	private ButcherGangAi m_Striker;

	// Token: 0x04000955 RID: 2389
	[SerializeField]
	private WaypointList m_StrikerPath;

	// Token: 0x04000956 RID: 2390
	[SerializeField]
	private ButcherGangAi m_Fisher;

	// Token: 0x04000957 RID: 2391
	[SerializeField]
	private WaypointList m_FisherPath;

	// Token: 0x04000958 RID: 2392
	[Header("Bendy")]
	[SerializeField]
	private BendySpawnerList m_BendySpawners;

	// Token: 0x04000959 RID: 2393
	[SerializeField]
	private BendyAi m_BendyPrefab;

	// Token: 0x0400095A RID: 2394
	[Header("TheMeatly")]
	[SerializeField]
	private MeatlyController m_MeatlyController;

	// Token: 0x0400095C RID: 2396
	private ButcherGangAi[] m_ButcherGang = new ButcherGangAi[3];

	// Token: 0x0400095D RID: 2397
	private AudioClip m_HenryButcherGangClip;

	// Token: 0x0400095E RID: 2398
	private AudioClip m_HenryInterestingClip;

	// Token: 0x0400095F RID: 2399
	private AudioClip m_ThickInkPickup;

	// Token: 0x04000960 RID: 2400
	private AudioClip m_LonelyMusic;

	// Token: 0x04000961 RID: 2401
	private AudioClip m_PipePickupClip;

	// Token: 0x04000962 RID: 2402
	private AudioClip m_PipePlace1Clip;

	// Token: 0x04000963 RID: 2403
	private AudioClip m_PipePlace2Clip;

	// Token: 0x04000964 RID: 2404
	private AudioClip m_PipePlace3Clip;

	// Token: 0x04000965 RID: 2405
	private AudioObject m_MusicObject;

	// Token: 0x04000966 RID: 2406
	private Holdable m_ThickInk;

	// Token: 0x04000967 RID: 2407
	private int m_PipePuzzlePiecesNeeded = 3;

	// Token: 0x04000968 RID: 2408
	private int m_PipePuzzlePieces;

	// Token: 0x04000969 RID: 2409
	private bool m_HasUsedMachine;

	// Token: 0x0400096A RID: 2410
	private bool m_HasSeenButcherGang;

	// Token: 0x0400096B RID: 2411
	private bool m_WasSeen;
}
