using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using UnityEngine;

// Token: 0x020000F5 RID: 245
public class CH5Vault : BaseController
{
	// Token: 0x06000BBB RID: 3003 RVA: 0x0004ADAA File Offset: 0x00048FAA
	public override void Init()
	{
		base.Init();
		this.m_Allison.gameObject.SetActive(false);
		this.m_Tom.gameObject.SetActive(false);
	}

	// Token: 0x06000BBC RID: 3004 RVA: 0x0004ADD4 File Offset: 0x00048FD4
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_OldDeskTrigger.SetActive(false);
		this.m_BendyTrigger.SetActive(false);
		for (int i = 0; i < this.m_AllyWeapons.Length; i++)
		{
			this.m_AllyWeapons[i].SetActive(false);
		}
		this.m_DoorSmashClip = GameManager.Instance.GetAudioClip("Audio/SFX/sfx_doorsmash");
		this.m_HenryClip11 = GameManager.Instance.GetAudioClip("Audio/DIA/CH1/Henry/DIA_CH1_HENRY_11");
		this.m_VaultClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH5/AliceA/Vault");
	}

	// Token: 0x06000BBD RID: 3005 RVA: 0x0004AE60 File Offset: 0x00049060
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.VaultObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.VaultObjective.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x06000BBE RID: 3006 RVA: 0x0004AEC4 File Offset: 0x000490C4
	private void InternalActivate()
	{
		this.m_Box.OnInteracted += this.HandleInteractableOnInteracted;
		this.m_Box.Activate();
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH5_OBJECTIVE_SEARCH_THE_VAULT", string.Empty, 4f, false, 0f));
	}

	// Token: 0x06000BBF RID: 3007 RVA: 0x0004AF1C File Offset: 0x0004911C
	private void ForceStart()
	{
		this.m_ButcherGang.SetActive(false);
		this.EnableTriggers();
		this.m_VaultDoor.ForceOpen();
		for (int i = 0; i < this.m_EntranceDoors.Length; i++)
		{
			this.m_EntranceDoors[i].ForceClose();
			this.m_EntranceDoors[i].Lock();
		}
		this.m_Allison.transform.position = this.m_AllisonWaypoint.transform.position;
		this.m_Allison.transform.eulerAngles = this.m_AllisonWaypoint.transform.eulerAngles;
		this.m_Allison.gameObject.SetActive(true);
		this.m_Allison.ExitCombat();
		this.m_Tom.transform.position = this.m_TomWaypoint.transform.position;
		this.m_Tom.transform.eulerAngles = this.m_TomWaypoint.transform.eulerAngles;
		this.m_Tom.gameObject.SetActive(true);
		this.m_Tom.ExitCombat();
		this.m_Tom.ForceStartIdle();
		DOTween.Sequence().InsertCallback(0.05f, delegate
		{
			this.m_Tom.SetThought(AiThought.Idle);
			this.m_Tom.SetTarget(GameManager.Instance.Player.transform);
			this.m_Allison.SetThought(AiThought.Idle);
			this.m_Allison.SetTarget(GameManager.Instance.Player.transform);
		});
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/CURRENT_OBJECTIVE_HEADER", "OBJECTIVES/CH5_OBJECTIVE_SEARCH_THE_VAULT", string.Empty, 0f, false, 0f));
	}

	// Token: 0x06000BC0 RID: 3008 RVA: 0x0004B07C File Offset: 0x0004927C
	private void ForceComplete()
	{
		this.m_ButcherGang.SetActive(false);
		this.m_VaultDoor.ForceOpen();
		for (int i = 0; i < this.m_EntranceDoors.Length; i++)
		{
			this.m_EntranceDoors[i].ForceClose();
			this.m_EntranceDoors[i].Lock();
		}
		base.SendOnComplete();
	}

	// Token: 0x06000BC1 RID: 3009 RVA: 0x0004B0D4 File Offset: 0x000492D4
	private void EnableTriggers()
	{
		this.m_OldDeskTrigger.OnEnter += this.HandleOldDeskTriggerOnEnter;
		this.m_OldDeskTrigger.SetActive(true);
		this.m_BendyTrigger.OnEnter += this.HandleBendyTriggerOnEnter;
		this.m_BendyTrigger.SetActive(true);
	}

	// Token: 0x06000BC2 RID: 3010 RVA: 0x0004B128 File Offset: 0x00049328
	private void HandleBendyTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_BendyTrigger.OnEnter -= this.HandleBendyTriggerOnEnter;
		this.m_BendyScare.SpawnBendy();
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.VaultObjective.IsComplete = true;
		base.SendOnComplete();
	}

	// Token: 0x06000BC3 RID: 3011 RVA: 0x0004B17C File Offset: 0x0004937C
	private void HandleOldDeskTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_OldDeskTrigger.OnEnter -= this.HandleOldDeskTriggerOnEnter;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip11, "DIACH1/DIA_CH1_HENRY_11", false));
	}

	// Token: 0x06000BC4 RID: 3012 RVA: 0x0004B1B4 File Offset: 0x000493B4
	private void HandleInteractableOnInteracted(object sender, EventArgs e)
	{
		this.m_Box.OnInteracted -= this.HandleInteractableOnInteracted;
		this.m_ButcherGang.SetActive(false);
		Transform transform = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		GameManager.Instance.Player.GoToAndLookAt(this.m_AllyLookLocation);
		Sequence sequence = DOTween.Sequence();
		sequence.Insert(0f, transform.DOMove(this.m_BoxLookLocation.position, 1.5f, false).SetEase(Ease.OutQuad));
		sequence.Insert(0f, transform.DORotate(this.m_BoxLookLocation.eulerAngles, 1.5f, RotateMode.Fast).SetEase(Ease.OutQuad));
		sequence.InsertCallback(1.5f, new TweenCallback(this.DoDialogue));
		sequence.Insert(1.6f, transform.DOMove(GameManager.Instance.Player.HeadContainer.position, 1f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(1.6f, transform.DORotate(this.m_AllyLookLocation.eulerAngles, 1f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		sequence.OnComplete(new TweenCallback(GameManager.Instance.GameCamera.ExitFreeRoamCam));
	}

	// Token: 0x06000BC5 RID: 3013 RVA: 0x0004B2F0 File Offset: 0x000494F0
	private void DoDialogue()
	{
		this.EnableTriggers();
		for (int i = 0; i < this.m_EntranceDoors.Length; i++)
		{
			this.m_EntranceDoors[i].ForceClose();
			this.m_EntranceDoors[i].Lock();
		}
		this.m_Allison.gameObject.SetActive(true);
		this.m_Allison.ExitCombat();
		List<WaypointNode> list = new List<WaypointNode>();
		list.Add(this.m_AllisonWaypoint);
		this.m_Allison.UpdateWaypointList(list);
		this.m_Tom.gameObject.SetActive(true);
		this.m_Tom.ExitCombat();
		this.m_Tom.ForceStartIdle();
		List<WaypointNode> list2 = new List<WaypointNode>();
		list2.Add(this.m_TomWaypoint);
		this.m_Tom.UpdateWaypointList(list2);
		DOTween.Sequence().InsertCallback(0.05f, delegate
		{
			this.m_Allison.SetThought(AiThought.UseWaypoints);
			this.m_Tom.SetThought(AiThought.UseWaypoints);
		});
		this.m_Allison.DoSpeak(this.m_VaultClips[0].length - 0.25f);
		for (int j = 0; j < this.m_VaultClips.Length; j++)
		{
			AudioClip clip = this.m_VaultClips[j];
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_VaultClips[j], SubtitleConstants.DIA_CH5_ALISONA_VAULT[j], true));
			if (j == this.m_VaultClips.Length - 1)
			{
				audioObject.OnComplete += this.DialogueOnComplete;
			}
			else if (j == this.m_VaultClips.Length - 3)
			{
				audioObject.OnComplete += this.HandleTomOnSmashDoor;
			}
			switch (j)
			{
			case 1:
			case 2:
			case 6:
			case 7:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
				audioObject.OnComplete += delegate(object sender, EventArgs e)
				{
					this.m_Allison.DoSpeak(clip.length - 0.25f);
				};
				break;
			}
		}
	}

	// Token: 0x06000BC6 RID: 3014 RVA: 0x0004B4DC File Offset: 0x000496DC
	private void DialogueOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.DialogueOnComplete;
		this.m_Allison.SetThought(AiThought.Idle);
		this.m_Allison.SetTarget(GameManager.Instance.Player.transform);
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.VaultObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x06000BC7 RID: 3015 RVA: 0x0004B558 File Offset: 0x00049758
	private void HandleTomOnSmashDoor(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleTomOnSmashDoor;
		this.m_Tom.OnDoorSmashed += this.HandleOnDoorSmashed;
		this.m_Tom.gameObject.layer = LayerMask.NameToLayer("SelfDefault");
		this.m_Tom.SetThought(AiThought.Idle);
		this.m_Tom.EnterCombat();
		this.m_Tom.SetTarget(this.m_VaultDoor.AttackLocation);
	}

	// Token: 0x06000BC8 RID: 3016 RVA: 0x0004B5DC File Offset: 0x000497DC
	private void HandleOnDoorSmashed(object sender, EventArgs e)
	{
		this.m_Tom.OnDoorSmashed -= this.HandleOnDoorSmashed;
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_DoorSmashClip, this.m_VaultDoor.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
	}

	// Token: 0x06000BC9 RID: 3017 RVA: 0x0004B62A File Offset: 0x0004982A
	protected override void OnDisposed()
	{
		this.m_HenryClip11 = null;
		this.m_VaultClips = null;
		base.OnDisposed();
	}

	// Token: 0x04000A88 RID: 2696
	[SerializeField]
	private CH5CardboardBox m_Box;

	// Token: 0x04000A89 RID: 2697
	[SerializeField]
	private Transform m_BoxLookLocation;

	// Token: 0x04000A8A RID: 2698
	[SerializeField]
	private Transform m_AllyLookLocation;

	// Token: 0x04000A8B RID: 2699
	[SerializeField]
	private BaseDoorController[] m_EntranceDoors;

	// Token: 0x04000A8C RID: 2700
	[SerializeField]
	private CH5VaultDoor m_VaultDoor;

	// Token: 0x04000A8D RID: 2701
	[Header("Allies")]
	[SerializeField]
	private AllyAiController m_Allison;

	// Token: 0x04000A8E RID: 2702
	[SerializeField]
	private AllyAiController m_Tom;

	// Token: 0x04000A8F RID: 2703
	[SerializeField]
	private GameObject[] m_AllyWeapons;

	// Token: 0x04000A90 RID: 2704
	[SerializeField]
	private WaypointNode m_AllisonWaypoint;

	// Token: 0x04000A91 RID: 2705
	[SerializeField]
	private WaypointNode m_TomWaypoint;

	// Token: 0x04000A92 RID: 2706
	[Header("Extras")]
	[SerializeField]
	private GameObject m_ButcherGang;

	// Token: 0x04000A93 RID: 2707
	[SerializeField]
	private EventTrigger m_OldDeskTrigger;

	// Token: 0x04000A94 RID: 2708
	[SerializeField]
	private EventTrigger m_BendyTrigger;

	// Token: 0x04000A95 RID: 2709
	[SerializeField]
	private CH5BendyScare m_BendyScare;

	// Token: 0x04000A96 RID: 2710
	private AudioClip m_HenryClip11;

	// Token: 0x04000A97 RID: 2711
	private AudioClip m_DoorSmashClip;

	// Token: 0x04000A98 RID: 2712
	private AudioClip[] m_VaultClips;
}
