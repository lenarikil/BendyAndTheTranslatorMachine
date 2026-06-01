using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using TMG.Controls;
using UnityEngine;

// Token: 0x02000048 RID: 72
public class CH1BendyFinaleController : BaseController
{
	// Token: 0x060002BC RID: 700 RVA: 0x0000FA5F File Offset: 0x0000DC5F
	public override void Init()
	{
		base.Init();
		this.m_LightFixtureControllers = Object.FindObjectsOfType<LightFixtureController>();
		this.m_LightControllers = Object.FindObjectsOfType<LightController>();
	}

	// Token: 0x060002BD RID: 701 RVA: 0x0000FA80 File Offset: 0x0000DC80
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_MusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/MUS_Little_Devil_Darling_Remastered");
		this.m_JumpscareClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_ChapterOneBendyAppears");
		this.m_HenryBClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH1/Henry/DIA_CH1_HENRY_LAND");
		this.m_TumbleDownClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Tumble_Down_Shaft_01");
		this.m_BodyFallClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Tumble_Down_Shaft_Body_Fall_01");
		this.m_SplashClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Splash_01");
		this.m_SketchesMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH1/MUS_DownWhereMonstersLive");
		this.m_HenryBodyFallClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Henry_Body_Fall_01");
		this.m_InkFinale.SetActive(false);
		this.m_Barricade.SetActive(false);
		this.m_BnedyEventTrigger.SetActive(false);
		this.m_ExitEventTrigger.SetActive(false);
		this.m_GateEventTrigger.SetActive(false);
		this.m_HenryGateDoor.ForceOpen();
		this.m_GateBent_01.SetActive(false);
		this.m_GateBent_02.SetActive(false);
		for (int i = 0; i < this.m_BasementLights.Count; i++)
		{
			this.m_BasementLights[i].SetActive(false);
		}
		for (int j = 0; j < this.m_CH1FinaleMaterials.Count; j++)
		{
			this.m_CH1FinaleMaterials[j].SetFloat("_Cutout", 0f);
		}
		for (int k = 0; k < this.m_GameObjectsToActive.Count; k++)
		{
			this.m_GameObjectsToActive[k].SetActive(false);
		}
		for (int l = 0; l < this.m_GameObjectsToDisable.Count; l++)
		{
			this.m_GameObjectsToDisable[l].SetActive(true);
		}
		foreach (object obj in this.m_BrokenPlanksParent)
		{
			Rigidbody component = ((Transform)obj).GetComponent<Rigidbody>();
			if (component != null)
			{
				this.m_BrokenPlanks.Add(component);
			}
		}
		this.m_FallingEventTrigger.SetActive(false);
	}

	// Token: 0x060002BE RID: 702 RVA: 0x0000FCB8 File Offset: 0x0000DEB8
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.BendyChaseObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		DOTweenUtil.DOAmbientLightColor(0.75f, 2f, null);
		this.m_Barricade.SetActive(true);
		this.m_BnedyEventTrigger.OnEnter += this.HandleBendyEventTriggerOnEnter;
		this.m_BnedyEventTrigger.OnExit += this.HandleBendyEventTriggerOnExit;
		this.m_BnedyEventTrigger.SetActive(true);
	}

	// Token: 0x060002BF RID: 703 RVA: 0x0000FD44 File Offset: 0x0000DF44
	private void Update()
	{
		if (this.m_ShowRunTutorial && PlayerInput.Run())
		{
			GameManager.Instance.HideTutorial();
			this.m_ShowRunTutorial = false;
		}
		if (!this.m_CanScare)
		{
			return;
		}
		if (this.m_InkMachineMeshRenderer.isVisible)
		{
			this.m_BnedyEventTrigger.OnEnter -= this.HandleBendyEventTriggerOnEnter;
			this.m_BnedyEventTrigger.OnExit -= this.HandleBendyEventTriggerOnExit;
			this.m_BnedyEventTrigger.Dispose();
			this.m_InkMachineMeshRenderer.enabled = false;
			this.m_CanScare = false;
			this.m_HasEffects = true;
			Sequence sequence = DOTween.Sequence();
			float num = 0f;
			sequence.InsertCallback(num, new TweenCallback(this.ActualActivate));
			sequence.InsertCallback(num + 2f, delegate
			{
				this.m_Music = GameManager.Instance.AudioManager.Play(this.m_MusicClip, AudioObjectType.MUSIC, -1, false);
			});
			Transform transform = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
			GameManager.Instance.Player.GoToAndLookAt(this.m_HenryFallLocation);
			sequence.InsertCallback(num, delegate
			{
				GameManager.Instance.GameCamera.transform.DOShakePosition(3f, 0.6f, 15, 90f, false, true);
			});
			sequence.Insert(num, transform.DOLookAt(this.m_BendyLookAt.position, 0.2f, AxisConstraint.None, null).SetEase(Ease.Linear));
			num += 0.4f;
			sequence.Insert(num, transform.DOMoveX(this.m_HenryFallLocation.position.x, 0.5f, false).SetEase(Ease.Linear));
			sequence.Insert(num, transform.DOMoveZ(this.m_HenryFallLocation.position.z, 0.5f, false).SetEase(Ease.Linear));
			num += 0.35f;
			sequence.Insert(num, transform.DOMoveY(this.m_HenryFallLocation.position.y - 2f, 0.15f, false).SetEase(Ease.Linear));
			sequence.InsertCallback(num + 0.15f, delegate
			{
				GameManager.Instance.AudioManager.Play(this.m_HenryBodyFallClip, AudioObjectType.SOUND_EFFECT, 0, false);
			});
			sequence.Insert(num, transform.DORotate(new Vector3(-70f, -15f, 20f), 0.4f, RotateMode.Fast).SetEase(Ease.Linear));
			num += 0.75f;
			sequence.InsertCallback(num, delegate
			{
				this.m_BENDY.SetActive(false);
			});
			sequence.Insert(num, transform.DORotate(this.m_HenryFallLocation.eulerAngles, 1f, RotateMode.Fast).SetEase(Ease.InOutQuad));
			sequence.Insert(num, transform.DOMove(GameManager.Instance.Player.HeadContainer.position, 1f, false).SetEase(Ease.InOutQuad));
			sequence.InsertCallback(num + 1f, delegate
			{
				GameManager.Instance.GameCamera.ExitFreeRoamCam();
				GameManager.Instance.Player.SetLock(false, false);
				GameManager.Instance.ShowTutorial(new TutorialDataVO("Tutorial/TUTORIAL_RUN"));
				this.m_ShowRunTutorial = true;
			});
			num += 1.5f;
			sequence.InsertCallback(num, delegate
			{
				GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH1_OBJ_06", string.Empty, 2f, false, 1.75f));
			});
		}
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x00010023 File Offset: 0x0000E223
	private void LateUpdate()
	{
		if (!this.m_HasEffects)
		{
			return;
		}
		GameManager.Instance.InkEffectManager.SetPosition(GameManager.Instance.Player.transform.position);
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x00010051 File Offset: 0x0000E251
	private void HandleBendyEventTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_CanScare = true;
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x0001005A File Offset: 0x0000E25A
	private void HandleBendyEventTriggerOnExit(object sender, EventArgs e)
	{
		this.m_CanScare = false;
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x00010064 File Offset: 0x0000E264
	private void ShakeCamera()
	{
		GameManager.Instance.GameCamera.transform.DOKill(false);
		GameManager.Instance.GameCamera.transform.DOShakePosition(0.4f, 1.2f, 18, 90f, false, true).SetEase(Ease.Linear).OnComplete(delegate
		{
			GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
		});
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x000100DC File Offset: 0x0000E2DC
	private void ActualActivate()
	{
		S13AudioManager.Instance.InvokeEvent("evt_bendy_appears", 0f);
		GameManager.Instance.AudioManager.Play(this.m_JumpscareClip, AudioObjectType.MUSIC, 0, false);
		this.m_EntranceDoor.Activate();
		this.m_HenryGateDoor.ForceClose();
		this.m_BENDY.SetActive(true);
		this.m_StobeLight.SetActive(false);
		this.m_InkFinale.SetActive(true);
		if (this.m_SammyRoomController != null)
		{
			this.m_SammyRoomController.ForceClose();
		}
		this.TurnOffLights();
		this.m_ProjectorController.ShutDown();
		this.m_SammysDoor.ForceClose();
		this.m_SammysDoor.Lock();
		this.ResetSequence();
		float num = 0.25f;
		for (int i = 0; i < this.m_CH1FinaleMaterials.Count; i++)
		{
			Material material = this.m_CH1FinaleMaterials[i];
			material.SetFloat("_Cutout", 0f);
			this.m_FinaleSequence.Insert(num, material.DOFloat(0.5f, "_Cutout", 3f).SetEase(Ease.InOutQuad));
		}
		num += 3.5f;
		this.m_FinaleSequence.Insert(num, this.m_InkRaise.DOLocalMoveY(2.15f, 30f, false).SetEase(Ease.InOutQuad));
		num += 10f;
		this.m_FinaleSequence.InsertCallback(num, delegate
		{
			this.m_InkRaise.GetChild(0).gameObject.tag = "DeepInk";
		});
		this.m_BendyCollapseObject.SetActive(true);
		for (int j = 0; j < this.m_CollapseTriggers.Count; j++)
		{
			this.m_CollapseTriggers[j].OnEnter += this.HandleColllapseTriggerEnter;
			this.m_CollapseTriggers[j].SetActive(true);
		}
		this.m_ExitEventTrigger.OnEnter += this.HandleExitEventTriggerOnEnter;
		this.m_ExitEventTrigger.SetActive(true);
		this.m_GateEventTrigger.OnEnter += this.HandleGateBenderOnEnter;
		this.m_GateEventTrigger.SetActive(true);
	}

	// Token: 0x060002C5 RID: 709 RVA: 0x000102E0 File Offset: 0x0000E4E0
	private void HandleGateBenderOnEnter(object sender, EventArgs e)
	{
		this.m_GateEventTrigger.OnEnter -= this.HandleGateBenderOnEnter;
		Sequence sequence = DOTween.Sequence();
		sequence.InsertCallback(0f, delegate
		{
			this.m_HallwayDoor.Close();
		});
		sequence.InsertCallback(0.8f, delegate
		{
			this.ShakeCamera();
			S13AudioManager.Instance.PlayAudio("sfx_ink_bursts");
			this.m_HallwayDoor.gameObject.SetActive(false);
			this.m_GateBent_01.SetActive(true);
			this.m_GateSpew_01.SetActive(true);
		});
		sequence.InsertCallback(2f, delegate
		{
			this.ShakeCamera();
			S13AudioManager.Instance.PlayAudio("sfx_ink_bursts");
			this.m_GateBent_01.SetActive(false);
			this.m_GateBent_02.SetActive(true);
			this.m_GateSpew_02.SetActive(true);
		});
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x00010350 File Offset: 0x0000E550
	private void HandleColllapseTriggerEnter(object sender, EventArgs e)
	{
		EventTrigger eventTrigger = this.m_CollapseTriggers[this.m_CurrentColapseIndex];
		eventTrigger.OnEnter -= this.HandleColllapseTriggerEnter;
		eventTrigger.SetActive(false);
		this.ShakeCamera();
		CH1BendyFinaleController.CollapseSection collapseSection = this.m_CollapseSections[this.m_CurrentColapseIndex];
		S13AudioManager.Instance.PlayAudio("sfx_ink_bursts");
		if (collapseSection != null)
		{
			if (collapseSection.Collapse)
			{
				collapseSection.Collapse.SetActive(true);
			}
			if (collapseSection.AudioClip != null)
			{
				GameManager.Instance.AudioManager.PlayAtPosition(collapseSection.AudioClip, eventTrigger.transform.position + Vector3.up * 2f, AudioObjectType.SOUND_EFFECT, 0, false, null);
			}
			if (collapseSection.Ceilings != null && collapseSection.Ceilings.Length != 0)
			{
				for (int i = 0; i < collapseSection.Ceilings.Length; i++)
				{
					collapseSection.Ceilings[i].Activate();
				}
			}
		}
		this.m_CurrentColapseIndex++;
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x00010454 File Offset: 0x0000E654
	private void HandleExitEventTriggerOnEnter(object sender, EventArgs e)
	{
		if (this.m_Music != null)
		{
			this.m_Music.AudioSource.DOFade(0f, 1.5f).OnComplete(delegate
			{
				this.m_Music.Clear();
				this.m_Music = null;
			});
		}
		if (this.m_InkFlowLoop != null)
		{
			this.m_InkFlowLoop.AudioSource.DOFade(0f, 1f).OnComplete(delegate
			{
				this.m_InkFlowLoop.Clear();
				this.m_InkFlowLoop = null;
			});
		}
		this.m_HasEffects = false;
		this.BreakFloor();
		this.m_FallingEventTrigger.SetActive(true);
		this.m_FallingEventTrigger.OnEnter += this.HandleOnFallingEventTriggerOnEnter;
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x00010508 File Offset: 0x0000E708
	private void BreakFloor()
	{
		S13AudioManager.Instance.InvokeEvent("evt_floor_caves_in", 0f);
		for (int i = 0; i < this.m_GameObjectsToActive.Count; i++)
		{
			this.m_GameObjectsToActive[i].SetActive(true);
		}
		for (int j = 0; j < this.m_GameObjectsToDisable.Count; j++)
		{
			this.m_GameObjectsToDisable[j].SetActive(false);
		}
		for (int k = 0; k < this.m_BrokenPlanks.Count; k++)
		{
			this.m_BrokenPlanks[k].AddExplosionForce(1000f, this.m_ExplosionForcePosition.position, 10f);
		}
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x000105B8 File Offset: 0x0000E7B8
	private void HandleOnFallingEventTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_FallingEventTrigger.OnEnter -= this.HandleOnFallingEventTriggerOnEnter;
		GameManager.Instance.AudioManager.Play(this.m_TumbleDownClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_InkMachineController.Dispose();
		this.DOFall().OnComplete(new TweenCallback(this.Complete));
	}

	// Token: 0x060002CA RID: 714 RVA: 0x00010618 File Offset: 0x0000E818
	private void TurnOffLights()
	{
		for (int i = 0; i < this.m_LightFixtureControllers.Length; i++)
		{
			this.m_LightFixtureControllers[i].TurnOff();
		}
		for (int j = 0; j < this.m_LightControllers.Length; j++)
		{
			this.m_LightControllers[j].TurnOff();
		}
		for (int k = 0; k < this.m_Lights.Count; k++)
		{
			this.m_Lights[k].SetActive(false);
		}
		for (int l = 0; l < this.m_BasementLights.Count; l++)
		{
			this.m_BasementLights[l].SetActive(true);
		}
	}

	// Token: 0x060002CB RID: 715 RVA: 0x000106B8 File Offset: 0x0000E8B8
	private Sequence DOFall()
	{
		Sequence sequence = DOTween.Sequence();
		this.m_FreeRoamCam = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		GameManager.Instance.Player.GoToAndLookAt(this.m_FallPoint);
		Vector3 vector = GameManager.Instance.Player.HeadContainer.position - Vector3.up * 0.25f;
		sequence.Insert(0f, this.m_FreeRoamCam.DOMove(vector, 2f, false).SetEase(Ease.Linear));
		sequence.Insert(0f, this.m_FreeRoamCam.DORotate(new Vector3(-90f, 0f, 90f), 1f, RotateMode.Fast).SetEase(Ease.InBack));
		sequence.Insert(1f, this.m_FreeRoamCam.DORotate(new Vector3(-90f, 0f, 180f), 1f, RotateMode.Fast).SetEase(Ease.OutQuad));
		sequence.InsertCallback(2f, new TweenCallback(this.OnLanding));
		sequence.Insert(2f, this.m_FreeRoamCam.DORotate(this.m_FallPoint.eulerAngles, 0.5f, RotateMode.Fast).SetEase(Ease.OutElastic));
		sequence.Insert(2f, this.m_FreeRoamCam.DOShakePosition(0.5f, 5f, 15, 90f, false, true).SetEase(Ease.Linear));
		sequence.Insert(2f, this.m_FreeRoamCam.DOMoveY(GameManager.Instance.Player.HeadContainer.position.y, 0.5f, false).SetEase(Ease.OutQuad));
		return sequence;
	}

	// Token: 0x060002CC RID: 716 RVA: 0x00010864 File Offset: 0x0000EA64
	private void OnLanding()
	{
		GameManager.Instance.ShowHurtBorder(true);
		GameManager.Instance.AudioManager.Play(this.m_HenryBClip, AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.AudioManager.Play(this.m_BodyFallClip, AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.AudioManager.Play(this.m_SplashClip, AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.AudioManager.Play(this.m_SketchesMusic, AudioObjectType.MUSIC, 0, false);
		GameManager.Instance.Player.SetSlowed(false);
		GameManager.Instance.InkEffectManager.SetActive(false, false);
	}

	// Token: 0x060002CD RID: 717 RVA: 0x00010904 File Offset: 0x0000EB04
	private void Complete()
	{
		GameManager.Instance.GameCamera.ExitFreeRoamCam();
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.HELLO_BENDY);
		GameManager.Instance.HideTutorial();
		GameManager.Instance.GameData.CurrentSaveFile.CH1Data.BendyChaseObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x060002CE RID: 718 RVA: 0x00010970 File Offset: 0x0000EB70
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_FinaleSequence = DOTween.Sequence();
	}

	// Token: 0x060002CF RID: 719 RVA: 0x00010983 File Offset: 0x0000EB83
	private void KillSequence()
	{
		if (this.m_FinaleSequence != null)
		{
			this.m_FinaleSequence.Kill(false);
			this.m_FinaleSequence = null;
		}
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x000109A0 File Offset: 0x0000EBA0
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH1_save_point_05", 0f);
		this.TurnOffLights();
		this.m_HenryGateDoor.ForceClose();
		for (int i = 0; i < this.m_GameObjectsToActive.Count; i++)
		{
			this.m_GameObjectsToActive[i].SetActive(true);
		}
		for (int j = 0; j < this.m_GameObjectsToDisable.Count; j++)
		{
			this.m_GameObjectsToDisable[j].SetActive(false);
		}
		this.m_BENDY.SetActive(false);
		this.m_StobeLight.SetActive(false);
		this.m_InkFinale.SetActive(true);
		this.m_ProjectorController.ShutDown();
		for (int k = 0; k < this.m_CH1FinaleMaterials.Count; k++)
		{
			this.m_CH1FinaleMaterials[k].SetFloat("_Cutout", 0.5f);
		}
		GameManager.Instance.HideTutorial();
		base.SendOnComplete();
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x00010A94 File Offset: 0x0000EC94
	protected override void OnDisposed()
	{
		this.KillSequence();
		if (this.m_BnedyEventTrigger)
		{
			this.m_BnedyEventTrigger.OnEnter -= this.HandleBendyEventTriggerOnEnter;
			this.m_BnedyEventTrigger.OnExit -= this.HandleBendyEventTriggerOnExit;
		}
		if (this.m_ExitEventTrigger)
		{
			this.m_ExitEventTrigger.OnEnter -= this.HandleExitEventTriggerOnEnter;
		}
		if (this.m_FallingEventTrigger)
		{
			this.m_FallingEventTrigger.OnEnter -= this.HandleOnFallingEventTriggerOnEnter;
		}
		if (this.m_BrokenPlanks != null)
		{
			this.m_BrokenPlanks.Clear();
			this.m_BrokenPlanks = null;
		}
		this.m_LightFixtureControllers = null;
		this.m_LightControllers = null;
		this.m_Music = null;
		this.m_InkFlowLoop = null;
		this.m_JumpscareClip = null;
		this.m_MusicClip = null;
		this.m_HenryBClip = null;
		this.m_TumbleDownClip = null;
		this.m_BodyFallClip = null;
		this.m_SplashClip = null;
		this.m_SketchesMusic = null;
		base.OnDisposed();
	}

	// Token: 0x04000205 RID: 517
	private const string CUTOUT = "_Cutout";

	// Token: 0x04000206 RID: 518
	[Header("<Initializers>")]
	[SerializeField]
	private GameObject m_Barricade;

	// Token: 0x04000207 RID: 519
	[SerializeField]
	private GenericDoorController m_HenryGateDoor;

	// Token: 0x04000208 RID: 520
	[Header("<Bendy Jumpscare>")]
	[SerializeField]
	private Transform m_BendyLookAt;

	// Token: 0x04000209 RID: 521
	[SerializeField]
	private EventTrigger m_BnedyEventTrigger;

	// Token: 0x0400020A RID: 522
	[SerializeField]
	private GameObject m_BENDY;

	// Token: 0x0400020B RID: 523
	[SerializeField]
	private MeshRenderer m_InkMachineMeshRenderer;

	// Token: 0x0400020C RID: 524
	[SerializeField]
	private Transform m_HenryFallLocation;

	// Token: 0x0400020D RID: 525
	[SerializeField]
	private Transform m_InkRaise;

	// Token: 0x0400020E RID: 526
	[Header("GameObjects")]
	[SerializeField]
	private GameObject m_InkFinale;

	// Token: 0x0400020F RID: 527
	[SerializeField]
	private GameObject m_StobeLight;

	// Token: 0x04000210 RID: 528
	[Header("Sammys Room")]
	[SerializeField]
	private CH1GeneralController m_ProjectorController;

	// Token: 0x04000211 RID: 529
	[Header("<Lighting>")]
	[SerializeField]
	private List<GameObject> m_Lights;

	// Token: 0x04000212 RID: 530
	[SerializeField]
	private List<GameObject> m_BasementLights;

	// Token: 0x04000213 RID: 531
	[Header("Door")]
	[SerializeField]
	private CH1SammysRoomController m_SammyRoomController;

	// Token: 0x04000214 RID: 532
	[SerializeField]
	private BaseDoorController m_SammysDoor;

	// Token: 0x04000215 RID: 533
	[SerializeField]
	private GenericDoorController m_HallwayDoor;

	// Token: 0x04000216 RID: 534
	[Header("Exit")]
	[SerializeField]
	private EventTrigger m_ExitEventTrigger;

	// Token: 0x04000217 RID: 535
	[SerializeField]
	private CH1EntranceDoor m_EntranceDoor;

	// Token: 0x04000218 RID: 536
	[Header("Materials")]
	[SerializeField]
	private List<Material> m_CH1FinaleMaterials;

	// Token: 0x04000219 RID: 537
	[Header("<Fake Floor>")]
	[SerializeField]
	private InkMachineController m_InkMachineController;

	// Token: 0x0400021A RID: 538
	[Header("GameObjects")]
	[SerializeField]
	private List<GameObject> m_GameObjectsToActive;

	// Token: 0x0400021B RID: 539
	[SerializeField]
	private List<GameObject> m_GameObjectsToDisable;

	// Token: 0x0400021C RID: 540
	[Header("Transforms")]
	[SerializeField]
	private Transform m_BrokenPlanksParent;

	// Token: 0x0400021D RID: 541
	[SerializeField]
	private Transform m_ExplosionForcePosition;

	// Token: 0x0400021E RID: 542
	[Header("Event Triggers")]
	[SerializeField]
	private EventTrigger m_FallingEventTrigger;

	// Token: 0x0400021F RID: 543
	[Header("Collapse Triggers")]
	[SerializeField]
	private List<EventTrigger> m_CollapseTriggers;

	// Token: 0x04000220 RID: 544
	[Header("Collapse Objects")]
	[SerializeField]
	private GameObject m_BendyCollapseObject;

	// Token: 0x04000221 RID: 545
	[SerializeField]
	private List<CH1BendyFinaleController.CollapseSection> m_CollapseSections;

	// Token: 0x04000222 RID: 546
	[Header("GateDoor")]
	[SerializeField]
	private EventTrigger m_GateEventTrigger;

	// Token: 0x04000223 RID: 547
	[SerializeField]
	private GameObject m_GateBent_01;

	// Token: 0x04000224 RID: 548
	[SerializeField]
	private GameObject m_GateBent_02;

	// Token: 0x04000225 RID: 549
	[SerializeField]
	private GameObject m_GateSpew_01;

	// Token: 0x04000226 RID: 550
	[SerializeField]
	private GameObject m_GateSpew_02;

	// Token: 0x04000227 RID: 551
	[SerializeField]
	private Transform m_FallPoint;

	// Token: 0x04000228 RID: 552
	[Header("DEV CHEATS")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x04000229 RID: 553
	private Transform m_FreeRoamCam;

	// Token: 0x0400022A RID: 554
	private List<Rigidbody> m_BrokenPlanks = new List<Rigidbody>();

	// Token: 0x0400022B RID: 555
	private LightFixtureController[] m_LightFixtureControllers;

	// Token: 0x0400022C RID: 556
	private LightController[] m_LightControllers;

	// Token: 0x0400022D RID: 557
	private AudioClip m_JumpscareClip;

	// Token: 0x0400022E RID: 558
	private AudioClip m_MusicClip;

	// Token: 0x0400022F RID: 559
	private AudioClip m_HenryBClip;

	// Token: 0x04000230 RID: 560
	private AudioClip m_TumbleDownClip;

	// Token: 0x04000231 RID: 561
	private AudioClip m_BodyFallClip;

	// Token: 0x04000232 RID: 562
	private AudioClip m_SplashClip;

	// Token: 0x04000233 RID: 563
	private AudioClip m_SketchesMusic;

	// Token: 0x04000234 RID: 564
	private AudioClip m_HenryBodyFallClip;

	// Token: 0x04000235 RID: 565
	private AudioObject m_Music;

	// Token: 0x04000236 RID: 566
	private AudioObject m_InkFlowLoop;

	// Token: 0x04000237 RID: 567
	private Sequence m_FinaleSequence;

	// Token: 0x04000238 RID: 568
	private bool m_CanScare;

	// Token: 0x04000239 RID: 569
	private bool m_HasEffects;

	// Token: 0x0400023A RID: 570
	private bool m_ShowRunTutorial;

	// Token: 0x0400023B RID: 571
	private int m_CurrentColapseIndex;

	// Token: 0x02000501 RID: 1281
	[Serializable]
	private class CollapseSection
	{
		// Token: 0x0400209C RID: 8348
		public AudioClip AudioClip;

		// Token: 0x0400209D RID: 8349
		public GameObject Collapse;

		// Token: 0x0400209E RID: 8350
		public CollapsableCeiling[] Ceilings;
	}
}
