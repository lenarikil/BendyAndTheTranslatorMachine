using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x02000086 RID: 134
public class CH3LiftEntranceController : BaseController
{
	// Token: 0x060005FA RID: 1530 RVA: 0x00026CE0 File Offset: 0x00024EE0
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Boris = GameManager.Instance.CharacterManager.Boris;
		this.m_PiperMusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH3/MUS_CH3_whoslaughingnow");
		this.m_OldFriendsClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH3/MUS_CH3_oldfriendsnewfaces");
		this.m_PiperJumpscareClip = GameManager.Instance.GetAudioClip("Audio/SFX/Characters/ButcherGang/CH3_BUTCHER_GANG_JUMPSCARE");
		this.m_JumpscarePaperClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_piperrippingthroughposter");
		this.m_HenryClipCH3_20 = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Henry/ch3_henry_20_twoleversatonce");
		this.m_HenryClipCH3_21 = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Henry/ch3_henry_21_yougetthisoneillfindtheother");
		this.m_MainPowerTurnOnClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Mainr_Power_Lever_Turn_On_01");
		this.m_BorisGoTrigger.SetActive(false);
		this.m_DialogueTrigger.SetActive(false);
		this.m_Lever.SetActive(false);
		this.m_InkMachineTrigger.SetActive(false);
		this.m_InkMachineLoop.gameObject.SetActive(false);
		this.m_Piper.gameObject.SetActive(false);
		this.m_Cables.material.SetFloat("_Shimmer", 0f);
	}

	// Token: 0x060005FB RID: 1531 RVA: 0x00026E07 File Offset: 0x00025007
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PosterPiperObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x060005FC RID: 1532 RVA: 0x00026E38 File Offset: 0x00025038
	private void InternalActivate()
	{
		this.m_DialogueTrigger.OnEnter += this.HandleDialogueTriggerOnEnter;
		this.m_DialogueTrigger.SetActive(true);
		this.m_Boris.OnWaypointComplete += this.HandleBorisLeverNodeOnComplete;
		this.m_Boris.UpdateWaypointList(this.m_LeverPath.Waypoints, false);
	}

	// Token: 0x060005FD RID: 1533 RVA: 0x00026E98 File Offset: 0x00025098
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH3_save_point_07", 0f);
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/OBJECTIVE_FIND_A_NEW_EXIT", string.Empty, 0f, false, 0f));
		for (int i = 0; i < this.m_Lights.Count; i++)
		{
			this.m_Lights[i].TurnOff();
			this.m_Lights[i].enabled = false;
		}
		this.m_InkMachineLoop.gameObject.SetActive(true);
		this.m_InkMachineLoop.Activate();
		this.m_Piper.Dispose();
		for (int j = 0; j < this.m_Poster.Count; j++)
		{
			this.m_Poster[j].SetActive(!this.m_Poster[j].activeSelf);
		}
		this.m_Cables.material.SetFloat("_Shimmer", 0f);
		this.m_BorisLever.localEulerAngles += new Vector3(80f, 0f, 0f);
		this.m_Lever.transform.localEulerAngles += new Vector3(-80f, 0f, 0f);
		this.m_ClosedDoor.ForceOpen();
		this.m_Boris.StopWaypointPathing();
		this.m_Boris.transform.position = this.m_BorisLeverPulledPath.Waypoints[this.m_BorisLeverPulledPath.Waypoints.Count - 1].transform.position;
		base.SendOnComplete();
	}

	// Token: 0x060005FE RID: 1534 RVA: 0x00027048 File Offset: 0x00025248
	private void HandleBorisLeverNodeOnComplete(object sender, EventArgs e)
	{
		this.m_Boris.OnWaypointComplete -= this.HandleBorisLeverNodeOnComplete;
		this.m_Boris.StopWaypointPathing();
		this.m_LeverPath.Dispose();
		this.m_IsBorisReady = true;
		if (this.CheckReady())
		{
			this.EnableLever();
		}
	}

	// Token: 0x060005FF RID: 1535 RVA: 0x00027098 File Offset: 0x00025298
	private void HandleDialogueTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_DialogueTrigger.OnEnter -= this.HandleDialogueTriggerOnEnter;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClipCH3_20, "DIACH3/DIA_CH3_HENRY_16", false));
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClipCH3_21, "DIACH3/DIA_CH3_HENRY_17", false)).OnComplete += delegate(object _sender, EventArgs _e)
		{
			GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_14", "OBJECTIVES/CH3_OBJECTIVE_14_TIP", 4f, false, 0f));
		};
		this.m_Piper.OnActivate += this.HandlePiperTriggerOnEnter;
		this.m_Piper.OnDeath += this.HandlePiperOnDeath;
		this.m_Piper.gameObject.SetActive(true);
		this.m_InkMachineTrigger.OnEnter += this.HandleInkMachineTriggerOnEnter;
		this.m_InkMachineTrigger.SetActive(true);
	}

	// Token: 0x06000600 RID: 1536 RVA: 0x00027179 File Offset: 0x00025379
	private void HandleInkMachineTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_InkMachineTrigger.OnEnter -= this.HandleInkMachineTriggerOnEnter;
		this.m_InkMachineLoop.gameObject.SetActive(true);
		this.m_InkMachineLoop.Activate();
	}

	// Token: 0x06000601 RID: 1537 RVA: 0x000271B0 File Offset: 0x000253B0
	private void HandlePiperTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_Piper.OnActivate -= this.HandlePiperTriggerOnEnter;
		this.m_Piper.SetStartingThought(AiThought.Idle);
		for (int i = 0; i < this.m_Poster.Count; i++)
		{
			this.m_Poster[i].SetActive(!this.m_Poster[i].activeSelf);
		}
		GameManager.Instance.AudioManager.Play(this.m_PiperJumpscareClip, AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.AudioManager.Play(this.m_JumpscarePaperClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_PiperMusic = GameManager.Instance.AudioManager.Play(this.m_PiperMusicClip, AudioObjectType.MUSIC, -1, false);
		this.m_Boris.SetCower(true);
	}

	// Token: 0x06000602 RID: 1538 RVA: 0x00027278 File Offset: 0x00025478
	private void HandlePiperOnDeath(object sender, EventArgs e)
	{
		this.m_Piper.OnDeath += this.HandlePiperOnDeath;
		this.m_PiperMusic.AudioSource.DOFade(0f, 1f).OnComplete(delegate
		{
			this.m_PiperMusic.Clear();
		});
		GameManager.Instance.AudioManager.Play(this.m_OldFriendsClip, AudioObjectType.MUSIC, 0, false);
		this.m_Boris.SetCower(false);
		this.m_IsPlayerReady = true;
		if (this.CheckReady())
		{
			this.EnableLever();
		}
	}

	// Token: 0x06000603 RID: 1539 RVA: 0x00027302 File Offset: 0x00025502
	private bool CheckReady()
	{
		return this.m_IsPlayerReady && this.m_IsBorisReady;
	}

	// Token: 0x06000604 RID: 1540 RVA: 0x00027314 File Offset: 0x00025514
	private void EnableLever()
	{
		this.m_Lever.SetActive(true);
		this.m_Lever.OnInteracted += this.HandleLeverOnInteracted;
	}

	// Token: 0x06000605 RID: 1541 RVA: 0x0002733C File Offset: 0x0002553C
	private void HandleLeverOnInteracted(object sender, EventArgs e)
	{
		this.m_Cables.material.SetFloat("_Shimmer", 1f);
		GameManager.Instance.AudioManager.Play(this.m_MainPowerTurnOnClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_BorisLever.DOLocalRotate(new Vector3(-80f, 0f, 0f), 0.5f, RotateMode.LocalAxisAdd).SetEase(Ease.OutBack);
		this.m_Lever.transform.DOLocalRotate(new Vector3(-80f, 0f, 0f), 0.5f, RotateMode.LocalAxisAdd).SetEase(Ease.OutBack).OnComplete(new TweenCallback(this.LeverOnComplete));
	}

	// Token: 0x06000606 RID: 1542 RVA: 0x000273EC File Offset: 0x000255EC
	private void LeverOnComplete()
	{
		for (int i = 0; i < this.m_Lights.Count; i++)
		{
			this.m_Lights[i].TurnOff();
			this.m_Lights[i].enabled = false;
		}
		this.m_ClosedDoor.Open();
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/OBJECTIVE_FIND_A_NEW_EXIT", string.Empty, 4f, false, 0f));
		this.m_Boris.OnWaypointComplete += this.HandleLeverPulledPathOnComplete;
		this.m_Boris.UpdateWaypointList(this.m_BorisLeverPulledPath.Waypoints, false);
		this.m_BorisGoTrigger.SetActive(true);
		this.m_BorisGoTrigger.OnEnter += this.HandleBorisGoTriggerOnEnter;
	}

	// Token: 0x06000607 RID: 1543 RVA: 0x000274B7 File Offset: 0x000256B7
	private void HandleLeverPulledPathOnComplete(object sender, EventArgs e)
	{
		this.m_Boris.OnWaypointComplete -= this.HandleLeverPulledPathOnComplete;
		this.m_BorisLeverPulledPath.Dispose();
		this.m_Boris.StopWaypointPathing();
	}

	// Token: 0x06000608 RID: 1544 RVA: 0x000274E8 File Offset: 0x000256E8
	private void HandleBorisGoTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_BorisGoTrigger.OnEnter -= this.HandleBorisGoTriggerOnEnter;
		this.m_Cables.material.SetFloat("_Shimmer", 0f);
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PosterPiperObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x06000609 RID: 1545 RVA: 0x0002755C File Offset: 0x0002575C
	protected override void OnDisposed()
	{
		this.m_PiperMusic = null;
		this.m_PiperMusicClip = null;
		this.m_OldFriendsClip = null;
		this.m_PiperJumpscareClip = null;
		this.m_JumpscarePaperClip = null;
		this.m_HenryClipCH3_20 = null;
		this.m_HenryClipCH3_21 = null;
		this.m_MainPowerTurnOnClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000582 RID: 1410
	[Header("<Controllers>")]
	[SerializeField]
	private BorisAi m_Boris;

	// Token: 0x04000583 RID: 1411
	[Header("Objective: Kill The Piper!")]
	[SerializeField]
	private PiperAi m_Piper;

	// Token: 0x04000584 RID: 1412
	[SerializeField]
	private EventTrigger m_DialogueTrigger;

	// Token: 0x04000585 RID: 1413
	[SerializeField]
	private Interactable m_Lever;

	// Token: 0x04000586 RID: 1414
	[SerializeField]
	private Transform m_BorisLever;

	// Token: 0x04000587 RID: 1415
	[SerializeField]
	private GenericDoorController m_ClosedDoor;

	// Token: 0x04000588 RID: 1416
	[SerializeField]
	private WaypointList m_LeverPath;

	// Token: 0x04000589 RID: 1417
	[SerializeField]
	private List<LightFlicker> m_Lights;

	// Token: 0x0400058A RID: 1418
	[SerializeField]
	private List<GameObject> m_Poster;

	// Token: 0x0400058B RID: 1419
	[SerializeField]
	private MeshRenderer m_Cables;

	// Token: 0x0400058C RID: 1420
	[Header("Objective: Get To The Lift!")]
	[SerializeField]
	private EventTrigger m_BorisGoTrigger;

	// Token: 0x0400058D RID: 1421
	[SerializeField]
	private WaypointList m_BorisLeverPulledPath;

	// Token: 0x0400058E RID: 1422
	[Header("Ink Machine!")]
	[SerializeField]
	private EventTrigger m_InkMachineTrigger;

	// Token: 0x0400058F RID: 1423
	[SerializeField]
	private InkMachineLoopController m_InkMachineLoop;

	// Token: 0x04000590 RID: 1424
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x04000591 RID: 1425
	private AudioObject m_PiperMusic;

	// Token: 0x04000592 RID: 1426
	private AudioClip m_PiperMusicClip;

	// Token: 0x04000593 RID: 1427
	private AudioClip m_OldFriendsClip;

	// Token: 0x04000594 RID: 1428
	private AudioClip m_PiperJumpscareClip;

	// Token: 0x04000595 RID: 1429
	private AudioClip m_JumpscarePaperClip;

	// Token: 0x04000596 RID: 1430
	private AudioClip m_HenryClipCH3_20;

	// Token: 0x04000597 RID: 1431
	private AudioClip m_HenryClipCH3_21;

	// Token: 0x04000598 RID: 1432
	private AudioClip m_MainPowerTurnOnClip;

	// Token: 0x04000599 RID: 1433
	private bool m_IsPlayerReady;

	// Token: 0x0400059A RID: 1434
	private bool m_IsBorisReady;
}
