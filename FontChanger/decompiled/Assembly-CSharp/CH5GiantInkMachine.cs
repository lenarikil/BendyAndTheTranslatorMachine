using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using UnityEngine;

// Token: 0x020000EA RID: 234
public class CH5GiantInkMachine : BaseController
{
	// Token: 0x06000AFB RID: 2811 RVA: 0x00044D40 File Offset: 0x00042F40
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_CutsceneTrigger.SetActive(false);
		this.m_DoorLever.SetActive(false);
		this.m_InkMachineFinalPosition = this.m_InkMachine.position;
		this.m_InkMachine.position += new Vector3(0f, 20f, 0f);
		this.m_LeverClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Mainr_Power_Lever_Turn_On_01");
		this.m_HenryWeaponClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH5/Henry/DIA_CH5_henry_theycouldhaveatleastgivenmeaweapon");
		this.m_AllisonClip = GameManager.Instance.GetAudioClips("Audio/DIA/CH5/AliceA/GiantInkMachine");
		this.m_TrueInkMachineMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_TheTrueInkMachine");
	}

	// Token: 0x06000AFC RID: 2812 RVA: 0x00044DFC File Offset: 0x00042FFC
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.GiantInkMachineObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.GiantInkMachineObjective.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x06000AFD RID: 2813 RVA: 0x00044E5D File Offset: 0x0004305D
	private void InternalActivate()
	{
		this.m_CutsceneTrigger.OnEnter += this.HandleCutsceneTriggerOnEnter;
		this.m_CutsceneTrigger.SetActive(true);
	}

	// Token: 0x06000AFE RID: 2814 RVA: 0x00044E84 File Offset: 0x00043084
	private void ForceStart()
	{
		this.SetAllisonAndTomFinal();
		this.m_DoorLever.OnInteracted += this.HandleDoorLeverOnInteracted;
		this.m_DoorLever.OnComplete += this.HandleDoorLeverOnComplete;
		this.m_DoorLever.SetActive(true);
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/CURRENT_OBJECTIVE_HEADER", "OBJECTIVES/CH5_OBJECTIVE_ENTER_THE_MACHINE", string.Empty, 0f, false, 0f));
	}

	// Token: 0x06000AFF RID: 2815 RVA: 0x00044EFC File Offset: 0x000430FC
	private void ForceComplete()
	{
		this.SetAllisonAndTomFinal();
		this.m_DoorLever.ForceOpen();
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/CURRENT_OBJECTIVE_HEADER", "OBJECTIVES/CH5_OBJECTIVE_ENTER_THE_MACHINE", string.Empty, 0f, false, 0f));
		base.SendOnComplete();
	}

	// Token: 0x06000B00 RID: 2816 RVA: 0x00044F4C File Offset: 0x0004314C
	private void Update()
	{
		if (!this.m_CanMoveCamera || GameManager.Instance.isPaused)
		{
			return;
		}
		if (GameManager.Instance.GameCamera.FreeRoamCam)
		{
			this.m_CharacterLook.Rotation(this.m_CameraLook, GameManager.Instance.GameCamera.FreeRoamCam);
			this.m_CharacterLook.GetInput();
		}
	}

	// Token: 0x06000B01 RID: 2817 RVA: 0x00044FB0 File Offset: 0x000431B0
	private void SetAllisonAndTomFinal()
	{
		this.m_Allison.gameObject.SetActive(true);
		this.m_Allison.ExitCombat();
		this.m_Allison.SetTarget(null);
		this.m_Allison.transform.position = this.m_AllisonFinalLocation[0].transform.position;
		this.m_Allison.transform.eulerAngles = this.m_AllisonFinalLocation[0].transform.eulerAngles;
		this.m_Allison.SetThought(AiThought.Idle);
		this.m_Tom.gameObject.SetActive(true);
		this.m_Tom.ForceStartIdle();
		this.m_Tom.ExitCombat();
		this.m_Tom.SetTarget(null);
		this.m_Tom.transform.position = this.m_TomFinalLocation[0].transform.position;
		this.m_Tom.transform.eulerAngles = this.m_TomFinalLocation[0].transform.eulerAngles;
		this.m_Tom.SetThought(AiThought.Idle);
	}

	// Token: 0x06000B02 RID: 2818 RVA: 0x000450C8 File Offset: 0x000432C8
	private void HandleCutsceneTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_CutsceneTrigger.OnEnter -= this.HandleCutsceneTriggerOnEnter;
		if (this.m_BendyScare)
		{
			this.m_BendyScare.Dispose();
		}
		GameManager.Instance.AudioManager.Play(this.m_TrueInkMachineMusic, AudioObjectType.MUSIC, 0, false);
		GameManager.Instance.HideCrosshair();
		Transform transform = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		GameManager.Instance.Player.GoToAndLookAt(this.m_PlayerLookLocation);
		GameManager.Instance.Player.SetLock(true, false);
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		sequence.Insert(num, this.m_InkMachine.transform.DOMove(this.m_InkMachineFinalPosition, 15f, false));
		sequence.Insert(num, transform.DOMove(GameManager.Instance.Player.HeadContainer.position, 5f, false).SetEase(Ease.OutQuad));
		sequence.Insert(num, transform.DORotate(this.m_PlayerLookLocation.eulerAngles, 5f, RotateMode.Fast).SetEase(Ease.OutQuad));
		num += 6.5f;
		Vector3 eulerAngles = this.m_PlayerLookLocation.eulerAngles;
		eulerAngles.x = 0f;
		sequence.Insert(num, this.m_PlayerLookLocation.DORotate(eulerAngles, 2f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.GameCamera.FreeRoamCam.SetParent(this.m_CameraLook);
			this.m_CharacterLook.Init(this.m_CameraLook, GameManager.Instance.GameCamera.FreeRoamCam);
			this.m_CharacterLook.HorizontalClampSetActive(true);
			this.m_CharacterLook.SetHorizontalClamp(45f);
			this.m_CanMoveCamera = true;
			this.m_Darkness.SetActive(false);
			this.m_Tom.SetTarget(null);
			this.m_Tom.transform.position = this.m_TomCutsceneLocation.position;
			this.m_Tom.transform.eulerAngles = this.m_TomCutsceneLocation.eulerAngles;
			this.m_Allison.SetTarget(null);
			this.m_Allison.SetCollider(false);
			this.m_Allison.SetHeadTracking(false);
			this.m_Allison.PlayAnimation(this.m_AllisonCutscene.name);
			this.m_Allison.transform.position = this.m_AllisonCutsceneLocation.position;
			this.m_Allison.transform.eulerAngles = this.m_AllisonCutsceneLocation.eulerAngles;
			for (int i = 0; i < this.m_AllisonClip.Length; i++)
			{
				AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AllisonClip[i], SubtitleConstants.DIA_CH5_ALISONA_GIANT_INK_MACHINE[i], true));
				if (i == this.m_AllisonClip.Length - 1)
				{
					audioObject.OnComplete += this.HandleCutsceneOnComplete;
				}
				else if (i == this.m_AllisonClip.Length - 7)
				{
					audioObject.OnComplete += this.HandleCutsceneColliderTrigger;
				}
			}
		});
	}

	// Token: 0x06000B03 RID: 2819 RVA: 0x00045232 File Offset: 0x00043432
	private void HandleCutsceneColliderTrigger(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleCutsceneColliderTrigger;
		this.m_Allison.SetCollider(true);
	}

	// Token: 0x06000B04 RID: 2820 RVA: 0x00045258 File Offset: 0x00043458
	private void HandleCutsceneOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleCutsceneOnComplete;
		GameManager.Instance.GameCamera.FreeRoamCam.SetParent(null);
		GameManager.Instance.GameCamera.ExitFreeRoamCam();
		GameManager.Instance.Player.SetLock(false, false);
		this.m_Allison.SetTarget(null);
		this.m_Allison.UpdateWaypointList(this.m_AllisonFinalLocation);
		this.m_Allison.SetHeadTracking(true);
		this.m_Tom.SetTarget(null);
		this.m_Tom.UpdateWaypointList(this.m_TomFinalLocation);
		this.m_CanMoveCamera = false;
		GameManager.Instance.ShowCrosshair();
		this.m_WeaponTrigger.OnEnter += this.HandleWeaponTriggerOnEnter;
		this.m_WeaponTrigger.SetActive(true);
		this.m_DoorLever.OnInteracted += this.HandleDoorLeverOnInteracted;
		this.m_DoorLever.OnComplete += this.HandleDoorLeverOnComplete;
		this.m_DoorLever.SetActive(true);
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH5_OBJECTIVE_ENTER_THE_MACHINE", string.Empty, 4f, false, 0f));
	}

	// Token: 0x06000B05 RID: 2821 RVA: 0x00045390 File Offset: 0x00043590
	private void HandleDoorLeverOnInteracted(object sender, EventArgs e)
	{
		this.m_DoorLever.OnInteracted -= this.HandleDoorLeverOnInteracted;
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_LeverClip, this.m_DoorLever.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
	}

	// Token: 0x06000B06 RID: 2822 RVA: 0x000453E0 File Offset: 0x000435E0
	private void HandleWeaponTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_WeaponTrigger.OnEnter -= this.HandleWeaponTriggerOnEnter;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryWeaponClip, "DIACH5/DIA_CH5_HENRY_WEAPON", false));
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.GiantInkMachineObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x06000B07 RID: 2823 RVA: 0x00045450 File Offset: 0x00043650
	private void HandleDoorLeverOnComplete(object sender, EventArgs e)
	{
		this.m_DoorLever.OnComplete -= this.HandleDoorLeverOnComplete;
		this.m_ThroneRoomDoor.OnOpened += this.HandleThroneRoomDoorOnOpened;
		this.m_ThroneRoomDoor.Open();
	}

	// Token: 0x06000B08 RID: 2824 RVA: 0x0004548C File Offset: 0x0004368C
	private void HandleThroneRoomDoorOnOpened(object sender, EventArgs e)
	{
		this.m_ThroneRoomDoor.OnOpened -= this.HandleThroneRoomDoorOnOpened;
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.GiantInkMachineObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x06000B09 RID: 2825 RVA: 0x000454E6 File Offset: 0x000436E6
	protected override void OnDisposed()
	{
		this.m_HenryWeaponClip = null;
		this.m_AllisonClip = null;
		base.OnDisposed();
	}

	// Token: 0x040009B6 RID: 2486
	[SerializeField]
	private Transform m_InkMachine;

	// Token: 0x040009B7 RID: 2487
	[SerializeField]
	private InteractablePowerLever m_DoorLever;

	// Token: 0x040009B8 RID: 2488
	[SerializeField]
	private GenericDoorController m_ThroneRoomDoor;

	// Token: 0x040009B9 RID: 2489
	[SerializeField]
	private CH5BendyScare m_BendyScare;

	// Token: 0x040009BA RID: 2490
	[Header("Cutscene")]
	[SerializeField]
	private GameObject m_Darkness;

	// Token: 0x040009BB RID: 2491
	[SerializeField]
	private AllyAiController m_Allison;

	// Token: 0x040009BC RID: 2492
	[SerializeField]
	private AllyAiController m_Tom;

	// Token: 0x040009BD RID: 2493
	[SerializeField]
	private EventTrigger m_CutsceneTrigger;

	// Token: 0x040009BE RID: 2494
	[SerializeField]
	private Transform m_PlayerLookLocation;

	// Token: 0x040009BF RID: 2495
	[SerializeField]
	private AnimationClip m_AllisonCutscene;

	// Token: 0x040009C0 RID: 2496
	[SerializeField]
	private Transform m_AllisonCutsceneLocation;

	// Token: 0x040009C1 RID: 2497
	[SerializeField]
	private Transform m_TomCutsceneLocation;

	// Token: 0x040009C2 RID: 2498
	[SerializeField]
	private List<WaypointNode> m_AllisonFinalLocation;

	// Token: 0x040009C3 RID: 2499
	[SerializeField]
	private List<WaypointNode> m_TomFinalLocation;

	// Token: 0x040009C4 RID: 2500
	[SerializeField]
	private EventTrigger m_WeaponTrigger;

	// Token: 0x040009C5 RID: 2501
	[SerializeField]
	private Transform m_CameraLook;

	// Token: 0x040009C6 RID: 2502
	[SerializeField]
	private CharacterLook m_CharacterLook;

	// Token: 0x040009C7 RID: 2503
	private Vector3 m_InkMachineFinalPosition;

	// Token: 0x040009C8 RID: 2504
	private AudioClip[] m_AllisonClip;

	// Token: 0x040009C9 RID: 2505
	private AudioClip m_HenryWeaponClip;

	// Token: 0x040009CA RID: 2506
	private AudioClip m_TrueInkMachineMusic;

	// Token: 0x040009CB RID: 2507
	private AudioClip m_LeverClip;

	// Token: 0x040009CC RID: 2508
	private bool m_CanMoveCamera;
}
