using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x0200007F RID: 127
public class CH3DarkHallwayController : BaseController
{
	// Token: 0x0600058A RID: 1418 RVA: 0x00023C84 File Offset: 0x00021E84
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Boris = GameManager.Instance.CharacterManager.Boris;
		this.m_DarknessEntranceBlocker.SetActive(false);
		this.m_HandCrowbarDialogue.SetActive(false);
		this.m_DarkHallwayEnterLockedIn.SetActive(false);
		this.m_DarkHallwayExitLockedIn.SetActive(false);
		this.m_DuctCrawlingClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_runningoverhead");
		this.m_HenryDontBeScaredDialogueClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Henry/ch3_henry_30_dontbescaredboris");
		this.m_HenryDarkDialogueClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Henry/ch3_henry_08_lookslikeitsdarkupahead");
		this.m_FlashlightClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_flashlighturnon");
		this.m_VentCoverClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_borisventcover");
		this.m_BorisEnterVentClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_borisducts");
		this.m_HenryDidYouHearThatClip = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Henry/DidYouHearThat/");
		this.m_HenryDeadEndClip = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Henry/DeadEnd/");
		this.m_OpenedDoor.ForceOpen();
		this.m_ClosedDoor.ForceClose();
		this.m_HallwayDoor.ForceOpen();
	}

	// Token: 0x0600058B RID: 1419 RVA: 0x00023DA8 File Offset: 0x00021FA8
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.DarkHallwayObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.m_HallwayTrigger.OnEnter += this.HandleHallwayOnEnter;
		this.m_HallwayTrigger.OnExit += this.HandleHallwayOnExit;
		this.m_DoorCloseTrigger.SetActive(false);
		this.m_BorisTrigger.SetActive(false);
		this.m_HandCrowbarDialogue.SetActive(true);
		this.m_HandCrowbarDialogue.OnEnter += this.HandleHandoverDialogueOnEnter;
		this.m_Boris.OnWaypointComplete += this.HandleFirstWaypointOnComplete;
		this.m_Boris.UpdateWaypointList(this.m_BorisInitialPath.Waypoints, false);
	}

	// Token: 0x0600058C RID: 1420 RVA: 0x00023E74 File Offset: 0x00022074
	private void HandleHandoverDialogueOnEnter(object sender, EventArgs e)
	{
		this.m_HandCrowbarDialogue.OnEnter -= this.HandleHandoverDialogueOnEnter;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryDarkDialogueClip, "DIACH3/DIA_CH3_HENRY_08", false)).OnComplete += delegate(object _sender, EventArgs _e)
		{
			GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_07", "OBJECTIVES/CH3_OBJECTIVE_07_TIP", 4f, false, 0f));
			this.m_Flashlight.OnInteracted += this.HandleFlashlightOnInteracted;
			this.m_Flashlight.Activate();
		};
	}

	// Token: 0x0600058D RID: 1421 RVA: 0x00023EC4 File Offset: 0x000220C4
	private void HandleFirstWaypointOnComplete(object sender, EventArgs e)
	{
		this.m_Boris.OnWaypointComplete -= this.HandleFirstWaypointOnComplete;
		this.m_Boris.StopWaypointPathing();
		this.m_BorisInitialPath.Dispose();
	}

	// Token: 0x0600058E RID: 1422 RVA: 0x00023EF4 File Offset: 0x000220F4
	private void HandleFlashlightOnInteracted(object sender, EventArgs e)
	{
		this.m_Flashlight.OnInteracted -= this.HandleFlashlightOnInteracted;
		GameManager.Instance.AudioManager.Play(this.m_FlashlightClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_DarkenerCollider.enabled = false;
		this.m_Boris.OnWaypointComplete -= this.HandleFirstWaypointOnComplete;
		this.m_Boris.OnWaypointComplete += this.HandleDarknessWaypointOnComplete;
		this.m_Boris.AddToWaypointList(this.m_BorisDarknessPath.Waypoints, false);
		this.m_DarkHallwayEnterLockedIn.SetActive(true);
		this.m_DarkHallwayEnterLockedIn.OnEnter += this.HandleDarkHallwayEnterLockedInOnEnter;
		this.m_DuctCrawlingTrigger.SetActive(true);
		this.m_DuctCrawlingTrigger.OnEnter += this.HandleDuctCrawlingTriggerOnEnter;
	}

	// Token: 0x0600058F RID: 1423 RVA: 0x00023FC8 File Offset: 0x000221C8
	private void HandleDuctCrawlingTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_DuctCrawlingTrigger.OnEnter -= this.HandleDuctCrawlingTriggerOnEnter;
		this.m_Boris.LookAround();
		GameManager.Instance.AudioManager.Play(this.m_DuctCrawlingClip, AudioObjectType.SOUND_EFFECT, 0, false).OnComplete += this.HandleDuctAudioOnComplete;
	}

	// Token: 0x06000590 RID: 1424 RVA: 0x00024020 File Offset: 0x00022220
	private void HandleDuctAudioOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleDuctAudioOnComplete;
		for (int i = 0; i < this.m_HenryDidYouHearThatClip.Length; i++)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryDidYouHearThatClip[i], SubtitleConstants.DIA_CH3_HENRY_DID_YOU_HEAR_THAT[i], true));
		}
	}

	// Token: 0x06000591 RID: 1425 RVA: 0x00024078 File Offset: 0x00022278
	private void HandleDarknessWaypointOnComplete(object sender, EventArgs e)
	{
		this.m_Boris.OnWaypointComplete -= this.HandleDarknessWaypointOnComplete;
		this.m_Boris.StopWaypointPathing();
		this.m_IsBorisInDarkness = true;
		this.m_BorisDarknessPath.Dispose();
		if (this.m_BorisInitialPath != null)
		{
			this.m_BorisInitialPath.Dispose();
		}
		if (this.CheckInDarkness())
		{
			this.CloseDarknessDoor();
			return;
		}
	}

	// Token: 0x06000592 RID: 1426 RVA: 0x000240E4 File Offset: 0x000222E4
	private void HandleDarkHallwayEnterLockedInOnEnter(object sender, EventArgs e)
	{
		this.m_DarkHallwayEnterLockedIn.OnEnter -= this.HandleDarkHallwayEnterLockedInOnEnter;
		this.m_DarkHallwayEnterLockedIn.SetActive(false);
		this.m_IsPlayerInDarkness = true;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryDontBeScaredDialogueClip, "DIACH3/DIA_CH3_HENRY_30", false));
		if (this.CheckInDarkness())
		{
			this.CloseDarknessDoor();
			return;
		}
		this.m_DarkHallwayExitLockedIn.ResetTrigger();
		this.m_DarkHallwayExitLockedIn.SetActive(true);
		this.m_DarkHallwayExitLockedIn.OnEnter += this.HandleDarkHallwayExitLocedInOnEnter;
	}

	// Token: 0x06000593 RID: 1427 RVA: 0x00024174 File Offset: 0x00022374
	private void HandleDarkHallwayExitLocedInOnEnter(object sender, EventArgs e)
	{
		this.m_DarkHallwayExitLockedIn.OnEnter -= this.HandleDarkHallwayExitLocedInOnEnter;
		this.m_DarkHallwayExitLockedIn.SetActive(false);
		this.m_IsPlayerInDarkness = false;
		this.m_DarkHallwayEnterLockedIn.ResetTrigger();
		this.m_DarkHallwayEnterLockedIn.SetActive(true);
		this.m_DarkHallwayEnterLockedIn.OnEnter += this.HandleDarkHallwayEnterLockedInOnEnter;
	}

	// Token: 0x06000594 RID: 1428 RVA: 0x000241D9 File Offset: 0x000223D9
	private bool CheckInDarkness()
	{
		return this.m_IsPlayerInDarkness && this.m_IsBorisInDarkness;
	}

	// Token: 0x06000595 RID: 1429 RVA: 0x000241EC File Offset: 0x000223EC
	private void CloseDarknessDoor()
	{
		this.m_DarknessEntranceBlocker.SetActive(true);
		this.m_HallwayDoor.Close();
		this.m_Boris.StopWaypointPathing();
		this.m_Boris.SlowSpeeds();
		this.m_Boris.UpdateWaypointList(this.m_BorisDarknessHallwayPath.Waypoints, false);
		this.m_BorisTrigger.SetActive(true);
		this.m_BorisTrigger.OnEnter += this.HandleBorisTriggerOnEnter;
	}

	// Token: 0x06000596 RID: 1430 RVA: 0x00024260 File Offset: 0x00022460
	private void HandleBorisTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_BorisTrigger.OnEnter -= this.HandleBorisTriggerOnEnter;
		this.m_Boris.ResetSpeeds();
		this.borisVentPosition = this.m_BorisFinalPath.Waypoints[this.m_BorisFinalPath.Waypoints.Count - 1].transform.position;
		this.borisVentEuler = this.m_BorisFinalPath.Waypoints[this.m_BorisFinalPath.Waypoints.Count - 1].transform.eulerAngles;
		this.m_Boris.OnWaypointComplete += this.HandleBorisOnWaypointComplete;
		this.m_Boris.UpdateWaypointList(this.m_BorisFinalPath.Waypoints, false);
		this.m_DoorCloseTrigger.SetActive(true);
		this.m_DoorCloseTrigger.OnEnter += this.HandleDoorCloseTriggerOnEnter;
	}

	// Token: 0x06000597 RID: 1431 RVA: 0x00024344 File Offset: 0x00022544
	private void HandleDoorCloseTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_DoorCloseTrigger.OnEnter -= this.HandleDoorCloseTriggerOnEnter;
		this.CloseDoor();
	}

	// Token: 0x06000598 RID: 1432 RVA: 0x00024364 File Offset: 0x00022564
	private void HandleBorisOnWaypointComplete(object sender, EventArgs e)
	{
		this.m_Boris.OnWaypointComplete -= this.HandleBorisOnWaypointComplete;
		this.m_BorisFinalPath.Dispose();
		this.m_Boris.transform.position = this.borisVentPosition;
		this.m_Boris.transform.eulerAngles = this.borisVentEuler;
		this.m_Boris.StopLooking();
		for (int i = 0; i < this.m_HenryDeadEndClip.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryDeadEndClip[i], SubtitleConstants.DIA_CH3_HENRY_DEAD_END[i], true));
			if (i == 1)
			{
				audioObject.OnComplete += this.HandleDeadEndOnComplete;
			}
		}
	}

	// Token: 0x06000599 RID: 1433 RVA: 0x00024414 File Offset: 0x00022614
	private void HandleDeadEndOnComplete(object sender, EventArgs e)
	{
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_08", string.Empty, 4f, false, 0f));
		this.m_Boris.Interact.SetActive(true);
		this.m_Boris.Interact.OnInteracted += this.HandleBorisOnInteracted;
	}

	// Token: 0x0600059A RID: 1434 RVA: 0x00024477 File Offset: 0x00022677
	private void CloseDoor()
	{
		this.m_BlockerCollider.SetActive(true);
		this.m_OpenedDoor.OnClose += this.HandleOpenedDoorOnClosed;
		this.m_OpenedDoor.Close();
	}

	// Token: 0x0600059B RID: 1435 RVA: 0x000244A8 File Offset: 0x000226A8
	private void HandleOpenedDoorOnClosed(object sender, EventArgs e)
	{
		this.m_OpenedDoor.OnClose -= this.HandleOpenedDoorOnClosed;
		this.m_HallwayTrigger.OnEnter -= this.HandleHallwayOnEnter;
		this.m_HallwayTrigger.OnExit -= this.HandleHallwayOnExit;
		this.m_HallwayTrigger.Dispose();
	}

	// Token: 0x0600059C RID: 1436 RVA: 0x00024508 File Offset: 0x00022708
	private void HandleBorisOnInteracted(object sender, EventArgs e)
	{
		this.m_Boris.Interact.OnInteracted -= this.HandleBorisOnInteracted;
		this.m_Boris.Interact.SetActive(false);
		GameManager.Instance.Player.WeaponGameObject.transform.SetParent(this.m_BorisHandParent);
		GameManager.Instance.Player.WeaponGameObject.transform.localPosition = Vector3.zero;
		GameManager.Instance.Player.WeaponGameObject.transform.localEulerAngles = Vector3.zero;
		GameManager.Instance.Player.WeaponGameObject.layer = LayerMask.NameToLayer("IgnoreLight");
		foreach (object obj in GameManager.Instance.Player.WeaponGameObject.transform)
		{
			((Transform)obj).gameObject.layer = LayerMask.NameToLayer("IgnoreLight");
		}
		this.m_FlashlightToDestroy = GameManager.Instance.Player.WeaponGameObject;
		GameManager.Instance.Player.WeaponGameObject = null;
		float ventPosition = this.m_Vent.localPosition.y;
		GameManager.Instance.AudioManager.Play(this.m_VentCoverClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_Vent.DOLocalMoveY(ventPosition + 3.5f, 0.5f, false).SetDelay(0.75f).SetEase(Ease.InOutQuad)
			.OnComplete(delegate
			{
				this.m_Vent.DOLocalMoveY(ventPosition, 0.5f, false).SetDelay(7f).SetEase(Ease.InOutQuad);
				this.VentOpenOnComplete();
			});
	}

	// Token: 0x0600059D RID: 1437 RVA: 0x000246C4 File Offset: 0x000228C4
	private void VentOpenOnComplete()
	{
		this.m_Boris.EnterVent();
		GameManager.Instance.AudioManager.Play(this.m_BorisEnterVentClip, AudioObjectType.SOUND_EFFECT, 0, false).OnComplete += this.HandleBorisDuctAudioOnComplete;
	}

	// Token: 0x0600059E RID: 1438 RVA: 0x000246FC File Offset: 0x000228FC
	private void HandleBorisDuctAudioOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleBorisDuctAudioOnComplete;
		Object.Destroy(this.m_FlashlightToDestroy);
		this.m_ClosedDoor.Open();
		GameManager.Instance.GameCamera.transform.DOShakePosition(8f, 0.1f, 7, 90f, false, true).SetDelay(1f).OnComplete(delegate
		{
			GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
		});
		this.m_Boris.transform.position = this.m_BorisWarpPosition.position;
		Vector3 eulerAngles = this.m_BorisWarpPosition.eulerAngles;
		eulerAngles.x = 0f;
		eulerAngles.z = 0f;
		this.m_Boris.transform.eulerAngles = eulerAngles;
		this.m_Boris.ResetAll();
		this.m_Boris.LookAtPlayer();
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_09", string.Empty, 4f, false, 0f));
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.DarkHallwayObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x0600059F RID: 1439 RVA: 0x00024850 File Offset: 0x00022A50
	private void HandleHallwayOnEnter(object sender, EventArgs e)
	{
		DOTween.Kill(1f, false);
		DOTweenUtil.DOAmbientLightColor(0f, 1f, null);
		GameManager.Instance.Player.SetSlowed(true);
	}

	// Token: 0x060005A0 RID: 1440 RVA: 0x00024884 File Offset: 0x00022A84
	private void HandleHallwayOnExit(object sender, EventArgs e)
	{
		DOTween.Kill(0f, false);
		DOTweenUtil.DOAmbientLightColor(1f, 1f, null);
		GameManager.Instance.Player.SetSlowed(false);
	}

	// Token: 0x060005A1 RID: 1441 RVA: 0x000248B8 File Offset: 0x00022AB8
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH3_save_point_02", 0f);
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_09", string.Empty, 4f, false, 0f));
		this.m_HallwayDoor.ForceClose();
		this.m_OpenedDoor.ForceClose();
		this.m_ClosedDoor.ForceOpen();
		this.m_Boris.StopWaypointPathing();
		this.m_Boris.UpdateWaypointList(new List<WaypointNode>(), false);
		this.m_Boris.transform.position = this.m_BorisWarpPosition.position;
		Vector3 eulerAngles = this.m_BorisWarpPosition.eulerAngles;
		eulerAngles.x = 0f;
		eulerAngles.z = 0f;
		this.m_Boris.transform.eulerAngles = eulerAngles;
		base.SendOnComplete();
	}

	// Token: 0x060005A2 RID: 1442 RVA: 0x00024998 File Offset: 0x00022B98
	protected override void OnDisposed()
	{
		this.m_HallwayTrigger.OnEnter -= this.HandleHallwayOnEnter;
		this.m_HallwayTrigger.OnExit -= this.HandleHallwayOnExit;
		this.m_OpenedDoor.OnClose -= this.HandleOpenedDoorOnClosed;
		this.m_DuctCrawlingClip = null;
		this.m_HenryDontBeScaredDialogueClip = null;
		this.m_HenryDarkDialogueClip = null;
		this.m_FlashlightClip = null;
		this.m_VentCoverClip = null;
		this.m_BorisEnterVentClip = null;
		this.m_HenryDidYouHearThatClip = null;
		this.m_HenryDeadEndClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000516 RID: 1302
	[Header("<Controllers>")]
	[SerializeField]
	private BorisAi m_Boris;

	// Token: 0x04000517 RID: 1303
	[Header("Triggers")]
	[SerializeField]
	private EventTrigger m_HallwayTrigger;

	// Token: 0x04000518 RID: 1304
	[SerializeField]
	private EventTrigger m_DuctCrawlingTrigger;

	// Token: 0x04000519 RID: 1305
	[Header("Boris Stuff")]
	[SerializeField]
	private WaypointList m_BorisInitialPath;

	// Token: 0x0400051A RID: 1306
	[Header("Objective: Get The Flashlight!")]
	[SerializeField]
	private GameObject m_DarknessEntranceBlocker;

	// Token: 0x0400051B RID: 1307
	[SerializeField]
	private EventTrigger m_HandCrowbarDialogue;

	// Token: 0x0400051C RID: 1308
	[SerializeField]
	private CH3Flashlight m_Flashlight;

	// Token: 0x0400051D RID: 1309
	[SerializeField]
	private EventTrigger m_DarkHallwayEnterLockedIn;

	// Token: 0x0400051E RID: 1310
	[SerializeField]
	private EventTrigger m_DarkHallwayExitLockedIn;

	// Token: 0x0400051F RID: 1311
	[SerializeField]
	private GenericDoorController m_HallwayDoor;

	// Token: 0x04000520 RID: 1312
	[SerializeField]
	private Collider m_DarkenerCollider;

	// Token: 0x04000521 RID: 1313
	[SerializeField]
	private WaypointList m_BorisDarknessPath;

	// Token: 0x04000522 RID: 1314
	[SerializeField]
	private WaypointList m_BorisDarknessHallwayPath;

	// Token: 0x04000523 RID: 1315
	[Header("Objective: Open The Door!")]
	[SerializeField]
	private Transform m_Vent;

	// Token: 0x04000524 RID: 1316
	[SerializeField]
	private GenericDoorController m_ClosedDoor;

	// Token: 0x04000525 RID: 1317
	[SerializeField]
	private GenericDoorController m_OpenedDoor;

	// Token: 0x04000526 RID: 1318
	[SerializeField]
	private Transform m_BorisHandParent;

	// Token: 0x04000527 RID: 1319
	[SerializeField]
	private GameObject m_BlockerCollider;

	// Token: 0x04000528 RID: 1320
	[SerializeField]
	private EventTrigger m_DoorCloseTrigger;

	// Token: 0x04000529 RID: 1321
	[SerializeField]
	private EventTrigger m_BorisTrigger;

	// Token: 0x0400052A RID: 1322
	[SerializeField]
	private WaypointList m_BorisFinalPath;

	// Token: 0x0400052B RID: 1323
	[SerializeField]
	private Transform m_BorisWarpPosition;

	// Token: 0x0400052C RID: 1324
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x0400052D RID: 1325
	private AudioClip m_DuctCrawlingClip;

	// Token: 0x0400052E RID: 1326
	private AudioClip m_HenryDontBeScaredDialogueClip;

	// Token: 0x0400052F RID: 1327
	private AudioClip m_HenryDarkDialogueClip;

	// Token: 0x04000530 RID: 1328
	private AudioClip m_FlashlightClip;

	// Token: 0x04000531 RID: 1329
	private AudioClip m_VentCoverClip;

	// Token: 0x04000532 RID: 1330
	private AudioClip m_BorisEnterVentClip;

	// Token: 0x04000533 RID: 1331
	private AudioClip[] m_HenryDidYouHearThatClip;

	// Token: 0x04000534 RID: 1332
	private AudioClip[] m_HenryDeadEndClip;

	// Token: 0x04000535 RID: 1333
	private bool m_IsBorisInDarkness;

	// Token: 0x04000536 RID: 1334
	private bool m_IsPlayerInDarkness;

	// Token: 0x04000537 RID: 1335
	private GameObject m_FlashlightToDestroy;

	// Token: 0x04000538 RID: 1336
	private Vector3 borisVentPosition;

	// Token: 0x04000539 RID: 1337
	private Vector3 borisVentEuler;
}
