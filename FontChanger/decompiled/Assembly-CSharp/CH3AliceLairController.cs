using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x02000076 RID: 118
public class CH3AliceLairController : BaseController
{
	// Token: 0x170000AF RID: 175
	// (get) Token: 0x060004E4 RID: 1252 RVA: 0x0001EBFB File Offset: 0x0001CDFB
	private BorisAi m_Boris
	{
		get
		{
			return GameManager.Instance.CharacterManager.Boris;
		}
	}

	// Token: 0x060004E5 RID: 1253 RVA: 0x0001EC0C File Offset: 0x0001CE0C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_AliceLiftDeadBodiesClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Alice/MonologueDeadBodies/");
		this.m_AliceMonologueClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Alice/MonologueMain/");
		this.m_HorrorCue = GameManager.Instance.GetAudioClip("Audio/MUS/CH2/MUS_Horror_Cue_02");
		this.m_TortureEndClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_pipertorturestop");
		this.m_MonologueMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH3/MUS_CH3_thedarkpuddles");
		this.m_BeautyMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH3/MUS_CH3_thepriceofbeauty");
		this.m_AliceControllerButtonClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_alicepressbutton");
		this.m_GateOpenClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Gate_Open_Slow_01");
		this.m_GateCloseClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Gate_Close_01");
		this.m_AliceDeadBodiesTrigger.SetActive(false);
		this.m_BorisExitLiftTrigger.SetActive(false);
		this.m_LiftExitTrigger.SetActive(false);
		this.m_EntranceTrigger.SetActive(false);
		this.m_BodyRoomTrigger.SetActive(false);
		this.m_AliceCutsceneTrigger.SetActive(false);
		this.m_LeaveTrigger.SetActive(false);
		this.m_WalkTrigger.SetActive(false);
		this.m_HorrorCueTrigger.SetActive(false);
		this.m_Alice.SetActive(false);
		this.m_TortureRoomTrigger.SetActive(false);
		this.m_TortureDoorCloseTrigger.SetActive(false);
		this.m_TortureRoomLockout.ForceOpen();
		for (int i = 0; i < this.m_WindowShutters.Count; i++)
		{
			this.m_WindowShutters[i].localPosition += new Vector3(0f, 15f, 0f);
		}
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x0001EDC0 File Offset: 0x0001CFC0
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.GearTask.Status.IsStarted)
		{
			this.ClearLair();
			this.m_LairEntrance.ForceClose();
			base.SendOnComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.AliceLairObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.AliceLairObjective.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x060004E7 RID: 1255 RVA: 0x0001EE60 File Offset: 0x0001D060
	private void InternalActivate()
	{
		this.m_LiftExitTrigger.OnEnter += this.HandleLiftExitTriggerOnEnter;
		this.m_LiftExitTrigger.SetActive(true);
		this.m_BorisExitLiftTrigger.OnEnter += this.HandleBorisExitLiftTriggerOnEnter;
		this.m_BorisExitLiftTrigger.SetActive(true);
	}

	// Token: 0x060004E8 RID: 1256 RVA: 0x0001EEB4 File Offset: 0x0001D0B4
	private void ForceStart()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_16", "OBJECTIVES/CH3_OBJECTIVE_16_TIP", 0f, false, 0f));
		this.m_LairEntrance.ForceOpen();
		this.m_Boris.StopWaypointPathing();
		this.m_Boris.transform.position = this.m_BodyRoomPath.Waypoints[this.m_BodyRoomPath.Waypoints.Count - 1].transform.position;
		this.m_Boris.transform.eulerAngles = this.m_BodyRoomPath.Waypoints[this.m_BodyRoomPath.Waypoints.Count - 1].transform.eulerAngles;
		this.m_Boris.LookAtTarget(this.m_DeadBorisHeadPosition);
		this.m_LiftController.GoToFloor(3, true, true);
		this.m_AliceDeadBodiesTrigger.SetActive(true);
		this.m_AliceDeadBodiesTrigger.OnEnter += this.HandleAliceDeadBodiesTriggerOnEnter;
		this.m_WalkTrigger.SetActive(true);
		this.m_WalkTrigger.OnEnter += this.HandleWalkTriggerOnEnter;
		this.m_WalkTrigger.OnExit += this.HandleWalkTriggerOnExit;
		this.m_TortureRoomTrigger.OnEnter += this.HandleTortureRoomTriggerOnEnter;
		this.m_TortureRoomTrigger.SetActive(true);
	}

	// Token: 0x060004E9 RID: 1257 RVA: 0x0001F017 File Offset: 0x0001D217
	private void ForceComplete()
	{
		this.ClearLair();
		this.m_LeaveTrigger.SetActive(true);
		this.m_LeaveTrigger.OnEnter += this.HandleLeaveTriggerOnEnter;
	}

	// Token: 0x060004EA RID: 1258 RVA: 0x0001F044 File Offset: 0x0001D244
	private void ClearLair()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_17", "OBJECTIVES/CH3_OBJECTIVE_17_TIP", 0f, false, 0f));
		this.m_PiperSparks.emission.enabled = false;
		for (int i = 0; i < this.m_WindowShutters.Count; i++)
		{
			this.m_WindowShutters[i].localPosition -= new Vector3(0f, 15f, 0f);
		}
		this.m_WalkTrigger.SetActive(true);
		this.m_WalkTrigger.OnEnter += this.HandleWalkTriggerOnEnter;
		this.m_WalkTrigger.OnExit += this.HandleWalkTriggerOnExit;
		this.m_LairEntrance.ForceOpen();
		this.m_TortureRoomEntrance.ForceOpen();
		this.m_LiftController.GoToAlice(0f, false);
		this.m_LiftController.EnableBoris();
		this.m_LiftController.EnableLift();
		DOTween.Sequence().InsertCallback(0.1f, delegate
		{
			this.m_LiftController.ForceCloseLift();
		});
		this.m_StairwellController.UnlockAllFloors();
	}

	// Token: 0x060004EB RID: 1259 RVA: 0x0001F172 File Offset: 0x0001D372
	private void HandleWalkTriggerOnEnter(object sender, EventArgs e)
	{
		GameManager.Instance.Player.SetRun(false);
	}

	// Token: 0x060004EC RID: 1260 RVA: 0x0001F184 File Offset: 0x0001D384
	private void HandleWalkTriggerOnExit(object sender, EventArgs e)
	{
		GameManager.Instance.Player.SetRun(true);
	}

	// Token: 0x060004ED RID: 1261 RVA: 0x0001F198 File Offset: 0x0001D398
	private void HandleAliceDeadBodiesTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_AliceDeadBodiesTrigger.OnEnter -= this.HandleAliceDeadBodiesTriggerOnEnter;
		GameManager.Instance.AudioManager.Play(this.m_BeautyMusic, AudioObjectType.MUSIC, 0, false);
		for (int i = 0; i < this.m_AliceLiftDeadBodiesClips.Length; i++)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AliceLiftDeadBodiesClips[i], SubtitleConstants.DIALOGUE_CH3_ALICE_DEAD_BODIES[i], true));
		}
	}

	// Token: 0x060004EE RID: 1262 RVA: 0x0001F208 File Offset: 0x0001D408
	private void HandleBorisExitLiftTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_BorisExitLiftTrigger.OnEnter -= this.HandleBorisExitLiftTriggerOnEnter;
		this.m_LiftController.DisableLift();
		this.m_Boris.OnWaypointComplete += this.HandleBorisExitLiftNodeOnComplete;
		this.m_Boris.UpdateWaypointList(this.m_ExitLiftPath.Waypoints, false);
	}

	// Token: 0x060004EF RID: 1263 RVA: 0x0001F268 File Offset: 0x0001D468
	private void HandleLiftExitTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_LiftExitTrigger.OnEnter -= this.HandleLiftExitTriggerOnEnter;
		this.m_LiftExitTrigger.SetActive(false);
		this.m_Boris.OnWaypointComplete += this.HandleBorisAliceDoorNodeOnComplete;
		this.m_Boris.AddToWaypointList(this.m_AliceLairPath.Waypoints, false);
	}

	// Token: 0x060004F0 RID: 1264 RVA: 0x0001F2C6 File Offset: 0x0001D4C6
	private void HandleBorisExitLiftNodeOnComplete(object sender, EventArgs e)
	{
		this.m_Boris.OnWaypointComplete -= this.HandleBorisExitLiftNodeOnComplete;
		this.m_Boris.StopWaypointPathing();
		this.m_ExitLiftPath.Dispose();
	}

	// Token: 0x060004F1 RID: 1265 RVA: 0x0001F2F8 File Offset: 0x0001D4F8
	private void HandleBorisAliceDoorNodeOnComplete(object sender, EventArgs e)
	{
		this.m_Boris.OnWaypointComplete -= this.HandleBorisExitLiftNodeOnComplete;
		this.m_Boris.OnWaypointComplete -= this.HandleBorisAliceDoorNodeOnComplete;
		this.m_Boris.StopWaypointPathing();
		this.m_AliceLairPath.Dispose();
		if (this.m_ExitLiftPath != null)
		{
			this.m_ExitLiftPath.Dispose();
		}
		this.m_EntranceTrigger.SetActive(true);
		this.m_EntranceTrigger.OnEnter += this.HandleEntranceOnEnter;
	}

	// Token: 0x060004F2 RID: 1266 RVA: 0x0001F388 File Offset: 0x0001D588
	private void HandleEntranceOnEnter(object sender, EventArgs e)
	{
		this.m_EntranceTrigger.OnEnter -= this.HandleEntranceOnEnter;
		Sequence sequence = DOTween.Sequence();
		GameManager.Instance.AudioManager.Play(this.m_GateOpenClip, AudioObjectType.SOUND_EFFECT, 0, false);
		sequence.InsertCallback(2f, delegate
		{
			GameManager.Instance.GameCamera.transform.DOShakePosition(8f, 0.1f, 7, 90f, false, true).SetDelay(1f).OnComplete(delegate
			{
				GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
			});
			this.m_LairEntrance.Open();
		});
		sequence.InsertCallback(7f, delegate
		{
			this.m_Boris.OnWaypointComplete += this.HandleBorisDeadNodeOnComplete;
			this.m_Boris.gameObject.layer = LayerMask.NameToLayer("SelfDefault");
			this.m_Boris.LookAtTarget(this.m_DeadBorisHeadPosition);
			this.m_Boris.AddToWaypointList(this.m_BodyRoomPath.Waypoints, true);
		});
		this.m_BodyRoomTrigger.SetActive(true);
		this.m_BodyRoomTrigger.OnEnter += this.HandleBodyRoomTriggerOnEnter;
		this.m_AliceDeadBodiesTrigger.SetActive(true);
		this.m_AliceDeadBodiesTrigger.OnEnter += this.HandleAliceDeadBodiesTriggerOnEnter;
		this.m_WalkTrigger.SetActive(true);
		this.m_WalkTrigger.OnEnter += this.HandleWalkTriggerOnEnter;
		this.m_WalkTrigger.OnExit += this.HandleWalkTriggerOnExit;
		this.m_HorrorCueTrigger.SetActive(true);
		this.m_HorrorCueTrigger.OnEnter += this.HandleHorrorCueTriggerOnEnter;
	}

	// Token: 0x060004F3 RID: 1267 RVA: 0x0001F49C File Offset: 0x0001D69C
	private void HandleHorrorCueTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_HorrorCueTrigger.OnEnter -= this.HandleHorrorCueTriggerOnEnter;
		GameManager.Instance.AudioManager.Play(this.m_HorrorCue, AudioObjectType.SOUND_EFFECT, 0, false);
	}

	// Token: 0x060004F4 RID: 1268 RVA: 0x0001F4D0 File Offset: 0x0001D6D0
	private void HandleBorisDeadNodeOnComplete(object sender, EventArgs e)
	{
		this.m_Boris.OnWaypointComplete -= this.HandleBorisExitLiftNodeOnComplete;
		this.m_Boris.OnWaypointComplete -= this.HandleBorisAliceDoorNodeOnComplete;
		this.m_Boris.OnWaypointComplete -= this.HandleBorisDeadNodeOnComplete;
		this.m_Boris.gameObject.layer = LayerMask.NameToLayer("Ai");
		this.m_Boris.StopWaypointPathing();
		this.m_Boris.LookAtTarget(this.m_DeadBorisHeadPosition);
		this.m_BodyRoomPath.Dispose();
		if (this.m_AliceLairPath != null)
		{
			this.m_AliceLairPath.Dispose();
		}
		if (this.m_ExitLiftPath != null)
		{
			this.m_ExitLiftPath.Dispose();
		}
		this.m_BodyRoomPath.Dispose();
	}

	// Token: 0x060004F5 RID: 1269 RVA: 0x0001F5A0 File Offset: 0x0001D7A0
	private void HandleBodyRoomTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_BodyRoomTrigger.OnEnter -= this.HandleBodyRoomTriggerOnEnter;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.AliceLairObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		this.m_TortureRoomTrigger.OnEnter += this.HandleTortureRoomTriggerOnEnter;
		this.m_TortureRoomTrigger.SetActive(true);
	}

	// Token: 0x060004F6 RID: 1270 RVA: 0x0001F618 File Offset: 0x0001D818
	private void HandleTortureRoomTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_TortureRoomTrigger.OnEnter -= this.HandleTortureRoomTriggerOnEnter;
		this.m_Alice.SetActive(true);
		this.m_TortureRoomEntrance.Open();
		this.m_TortureDoorCloseTrigger.OnEnter += this.HandleTortureDoorCloseTriggerOnEnter;
		this.m_TortureDoorCloseTrigger.SetActive(true);
	}

	// Token: 0x060004F7 RID: 1271 RVA: 0x0001F678 File Offset: 0x0001D878
	private void HandleTortureDoorCloseTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_TortureDoorCloseTrigger.OnEnter -= this.HandleTortureDoorCloseTriggerOnEnter;
		this.m_TortureRoomLockout.Close();
		S13AudioManager.Instance.ToSnapshot("TMGAudioMixer", "mxs_alice_monologues", 1f);
		this.m_AliceCutsceneTrigger.OnEnter += this.HandleAliceCutsceneOnEnter;
		this.m_AliceCutsceneTrigger.SetActive(true);
	}

	// Token: 0x060004F8 RID: 1272 RVA: 0x0001F6E4 File Offset: 0x0001D8E4
	private void HandleAliceCutsceneOnEnter(object sender, EventArgs e)
	{
		this.m_AliceCutsceneTrigger.OnEnter -= this.HandleAliceCutsceneOnEnter;
		this.m_PiperAnimationController.SetTrigger("Dead");
		this.m_PiperLight.TurnOff();
		this.m_PiperTriggerSparks.Emit(30);
		this.m_PiperSparks.emission.enabled = false;
		this.m_TortureAudio.Stop();
		this.m_TortureAudio.volume = 0f;
		GameManager.Instance.AudioManager.Play(this.m_TortureEndClip, AudioObjectType.SOUND_EFFECT, 0, false).OnComplete += this.HandleTortureEndOnComplete;
	}

	// Token: 0x060004F9 RID: 1273 RVA: 0x0001F788 File Offset: 0x0001D988
	private void HandleTortureEndOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleTortureEndOnComplete;
		GameManager.Instance.AudioManager.Play(this.m_MonologueMusic, AudioObjectType.MUSIC, 0, false);
		this.m_AliceController.OnPressed += this.HandleAliceControllerOnPressed;
		this.m_AliceController.Activate();
		for (int i = 0; i < this.m_AliceMonologueClips.Length; i++)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AliceMonologueClips[i], SubtitleConstants.DIALOGUE_CH3_ALICE_MAIN_MONOLOGUE[i], true));
		}
	}

	// Token: 0x060004FA RID: 1274 RVA: 0x0001F81C File Offset: 0x0001DA1C
	private void HandleAliceControllerOnPressed(object sender, EventArgs e)
	{
		this.m_AliceController.OnPressed -= this.HandleAliceControllerOnPressed;
		Sequence sequence = DOTween.Sequence();
		float num = 0.25f;
		float num2 = 0.5f;
		GameManager.Instance.AudioManager.Play(this.m_AliceControllerButtonClip, AudioObjectType.SOUND_EFFECT, 0, false);
		for (int i = 0; i < this.m_WindowShutters.Count; i++)
		{
			Transform transform = this.m_WindowShutters[i];
			sequence.InsertCallback(num, delegate
			{
				GameManager.Instance.AudioManager.Play(this.m_GateCloseClip, AudioObjectType.SOUND_EFFECT, 0, false);
			});
			sequence.Insert(num, transform.DOLocalMoveY(transform.localPosition.y - 15f, num2, false).SetEase(Ease.Linear));
			num += num2 / 2f;
		}
		sequence.OnComplete(new TweenCallback(this.ShuttersOnComplete));
	}

	// Token: 0x060004FB RID: 1275 RVA: 0x0001F8EC File Offset: 0x0001DAEC
	private void ShuttersOnComplete()
	{
		this.m_TortureAudio.Play();
		this.m_TortureAudio.DOFade(1f, 0.75f);
		this.m_TortureRoomLockout.Open();
		S13AudioManager.Instance.ToSnapshot("TMGAudioMixer", "mxs_base", 1f);
		this.m_LiftController.EnableBoris();
		this.m_LiftController.CloseLift();
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_17", "OBJECTIVES/CH3_OBJECTIVE_17_TIP", 4f, false, 0f));
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.AliceLairObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		this.m_LeaveTrigger.SetActive(true);
		this.m_LeaveTrigger.OnEnter += this.HandleLeaveTriggerOnEnter;
	}

	// Token: 0x060004FC RID: 1276 RVA: 0x0001F9D0 File Offset: 0x0001DBD0
	private void HandleLeaveTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_LeaveTrigger.OnEnter -= this.HandleLeaveTriggerOnEnter;
		this.m_LairEntrance.OnClose += this.HandleGateCloseOnComplete;
		this.m_LairEntrance.Close();
	}

	// Token: 0x060004FD RID: 1277 RVA: 0x0001FA0B File Offset: 0x0001DC0B
	private void HandleGateCloseOnComplete(object sender, EventArgs e)
	{
		this.m_LairEntrance.OnClose -= this.HandleGateCloseOnComplete;
		this.m_StairwellController.UnlockAllFloors();
		this.m_LiftController.EnableLift();
		base.SendOnComplete();
	}

	// Token: 0x060004FE RID: 1278 RVA: 0x0001FA40 File Offset: 0x0001DC40
	protected override void OnDisposed()
	{
		this.m_AliceLiftDeadBodiesClips = null;
		this.m_AliceMonologueClips = null;
		this.m_HorrorCue = null;
		this.m_TortureEndClip = null;
		this.m_MonologueMusic = null;
		this.m_BeautyMusic = null;
		this.m_AliceControllerButtonClip = null;
		this.m_GateCloseClip = null;
		this.m_GateOpenClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000467 RID: 1127
	[Header("<Controllers>")]
	[SerializeField]
	private CH3LiftController m_LiftController;

	// Token: 0x04000468 RID: 1128
	[SerializeField]
	private CH3StairwellController m_StairwellController;

	// Token: 0x04000469 RID: 1129
	[Header("Objective: Get Out Of The Lift!")]
	[SerializeField]
	private EventTrigger m_BorisExitLiftTrigger;

	// Token: 0x0400046A RID: 1130
	[SerializeField]
	private EventTrigger m_LiftExitTrigger;

	// Token: 0x0400046B RID: 1131
	[SerializeField]
	private WaypointList m_ExitLiftPath;

	// Token: 0x0400046C RID: 1132
	[SerializeField]
	private WaypointList m_AliceLairPath;

	// Token: 0x0400046D RID: 1133
	[Header("Objective: Enter The Lair!")]
	[SerializeField]
	private GenericDoorController m_LairEntrance;

	// Token: 0x0400046E RID: 1134
	[SerializeField]
	private EventTrigger m_EntranceTrigger;

	// Token: 0x0400046F RID: 1135
	[SerializeField]
	private EventTrigger m_LeaveTrigger;

	// Token: 0x04000470 RID: 1136
	[SerializeField]
	private WaypointList m_BodyRoomPath;

	// Token: 0x04000471 RID: 1137
	[Header("Boris Meets Boris")]
	[SerializeField]
	private EventTrigger m_BodyRoomTrigger;

	// Token: 0x04000472 RID: 1138
	[SerializeField]
	private EventTrigger m_TortureRoomTrigger;

	// Token: 0x04000473 RID: 1139
	[SerializeField]
	private GenericDoorController m_TortureRoomEntrance;

	// Token: 0x04000474 RID: 1140
	[SerializeField]
	private EventTrigger m_AliceDeadBodiesTrigger;

	// Token: 0x04000475 RID: 1141
	[SerializeField]
	private EventTrigger m_WalkTrigger;

	// Token: 0x04000476 RID: 1142
	[SerializeField]
	private EventTrigger m_HorrorCueTrigger;

	// Token: 0x04000477 RID: 1143
	[SerializeField]
	private Transform m_DeadBorisHeadPosition;

	// Token: 0x04000478 RID: 1144
	[Header("Alice Cutscene")]
	[SerializeField]
	private CH3AliceButtonController m_AliceController;

	// Token: 0x04000479 RID: 1145
	[SerializeField]
	private AudioSource m_TortureAudio;

	// Token: 0x0400047A RID: 1146
	[SerializeField]
	private EventTrigger m_TortureDoorCloseTrigger;

	// Token: 0x0400047B RID: 1147
	[SerializeField]
	private LightFlicker m_PiperLight;

	// Token: 0x0400047C RID: 1148
	[SerializeField]
	private ParticleSystem m_PiperSparks;

	// Token: 0x0400047D RID: 1149
	[SerializeField]
	private ParticleSystem m_PiperTriggerSparks;

	// Token: 0x0400047E RID: 1150
	[SerializeField]
	private Animator m_AnimationController;

	// Token: 0x0400047F RID: 1151
	[SerializeField]
	private Animator m_PiperAnimationController;

	// Token: 0x04000480 RID: 1152
	[SerializeField]
	private GenericDoorController m_TortureRoomLockout;

	// Token: 0x04000481 RID: 1153
	[SerializeField]
	private GameObject m_Alice;

	// Token: 0x04000482 RID: 1154
	[SerializeField]
	private EventTrigger m_AliceCutsceneTrigger;

	// Token: 0x04000483 RID: 1155
	[SerializeField]
	private List<Transform> m_WindowShutters;

	// Token: 0x04000484 RID: 1156
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform[] m_CheatPoints;

	// Token: 0x04000485 RID: 1157
	private int m_CurrentCheatPoint;

	// Token: 0x04000486 RID: 1158
	private AudioClip[] m_AliceMonologueClips;

	// Token: 0x04000487 RID: 1159
	private AudioClip[] m_AliceLiftDeadBodiesClips;

	// Token: 0x04000488 RID: 1160
	private AudioClip m_HorrorCue;

	// Token: 0x04000489 RID: 1161
	private AudioClip m_TortureEndClip;

	// Token: 0x0400048A RID: 1162
	private AudioClip m_MonologueMusic;

	// Token: 0x0400048B RID: 1163
	private AudioClip m_BeautyMusic;

	// Token: 0x0400048C RID: 1164
	private AudioClip m_AliceControllerButtonClip;

	// Token: 0x0400048D RID: 1165
	private AudioClip m_GateOpenClip;

	// Token: 0x0400048E RID: 1166
	private AudioClip m_GateCloseClip;
}
