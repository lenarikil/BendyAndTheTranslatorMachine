using System;
using System.Collections.Generic;
using S13Audio;
using UnityEngine;

// Token: 0x0200008B RID: 139
public class CH3SafehouseController : BaseController
{
	// Token: 0x170000BC RID: 188
	// (get) Token: 0x06000632 RID: 1586 RVA: 0x00028124 File Offset: 0x00026324
	private BorisAi m_Boris
	{
		get
		{
			return GameManager.Instance.CharacterManager.Boris;
		}
	}

	// Token: 0x06000633 RID: 1587 RVA: 0x00028138 File Offset: 0x00026338
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ObjectiveSprite = GameManager.Instance.AssetManager.GetAsset<Sprite>("UI/ObjectiveIcons/soup_icon");
		this.m_SoupClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_soupcooking");
		this.m_FlushClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_Flush");
		this.m_SafehouseDoorClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_safehousedoor");
		this.m_SoupInteractClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_souppotinteract");
		this.m_BorisSoupClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_borisbowlofsoup");
		this.m_HenryLine05Clip = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Henry/ch3_henry_05_thatshouldbeenough");
		this.m_HenryLine06Clip = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Henry/ch3_henry_06_hereyougo");
		this.m_HenryLine07Clip = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Henry/ch3_henry_07_letsseewhatsoutthere");
		this.m_HenryHeyBuddyClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Henry/HeyBuddy/");
		this.m_HenryNotGettingOutClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Henry/NotGettingOut/");
		this.m_FullPot.SetActive(false);
		this.m_FullPot.gameObject.SetActive(false);
		this.m_SafehouseBlocker.SetActive(false);
		this.m_EmptyPot.SetActive(false);
		this.m_CarryBowl.SetActive(false);
		this.m_EnterTrigger.SetActive(false);
		this.m_ExitTrigger.SetActive(false);
		this.m_SafehouseExitWarning.SetActive(false);
	}

	// Token: 0x06000634 RID: 1588 RVA: 0x0002829C File Offset: 0x0002649C
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.SafehouseObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x06000635 RID: 1589 RVA: 0x000282CC File Offset: 0x000264CC
	private void InternalActivate()
	{
		this.m_Boris.Interact.SetActive(false);
		this.m_Toilet_01.OnInteracted += this.HandleToiletOnInteracted;
		this.m_ExitDoor.Lock();
		for (int i = 0; i < this.TEMP_Soup.Count; i++)
		{
			this.TEMP_Soup[i].OnInteracted += this.HandleBaconSoupOnInteracted;
		}
		this.m_RecordPlayer.OnInteracted += this.HandleRecordPlayerOnInteracted;
		this.m_BarricadeTrigger.SetActive(true);
		this.m_BarricadeTrigger.OnEnter += this.HandleBarricadeTriggerOnEnter;
	}

	// Token: 0x06000636 RID: 1590 RVA: 0x0002837C File Offset: 0x0002657C
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH3_save_point_01", 0f);
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/OBJECTIVE_FIND_A_NEW_EXIT", string.Empty, 0f, false, 0f));
		for (int i = 0; i < this.TEMP_Soup.Count; i++)
		{
			this.TEMP_Soup[i].gameObject.SetActive(false);
		}
		this.m_LockedStall.Unlock();
		this.m_LockedStall.Open();
		this.m_LockedStallBlocker.SetActive(false);
		this.m_Trunk.ForceOpen();
		this.m_Boris.Interact.SetActive(false);
		this.m_Boris.PlaceToolbox(true);
		this.m_Toolbox.ForceOpen();
		this.m_SafehouseLever.ForceComplete();
		this.m_SafehouseBlocker.SetActive(true);
		this.m_FullPot.SetActive(false);
		this.m_FullPot.gameObject.SetActive(true);
		this.m_EmptyPot.SetActive(false);
		this.m_EmptyPot.gameObject.SetActive(false);
		this.m_BorisBowl.Empty();
		this.m_ExitDoor.ForceClose();
		this.m_ExitDoor.Lock();
		this.m_Boris.ForceStand();
		this.m_Boris.ResetAll();
		this.m_Boris.LookAtPlayer();
		this.m_Bone.Activate();
		this.m_Boris.transform.position = this.m_BorisExitPath.Waypoints[this.m_BorisExitPath.Waypoints.Count - 1].transform.position;
		this.m_Boris.transform.eulerAngles = this.m_BorisExitPath.Waypoints[this.m_BorisExitPath.Waypoints.Count - 1].transform.eulerAngles;
		this.m_BorisExitPath.Dispose();
		this.m_Boris.StopWaypointPathing();
		base.SendOnComplete();
	}

	// Token: 0x06000637 RID: 1591 RVA: 0x0002857A File Offset: 0x0002677A
	private void HandleRecordPlayerOnInteracted(object sender, EventArgs e)
	{
		this.m_Boris.SetDancing(this.m_RecordPlayer.isOn);
	}

	// Token: 0x06000638 RID: 1592 RVA: 0x00028594 File Offset: 0x00026794
	private void HandleBarricadeTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_BarricadeTrigger.OnEnter -= this.HandleBarricadeTriggerOnEnter;
		for (int i = 0; i < this.m_HenryNotGettingOutClips.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryNotGettingOutClips[i], SubtitleConstants.DIA_CH3_HENRY_NOT_GETTING_OUT[i], true));
			if (i == 1)
			{
				audioObject.OnComplete += this.HandleNotGettingOutOnComplete;
			}
		}
	}

	// Token: 0x06000639 RID: 1593 RVA: 0x00028604 File Offset: 0x00026804
	private void HandleNotGettingOutOnComplete(object sender, EventArgs e)
	{
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_02", "OBJECTIVES/CH3_OBJECTIVE_02_TIP", 4f, false, 0f));
		this.m_Boris.Interact.SetActive(true);
		this.m_Boris.Interact.OnInteracted += this.HandleBorisSoupOnInteracted;
	}

	// Token: 0x0600063A RID: 1594 RVA: 0x00028668 File Offset: 0x00026868
	private void HandleBorisSoupOnInteracted(object sender, EventArgs e)
	{
		this.m_Boris.Interact.OnInteracted -= this.HandleBorisSoupOnInteracted;
		this.m_Boris.Interact.SetActive(false);
		for (int i = 0; i < this.m_HenryHeyBuddyClips.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryHeyBuddyClips[i], SubtitleConstants.DIA_CH3_HENRY_HEY_BUDDY[i], true));
			if (i == 1)
			{
				audioObject.OnComplete += this.HandleHeyBuddyOnComplete;
			}
		}
	}

	// Token: 0x0600063B RID: 1595 RVA: 0x000286EC File Offset: 0x000268EC
	private void HandleHeyBuddyOnComplete(object sender, EventArgs e)
	{
		ObjectiveDataVO objectiveDataVO = ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_03", "OBJECTIVES/CH3_OBJECTIVE_03_TIP", 4f, false, 0f);
		objectiveDataVO.AddItemCounter(this.m_ObjectiveSprite, this.m_CollectedSoupCount);
		GameManager.Instance.ShowObjective(objectiveDataVO);
		this.m_CanCookSoup = true;
		this.m_Trunk.SetActive(true);
	}

	// Token: 0x0600063C RID: 1596 RVA: 0x0002874C File Offset: 0x0002694C
	private void HandleBaconSoupOnInteracted(object sender, EventArgs e)
	{
		CannedSoupEdible cannedSoupEdible = (CannedSoupEdible)sender;
		cannedSoupEdible.OnInteracted -= this.HandleBaconSoupOnInteracted;
		this.TEMP_Soup.Remove(cannedSoupEdible);
		this.m_CollectedSoupCount++;
		GameManager.Instance.CurrentObjective.ItemCounter = this.m_CollectedSoupCount;
		if (this.m_CollectedSoupCount == 3)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryLine05Clip, "DIACH3/DIA_CH3_HENRY_05", false)).OnComplete += delegate(object _sender, EventArgs _e)
			{
				GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_04", string.Empty, 4f, false, 0f));
			};
			this.m_EmptyPot.SetActive(true);
			this.m_EmptyPot.OnInteracted += this.HandlePotOnInteracted;
		}
	}

	// Token: 0x0600063D RID: 1597 RVA: 0x00028810 File Offset: 0x00026A10
	private void HandlePotOnInteracted(object sender, EventArgs e)
	{
		if (!this.m_CanCookSoup)
		{
			return;
		}
		this.m_EmptyPot.OnInteracted -= this.HandlePotOnInteracted;
		this.m_EmptyPot.Dispose();
		this.m_FullPot.gameObject.SetActive(true);
		this.TEMP_BowlParticles.Play();
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_SoupClip, this.m_FullPot.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null).OnComplete += this.HandleCookOnComplete;
	}

	// Token: 0x0600063E RID: 1598 RVA: 0x000288A0 File Offset: 0x00026AA0
	private void HandleCookOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleCookOnComplete;
		this.TEMP_BowlParticles.Stop();
		this.m_FullPot.SetActive(true);
		this.m_FullPot.OnInteracted += this.HandleCookedSoupOnInteracted;
	}

	// Token: 0x0600063F RID: 1599 RVA: 0x000288F4 File Offset: 0x00026AF4
	private void HandleCookedSoupOnInteracted(object sender, EventArgs e)
	{
		this.m_FullPot.OnInteracted -= this.HandleCookedSoupOnInteracted;
		this.m_FullPot.SetActive(false);
		GameManager.Instance.AudioManager.Play(this.m_SoupInteractClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_CarryBowl.transform.SetParent(GameManager.Instance.Player.WeaponParent);
		this.m_CarryBowl.transform.localPosition = Vector3.zero;
		this.m_CarryBowl.transform.localEulerAngles = Vector3.zero;
		this.m_CarryBowl.SetActive(true);
		this.m_BorisBowl.OnInteracted += this.HandleBorisBowlOnInteracted;
		this.m_BorisBowl.Activate();
	}

	// Token: 0x06000640 RID: 1600 RVA: 0x000289B4 File Offset: 0x00026BB4
	private void HandleBorisBowlOnInteracted(object sender, EventArgs e)
	{
		this.m_BorisBowl.OnInteracted -= this.HandleBorisBowlOnInteracted;
		GameManager.Instance.AudioManager.Play(this.m_BorisSoupClip, AudioObjectType.SOUND_EFFECT, 0, false);
		Object.Destroy(this.m_CarryBowl);
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryLine06Clip, "DIACH3/DIA_CH3_HENRY_06", false));
		this.m_Boris.OnToolboxPlaced += this.HandleOnToolboxPlaced;
		this.m_Boris.GetToolbox();
	}

	// Token: 0x06000641 RID: 1601 RVA: 0x00028A3C File Offset: 0x00026C3C
	private void HandleOnToolboxPlaced(object sender, EventArgs e)
	{
		this.m_Boris.OnToolboxPlaced -= this.HandleOnToolboxPlaced;
		this.m_Toolbox.SetActive(true);
		this.m_SafehouseLever.Activate();
		this.m_SafehouseLever.OnComplete += this.HandleSafehouseLeverOnComplete;
	}

	// Token: 0x06000642 RID: 1602 RVA: 0x00028A90 File Offset: 0x00026C90
	private void HandleSafehouseLeverOnComplete(object sender, EventArgs e)
	{
		this.m_SafehouseLever.OnComplete -= this.HandleSafehouseLeverOnComplete;
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/OBJECTIVE_FIND_A_NEW_EXIT", string.Empty, 4f, false, 0f));
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_SafehouseDoorClip, this.m_ExitDoor.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_BorisBowl.Empty();
		this.m_ExitDoor.OnOpened += this.HandleDoorOnOpened;
		this.m_ExitDoor.Unlock();
		this.m_ExitDoor.SetSilent(true);
		this.m_ExitDoor.Open(2f);
		this.m_Bone.Activate();
		this.m_LockedStall.Unlock();
		this.m_LockedStall.Open();
		this.m_LockedStallBlocker.SetActive(false);
		this.m_Toilet_02.SetActive(true);
		this.m_Toilet_02.OnInteracted += this.HandleSpecialToiletOnInteracted;
		this.m_SafehouseExitWarning.SetActive(true);
		this.m_SafehouseExitWarning.OnEnter += this.HandleSafehouseExitWarningOnEnter;
		this.m_ExitTrigger.SetActive(true);
		this.m_ExitTrigger.OnEnter += this.HandleExitTriggerOnEnter;
	}

	// Token: 0x06000643 RID: 1603 RVA: 0x00028BE6 File Offset: 0x00026DE6
	private void HandleSafehouseExitWarningOnEnter(object sender, EventArgs e)
	{
		this.m_SafehouseExitWarning.OnEnter -= this.HandleSafehouseExitWarningOnEnter;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryLine07Clip, "DIACH3/DIA_CH3_HENRY_07", false));
	}

	// Token: 0x06000644 RID: 1604 RVA: 0x00028C1C File Offset: 0x00026E1C
	private void HandleExitTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_ExitTrigger.OnEnter -= this.HandleExitTriggerOnEnter;
		this.m_ExitTrigger.SetActive(false);
		this.m_IsPlayerOutside = true;
		if (this.CheckOutsideStatus())
		{
			this.CloseSafehouse();
			return;
		}
		this.m_EnterTrigger.ResetTrigger();
		this.m_EnterTrigger.SetActive(true);
		this.m_EnterTrigger.OnEnter += this.HandleEnterTriggerOnEnter;
	}

	// Token: 0x06000645 RID: 1605 RVA: 0x00028C90 File Offset: 0x00026E90
	private void HandleEnterTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_EnterTrigger.OnEnter -= this.HandleEnterTriggerOnEnter;
		this.m_EnterTrigger.SetActive(false);
		this.m_IsPlayerOutside = false;
		this.m_ExitTrigger.ResetTrigger();
		this.m_ExitTrigger.SetActive(true);
		this.m_ExitTrigger.OnEnter += this.HandleExitTriggerOnEnter;
	}

	// Token: 0x06000646 RID: 1606 RVA: 0x00028CF5 File Offset: 0x00026EF5
	private bool CheckOutsideStatus()
	{
		return this.m_IsPlayerOutside && this.m_IsBorisOutside;
	}

	// Token: 0x06000647 RID: 1607 RVA: 0x00028D07 File Offset: 0x00026F07
	private void HandleDoorOnOpened(object sender, EventArgs e)
	{
		this.m_ExitDoor.OnOpened -= this.HandleDoorOnOpened;
		this.m_Boris.OnGetUp += this.HandleBorisOnGetUp;
		this.m_Boris.GetUp();
	}

	// Token: 0x06000648 RID: 1608 RVA: 0x00028D44 File Offset: 0x00026F44
	private void HandleBorisOnGetUp(object sender, EventArgs e)
	{
		this.m_Boris.OnGetUp -= this.HandleBorisOnGetUp;
		this.m_Boris.OnWaypointComplete += this.HandleBorisOnWaypointComplete;
		this.m_Boris.UpdateWaypointList(this.m_BorisExitPath.Waypoints, false);
	}

	// Token: 0x06000649 RID: 1609 RVA: 0x00028D98 File Offset: 0x00026F98
	private void HandleBorisOnWaypointComplete(object sender, EventArgs e)
	{
		this.m_Boris.OnWaypointComplete -= this.HandleBorisOnWaypointComplete;
		this.m_BorisExitPath.Dispose();
		this.m_Boris.StopWaypointPathing();
		this.m_IsBorisOutside = true;
		if (this.CheckOutsideStatus())
		{
			this.CloseSafehouse();
		}
	}

	// Token: 0x0600064A RID: 1610 RVA: 0x00028DE8 File Offset: 0x00026FE8
	private void CloseSafehouse()
	{
		this.m_SafehouseBlocker.SetActive(true);
		this.m_ExitDoor.Close(1.5f);
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_SafehouseDoorClip, this.m_ExitDoor.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_ExitDoor.OnClosed += delegate(object _sender, EventArgs _e)
		{
			this.m_ExitDoor.Lock();
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data.SafehouseObjective.IsComplete = true;
			GameManager.Instance.GameDataManager.Save(false, true);
			base.SendOnComplete();
		};
	}

	// Token: 0x0600064B RID: 1611 RVA: 0x00028E54 File Offset: 0x00027054
	private void HandleSpecialToiletOnInteracted(object sender, EventArgs e)
	{
		this.m_Toilet_02.OnInteracted -= this.HandleSpecialToiletOnInteracted;
		Interactable interactable = (Interactable)sender;
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_FlushClip, interactable.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
	}

	// Token: 0x0600064C RID: 1612 RVA: 0x00028EA4 File Offset: 0x000270A4
	private void HandleToiletOnInteracted(object sender, EventArgs e)
	{
		this.m_Toilet_01.OnInteracted -= this.HandleToiletOnInteracted;
		Interactable interactable = (Interactable)sender;
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_FlushClip, interactable.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null).OnComplete += delegate(object _sender, EventArgs _e)
		{
			this.m_Toilet_01.OnInteracted += this.HandleToiletOnInteracted;
		};
	}

	// Token: 0x0600064D RID: 1613 RVA: 0x00028F04 File Offset: 0x00027104
	protected override void OnDisposed()
	{
		this.m_ObjectiveSprite = null;
		this.m_SoupClip = null;
		this.m_FlushClip = null;
		this.m_SafehouseDoorClip = null;
		this.m_SoupInteractClip = null;
		this.m_BorisSoupClip = null;
		this.m_HenryLine05Clip = null;
		this.m_HenryLine06Clip = null;
		this.m_HenryLine07Clip = null;
		this.m_HenryHeyBuddyClips = null;
		this.m_HenryNotGettingOutClips = null;
		base.OnDisposed();
	}

	// Token: 0x040005AF RID: 1455
	private const int MAX_SOUP_NEEDED = 3;

	// Token: 0x040005B0 RID: 1456
	[Header("[SAFEHOUSE]")]
	[SerializeField]
	private GameObject m_SafehouseBlocker;

	// Token: 0x040005B1 RID: 1457
	[SerializeField]
	private EventTrigger m_SafehouseExitWarning;

	// Token: 0x040005B2 RID: 1458
	[Header("Objective: Make Soup!")]
	[SerializeField]
	private EventTrigger m_BarricadeTrigger;

	// Token: 0x040005B3 RID: 1459
	[SerializeField]
	private Interactable m_EmptyPot;

	// Token: 0x040005B4 RID: 1460
	[SerializeField]
	private Interactable m_FullPot;

	// Token: 0x040005B5 RID: 1461
	[SerializeField]
	private GameObject m_CarryBowl;

	// Token: 0x040005B6 RID: 1462
	[SerializeField]
	private List<CannedSoupEdible> TEMP_Soup;

	// Token: 0x040005B7 RID: 1463
	[SerializeField]
	private CH3BorisBowl m_BorisBowl;

	// Token: 0x040005B8 RID: 1464
	[SerializeField]
	private ParticleSystem TEMP_BowlParticles;

	// Token: 0x040005B9 RID: 1465
	[SerializeField]
	private InteractableTrunk m_Trunk;

	// Token: 0x040005BA RID: 1466
	[Header("Leaving The Safehouse")]
	[SerializeField]
	private InteractableTrunk m_Toolbox;

	// Token: 0x040005BB RID: 1467
	[SerializeField]
	private CH3SafehouseLever m_SafehouseLever;

	// Token: 0x040005BC RID: 1468
	[SerializeField]
	private CustomDoorController m_ExitDoor;

	// Token: 0x040005BD RID: 1469
	[SerializeField]
	private WaypointList m_BorisExitPath;

	// Token: 0x040005BE RID: 1470
	[SerializeField]
	private EventTrigger m_ExitTrigger;

	// Token: 0x040005BF RID: 1471
	[SerializeField]
	private EventTrigger m_EnterTrigger;

	// Token: 0x040005C0 RID: 1472
	[Header("FUN: Toilets!")]
	[SerializeField]
	private Interactable m_Toilet_01;

	// Token: 0x040005C1 RID: 1473
	[SerializeField]
	private Interactable m_Toilet_02;

	// Token: 0x040005C2 RID: 1474
	[SerializeField]
	private CustomDoorController m_LockedStall;

	// Token: 0x040005C3 RID: 1475
	[SerializeField]
	private GameObject m_LockedStallBlocker;

	// Token: 0x040005C4 RID: 1476
	[Header("FUN: Boris Bone")]
	[SerializeField]
	private CH3BoneController m_Bone;

	// Token: 0x040005C5 RID: 1477
	[SerializeField]
	private InteractableGeneric m_RecordPlayer;

	// Token: 0x040005C6 RID: 1478
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x040005C7 RID: 1479
	private int m_CollectedSoupCount;

	// Token: 0x040005C8 RID: 1480
	private bool m_CanCookSoup;

	// Token: 0x040005C9 RID: 1481
	private bool m_IsBorisOutside;

	// Token: 0x040005CA RID: 1482
	private bool m_IsPlayerOutside;

	// Token: 0x040005CB RID: 1483
	private AudioClip m_SoupClip;

	// Token: 0x040005CC RID: 1484
	private AudioClip m_FlushClip;

	// Token: 0x040005CD RID: 1485
	private AudioClip m_SafehouseDoorClip;

	// Token: 0x040005CE RID: 1486
	private AudioClip m_SoupInteractClip;

	// Token: 0x040005CF RID: 1487
	private AudioClip m_BorisSoupClip;

	// Token: 0x040005D0 RID: 1488
	private AudioClip m_HenryLine05Clip;

	// Token: 0x040005D1 RID: 1489
	private AudioClip m_HenryLine06Clip;

	// Token: 0x040005D2 RID: 1490
	private AudioClip m_HenryLine07Clip;

	// Token: 0x040005D3 RID: 1491
	private AudioClip[] m_HenryHeyBuddyClips;

	// Token: 0x040005D4 RID: 1492
	private AudioClip[] m_HenryNotGettingOutClips;

	// Token: 0x040005D5 RID: 1493
	private Sprite m_ObjectiveSprite;
}
