using System;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using S13Audio;
using UnityEngine;

// Token: 0x020000BA RID: 186
public class CH4HauntedHouseController : BaseController
{
	// Token: 0x060008F8 RID: 2296 RVA: 0x00039A58 File Offset: 0x00037C58
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_LeverClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Mainr_Power_Lever_Turn_On_01");
		this.m_MonsterWaltzClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH4/MUS_TheMonsterWaltz");
		this.m_AliceHauntedHouseStart = GameManager.Instance.GetAudioClips("Audio/DIA/CH4/Alice/HauntedHouse/Start");
		this.m_AliceHauntedHouseRide = GameManager.Instance.GetAudioClips("Audio/DIA/CH4/Alice/HauntedHouse/Ride");
		this.m_Cart.SetActive(false);
		foreach (object obj in this.m_CartWaypoints)
		{
			Transform transform = (Transform)obj;
			this.m_WaypointPositions.Add(transform.position);
		}
		for (int i = 0; i < this.m_Popups.Count; i++)
		{
			CH4HauntedHouseController.Popups popups = this.m_Popups[i];
			popups.Trigger.SetActive(false);
			this.m_PopupDict.Add(popups.Trigger, popups);
		}
		for (int j = 0; j < this.m_SkullDoors.Count; j++)
		{
			this.m_SkullDoors[j].Trigger.SetActive(false);
		}
		this.m_PowerLever.SetActive(false);
	}

	// Token: 0x060008F9 RID: 2297 RVA: 0x00039BA4 File Offset: 0x00037DA4
	public override void Activate()
	{
		this.m_PowerLever.OnInteracted += this.HandlePowerLeverOnInteracted;
		this.m_PowerLever.OnComplete += this.HandlePowerLeverOnComplete;
		this.m_PowerLever.SetActive(true);
	}

	// Token: 0x060008FA RID: 2298 RVA: 0x00039BE0 File Offset: 0x00037DE0
	private void HandlePowerLeverOnInteracted(object sender, EventArgs e)
	{
		this.m_PowerLever.OnInteracted -= this.HandlePowerLeverOnInteracted;
		GameManager.Instance.AudioManager.Play(this.m_LeverClip, AudioObjectType.SOUND_EFFECT, 0, false);
	}

	// Token: 0x060008FB RID: 2299 RVA: 0x00039C14 File Offset: 0x00037E14
	private void HandlePowerLeverOnComplete(object sender, EventArgs e)
	{
		this.m_PowerLever.OnComplete -= this.HandlePowerLeverOnComplete;
		for (int i = 0; i < this.m_PowerCables.Length; i++)
		{
			this.m_PowerCables[i].material.SetFloat("_Shimmer", 0f);
		}
		this.m_DarknessBlocker.SetActive(false);
		this.m_HauntedHouseOcclusionPortal.open = true;
		for (int j = 0; j < this.m_ShuttersLeft.Count; j++)
		{
			this.m_ShuttersLeft[j].DOLocalRotate(new Vector3(0f, 180f, 0f), 1f, RotateMode.LocalAxisAdd).SetDelay(3f).SetEase(Ease.OutBounce);
		}
		for (int k = 0; k < this.m_ShuttersRight.Count; k++)
		{
			this.m_ShuttersRight[k].DOLocalRotate(new Vector3(0f, -180f, 0f), 1f, RotateMode.LocalAxisAdd).SetDelay(3f).SetEase(Ease.OutBounce);
		}
		this.m_GateLeft.DOLocalMoveZ(12.6f, 10f, false).SetEase(Ease.InOutQuad);
		this.m_GateRight.DOLocalMoveZ(-12f, 10f, false).SetEase(Ease.InOutQuad);
		this.m_Eyes.DOLocalMove(this.m_EyesLeft.localPosition, 1f, false).SetEase(Ease.InOutQuad).OnComplete(new TweenCallback(this.DOEyeLookYoYo));
		this.m_Cart.OnEnter += this.HandleCartOnEnter;
		this.m_Cart.SetActive(true);
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.A_HAUNTING_WE_WILL_GO);
		S13AudioManager.Instance.InvokeEvent("evt_haunted_house_start", 0f);
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH4_OBJECTIVE_RESCUE_BORIS", string.Empty, 4f, false, 0f));
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.HauntedHouseObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x060008FC RID: 2300 RVA: 0x00039E34 File Offset: 0x00038034
	private void HandleCartOnEnter(object sender, EventArgs e)
	{
		this.m_Cart.OnEnter -= this.HandleCartOnEnter;
		GameManager.Instance.AiGlobalNetwork.ClearAndDisposeSoundAi();
		for (int i = 0; i < this.m_SkullDoors.Count; i++)
		{
			CH4HauntedHouseController.SkullDoors skullDoors = this.m_SkullDoors[i];
			skullDoors.Trigger.OnEnter += this.HandleSkullDoorTriggerOnEnter;
			skullDoors.Trigger.OnExit += this.HandleSkullDoorTriggerOnExit;
			skullDoors.Trigger.SetActive(true);
			if (i == this.m_SkullDoors.Count - 2)
			{
				skullDoors.SetMusic();
			}
		}
		for (int j = 0; j < this.m_Popups.Count; j++)
		{
			CH4HauntedHouseController.Popups popups = this.m_Popups[j];
			popups.Trigger.OnEnter += this.HandlePopupTriggerOnEnter;
			popups.Trigger.SetActive(true);
		}
		for (int k = 0; k < this.m_AliceHauntedHouseStart.Length; k++)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AliceHauntedHouseStart[k], SubtitleConstants.DIALOBUE_CH4_ALICE_HAUNTED_HOUSE_START[k], true));
		}
		S13AudioManager.Instance.InvokeEvent("evt_haunted_house_cart_start", 0f);
		this.m_Cart.transform.DOPath(this.m_WaypointPositions.ToArray(), 120f, PathType.CatmullRom, PathMode.Full3D, 10, null).SetLookAt(0.01f, new Vector3?(base.transform.forward), null).SetEase(Ease.Linear)
			.OnComplete(new TweenCallback(this.CartRideOnComplete));
	}

	// Token: 0x060008FD RID: 2301 RVA: 0x00039FD0 File Offset: 0x000381D0
	private void HandlePopupTriggerOnEnter(object sender, EventArgs e)
	{
		EventTrigger eventTrigger = sender as EventTrigger;
		eventTrigger.OnEnter -= this.HandlePopupTriggerOnEnter;
		CH4HauntedHouseController.Popups popups = this.m_PopupDict[eventTrigger];
		if (popups.Skeleton)
		{
			popups.Skeleton.Activate();
		}
		if (popups.Ghost)
		{
			popups.Ghost.Activate();
		}
		if (!this.m_HasPopup)
		{
			this.m_HasPopup = true;
			DOTween.Sequence().InsertCallback(5f, delegate
			{
				for (int i = 0; i < this.m_AliceHauntedHouseRide.Length; i++)
				{
					GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AliceHauntedHouseRide[i], SubtitleConstants.DIALOBUE_CH4_ALICE_HAUNTED_HOUSE_RIDE[i], true));
				}
			});
		}
	}

	// Token: 0x060008FE RID: 2302 RVA: 0x0003A060 File Offset: 0x00038260
	private void HandleSkullDoorTriggerOnEnter(object sender, EventArgs e)
	{
		EventTrigger eventTrigger = sender as EventTrigger;
		eventTrigger.OnEnter -= this.HandleSkullDoorTriggerOnEnter;
		CH4HauntedHouseController.SkullDoors skullDoors = null;
		for (int i = 0; i < this.m_SkullDoors.Count; i++)
		{
			CH4HauntedHouseController.SkullDoors skullDoors2 = this.m_SkullDoors[i];
			if (skullDoors2.Trigger == eventTrigger)
			{
				skullDoors = skullDoors2;
				break;
			}
		}
		if (skullDoors == null)
		{
			return;
		}
		if (skullDoors.HasMusic)
		{
			this.m_MonsterMusic = GameManager.Instance.AudioManager.Play(this.m_MonsterWaltzClip, AudioObjectType.MUSIC, 0, false);
		}
		skullDoors.Door.Open();
		S13AudioSource componentInChildren = skullDoors.Door.GetComponentInChildren<S13AudioSource>();
		if (componentInChildren != null)
		{
			componentInChildren.Play();
		}
	}

	// Token: 0x060008FF RID: 2303 RVA: 0x0003A110 File Offset: 0x00038310
	private void HandleSkullDoorTriggerOnExit(object sender, EventArgs e)
	{
		EventTrigger eventTrigger = sender as EventTrigger;
		eventTrigger.OnExit -= this.HandleSkullDoorTriggerOnExit;
		CH4HauntedHouseController.SkullDoors skullDoors = null;
		for (int i = 0; i < this.m_SkullDoors.Count; i++)
		{
			CH4HauntedHouseController.SkullDoors skullDoors2 = this.m_SkullDoors[i];
			if (skullDoors2.Trigger == eventTrigger)
			{
				skullDoors = skullDoors2;
				break;
			}
		}
		if (skullDoors != null)
		{
			skullDoors.Door.Close();
		}
	}

	// Token: 0x06000900 RID: 2304 RVA: 0x0003A17C File Offset: 0x0003837C
	private void CartRideOnComplete()
	{
		this.m_Cart.transform.SetParent(this.m_Boris.CartParent);
		this.m_MonsterMusic.AudioSource.DOFade(0f, 1f).OnComplete(delegate
		{
			if (this.m_MonsterMusic)
			{
				this.m_MonsterMusic.Clear();
				this.m_MonsterMusic.AudioSource.volume = 1f;
				this.m_MonsterMusic = null;
			}
		});
		S13AudioManager.Instance.InvokeEvent("evt_haunted_house_cart_stop", 0f);
		base.SendOnComplete();
	}

	// Token: 0x06000901 RID: 2305 RVA: 0x0003A1EA File Offset: 0x000383EA
	private void DOEyeLookYoYo()
	{
		this.m_Eyes.DOLocalMove(this.m_EyesRight.localPosition, 2f, false).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
	}

	// Token: 0x06000902 RID: 2306 RVA: 0x0003A218 File Offset: 0x00038418
	protected override void OnDisposed()
	{
		if (this.m_PowerLever)
		{
			this.m_PowerLever.OnInteracted -= this.HandlePowerLeverOnInteracted;
		}
		this.m_WaypointPositions.Clear();
		this.m_WaypointPositions = null;
		this.m_PopupDict.Clear();
		this.m_PopupDict = null;
		this.m_LeverClip = null;
		this.m_MonsterWaltzClip = null;
		this.m_MonsterMusic = null;
		this.m_AliceHauntedHouseStart = null;
		this.m_AliceHauntedHouseRide = null;
		base.OnDisposed();
	}

	// Token: 0x040007E7 RID: 2023
	[Header("<Activating Haunted House>")]
	[SerializeField]
	private InteractablePowerLever m_PowerLever;

	// Token: 0x040007E8 RID: 2024
	[SerializeField]
	private MeshRenderer[] m_PowerCables;

	// Token: 0x040007E9 RID: 2025
	[SerializeField]
	private OcclusionPortal m_HauntedHouseOcclusionPortal;

	// Token: 0x040007EA RID: 2026
	[SerializeField]
	private List<Transform> m_ShuttersLeft;

	// Token: 0x040007EB RID: 2027
	[SerializeField]
	private List<Transform> m_ShuttersRight;

	// Token: 0x040007EC RID: 2028
	[SerializeField]
	private Transform m_Eyes;

	// Token: 0x040007ED RID: 2029
	[SerializeField]
	private Transform m_EyesLeft;

	// Token: 0x040007EE RID: 2030
	[SerializeField]
	private Transform m_EyesRight;

	// Token: 0x040007EF RID: 2031
	[SerializeField]
	private GameObject m_DarknessBlocker;

	// Token: 0x040007F0 RID: 2032
	[SerializeField]
	private Transform m_GateLeft;

	// Token: 0x040007F1 RID: 2033
	[SerializeField]
	private Transform m_GateRight;

	// Token: 0x040007F2 RID: 2034
	[Header("<Enter Haunted House")]
	[SerializeField]
	private CH4CartRide m_Cart;

	// Token: 0x040007F3 RID: 2035
	[SerializeField]
	private Transform m_CartWaypoints;

	// Token: 0x040007F4 RID: 2036
	[SerializeField]
	private List<CH4HauntedHouseController.SkullDoors> m_SkullDoors;

	// Token: 0x040007F5 RID: 2037
	[SerializeField]
	private List<CH4HauntedHouseController.Popups> m_Popups;

	// Token: 0x040007F6 RID: 2038
	[Header("Boris")]
	[SerializeField]
	private BruteBorisAi m_Boris;

	// Token: 0x040007F7 RID: 2039
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x040007F8 RID: 2040
	private List<Vector3> m_WaypointPositions = new List<Vector3>();

	// Token: 0x040007F9 RID: 2041
	private Dictionary<EventTrigger, CH4HauntedHouseController.Popups> m_PopupDict = new Dictionary<EventTrigger, CH4HauntedHouseController.Popups>();

	// Token: 0x040007FA RID: 2042
	private AudioClip m_LeverClip;

	// Token: 0x040007FB RID: 2043
	private AudioClip m_MonsterWaltzClip;

	// Token: 0x040007FC RID: 2044
	private AudioObject m_MonsterMusic;

	// Token: 0x040007FD RID: 2045
	private AudioClip[] m_AliceHauntedHouseStart;

	// Token: 0x040007FE RID: 2046
	private AudioClip[] m_AliceHauntedHouseRide;

	// Token: 0x040007FF RID: 2047
	private bool m_HasPopup;

	// Token: 0x02000545 RID: 1349
	[Serializable]
	private class SkullDoors
	{
		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06002A3A RID: 10810 RVA: 0x00103F35 File Offset: 0x00102135
		// (set) Token: 0x06002A3B RID: 10811 RVA: 0x00103F3D File Offset: 0x0010213D
		public bool HasMusic { get; private set; }

		// Token: 0x06002A3C RID: 10812 RVA: 0x00103F46 File Offset: 0x00102146
		public void SetMusic()
		{
			this.HasMusic = true;
		}

		// Token: 0x04002164 RID: 8548
		public GenericDoorController Door;

		// Token: 0x04002165 RID: 8549
		public EventTrigger Trigger;
	}

	// Token: 0x02000546 RID: 1350
	[Serializable]
	private class Popups
	{
		// Token: 0x04002167 RID: 8551
		public CH4PopupGhost Ghost;

		// Token: 0x04002168 RID: 8552
		public CH4PopupSkeleton Skeleton;

		// Token: 0x04002169 RID: 8553
		public EventTrigger Trigger;
	}
}
