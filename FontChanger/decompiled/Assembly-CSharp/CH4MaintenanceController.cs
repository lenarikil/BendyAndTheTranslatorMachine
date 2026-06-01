using System;
using Ai;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000BC RID: 188
public class CH4MaintenanceController : BaseController
{
	// Token: 0x0600090D RID: 2317 RVA: 0x0003A613 File Offset: 0x00038813
	public override void Init()
	{
		base.Init();
		this.m_PalletLift.position = this.m_PalletLoweredLocation.position;
		this.m_Projectionist.SetThought(AiThought.Inactive);
	}

	// Token: 0x0600090E RID: 2318 RVA: 0x0003A640 File Offset: 0x00038840
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_HeartClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_thickinkpickup");
		this.m_LightClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Light_Switch_Sammys_Room_01");
		this.m_LeverClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Mainr_Power_Lever_Turn_On_01");
		this.m_MusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH3/MUS_CH3_reelfearloop");
		this.m_EntranceMusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH4/MUS_OldLightHead");
		this.m_MaintenanceLever.Disable();
		this.m_MaintenanceEnterTrigger.SetActive(false);
		this.m_ForceProjectionistChase.SetActive(false);
		this.m_BrokenHatchDoor.SetActive(false);
		this.m_HatchDoor.ForceOpen();
		this.m_Trunk.SetActive(false);
		this.m_Disc.SetActive(false);
		this.m_InteractableHearts.SetActive(false);
		this.m_ChaseProjectionistStartPosition = this.m_ChaseProjectionist.transform.position;
		this.m_ChaseProjectionistStartRotation = this.m_ChaseProjectionist.transform.rotation;
	}

	// Token: 0x0600090F RID: 2319 RVA: 0x0003A748 File Offset: 0x00038948
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.MaintenanceObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.MaintenanceObjective.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.m_Trunk.SetActive(false);
		this.m_Disc.SetActive(false);
		this.m_MaintenanceDoor.Open();
		GameManager.Instance.CurrentChapter.DeathController.OnSpawned += this.HandlePlayerOnSpawned;
		this.m_MaintenanceEnterTrigger.OnEnter += this.HandleMaintenanceEnterTriggerOnEnter;
		this.m_MaintenanceEnterTrigger.SetActive(true);
	}

	// Token: 0x06000910 RID: 2320 RVA: 0x0003A80C File Offset: 0x00038A0C
	private void ForceStart()
	{
		this.m_Trunk.SetActive(true);
		this.m_Disc.OnInteracted += this.HandleDiscOnInteracted;
		this.m_Disc.SetActive(true);
		this.m_MaintenanceLever.ForceComplete();
		this.m_PalletLiftLever.ForceOpen();
		this.m_PalletLift.position = this.m_PalletRaisedLocation.position;
		this.m_MaintenanceDoor.ForceOpen();
		this.CheckInternecion();
	}

	// Token: 0x06000911 RID: 2321 RVA: 0x0003A888 File Offset: 0x00038A88
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH4_save_point_11", 0f);
		if (this.m_Projectionist)
		{
			this.m_Projectionist.Dispose();
		}
		if (this.m_ChaseProjectionist)
		{
			this.m_ChaseProjectionist.Dispose();
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.HasPlunger)
		{
			this.m_Disc.Dispose();
		}
		else
		{
			this.m_Disc.OnInteracted += this.HandleDiscOnInteracted;
			this.m_Disc.SetActive(true);
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[4] == GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[4] * 414)
		{
			this.m_HatchDoor.ForceOpen();
		}
		else
		{
			this.m_BendyProjFight.ForceComplete();
			this.m_BrokenHatchDoor.SetActive(true);
			this.m_HatchDoor.gameObject.SetActive(false);
		}
		this.m_MaintenanceLever.ForceComplete();
		this.m_PalletLiftLever.ForceOpen();
		this.m_PalletLift.position = this.m_PalletRaisedLocation.position;
		this.m_Trunk.SetActive(true);
		this.m_Disc.OnInteracted += this.HandleDiscOnInteracted;
		this.m_Disc.SetActive(true);
		this.m_MaintenanceDoor.ForceOpen();
		this.m_PowerStation.ForceActivatePower();
		base.SendOnComplete();
	}

	// Token: 0x06000912 RID: 2322 RVA: 0x0003AA10 File Offset: 0x00038C10
	private void HandleMaintenanceEnterTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_MaintenanceEnterTrigger.OnEnter -= this.HandleMaintenanceEnterTriggerOnEnter;
		this.m_HatchDoor.ForceClose();
		this.m_MaintenanceDoor.Close();
		this.m_Projectionist.SetThought(AiThought.UseWaypoints);
		this.ActivateProjectionist();
		GameManager.Instance.AudioManager.Play(this.m_EntranceMusicClip, AudioObjectType.MUSIC, 0, false);
		this.m_LMS.OnInteract += this.HandleLMSPreFightInteract;
		this.m_InteractableHearts.OnInteracted += this.HandleInteractableHeartsOnInteracted;
		this.m_InteractableHearts.SetActive(true);
		this.m_PalletLiftLever.OnInteracted += this.HandleOnLiftLeverActivated;
		this.m_PalletLiftLever.SetActive(true);
	}

	// Token: 0x06000913 RID: 2323 RVA: 0x0003AAD4 File Offset: 0x00038CD4
	private void HandleInteractableHeartsOnInteracted(object sender, EventArgs e)
	{
		if (!this.m_HasInteractedWithHearts)
		{
			this.m_HasInteractedWithHearts = true;
			GameManager.Instance.AudioManager.Play(this.m_HeartClip, AudioObjectType.SOUND_EFFECT, 0, false);
			if (this.m_Projectionist && this.m_Projectionist.CurrentThought != AiThought.Die)
			{
				this.m_Projectionist.SetVectorPoint(GameManager.Instance.Player.transform.position);
				this.m_Projectionist.SetUseRunForWaypoints(true);
				this.m_Projectionist.SetThought(AiThought.MoveToPoint);
			}
			DOTween.Sequence().InsertCallback(2f, delegate
			{
				this.m_HasInteractedWithHearts = false;
			});
		}
	}

	// Token: 0x06000914 RID: 2324 RVA: 0x0003AB7C File Offset: 0x00038D7C
	private void HandleOnLiftLeverActivated(object sender, EventArgs e)
	{
		this.m_PalletLiftLever.OnInteracted -= this.HandleOnLiftLeverActivated;
		GameManager.Instance.AudioManager.Play(this.m_LeverClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_PalletLift.DOMoveY(this.m_PalletRaisedLocation.position.y, 3f, false).SetEase(Ease.InOutQuad);
		this.m_ActiveWaypoints = this.m_StartWatpointList;
		this.m_Projectionist.UpdateWaypointList(this.m_ActiveWaypoints.Waypoints, false);
		if (!this.m_Projectionist.CurrentTarget)
		{
			this.m_Projectionist.SetTarget(GameManager.Instance.Player.transform);
			this.m_Projectionist.ForceOnSpotted();
		}
		this.m_MaintenanceLever.OnComplete += this.HandleMaintenanceLeverOnComplete;
		this.m_MaintenanceLever.Activate(false);
	}

	// Token: 0x06000915 RID: 2325 RVA: 0x0003AC60 File Offset: 0x00038E60
	private void HandleMaintenanceLeverOnComplete(object sender, EventArgs e)
	{
		this.m_MaintenanceLever.OnComplete -= this.HandleMaintenanceLeverOnComplete;
		if (this.m_Projectionist)
		{
			this.m_Projectionist.Dispose();
		}
		this.StopMusic();
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		sequence.Insert(num, DOTweenUtil.DOAmbientLightColor(6f, 0.2f, null).SetEase(Ease.Linear));
		num += 0.2f;
		sequence.Insert(num, DOTweenUtil.DOAmbientLightColor(0f, 0.01f, null).SetEase(Ease.Linear));
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.AudioManager.Play(this.m_LightClip, AudioObjectType.SOUND_EFFECT, 0, false);
		});
		num += 2f;
		sequence.InsertCallback(num, delegate
		{
			DOTweenUtil.DOAmbientLightColor(1f, 4.5f, null).SetEase(Ease.Linear);
		});
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[4] == GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[4] * 414)
		{
			this.m_HatchDoor.ForceOpen();
			this.m_MaintenanceDoor.Open();
			this.ActivatePowerStation();
			return;
		}
		this.m_ForceProjectionistChase.OnEnter += this.HandleOnChaseTriggerEnter;
		this.m_ForceProjectionistChase.SetActive(true);
	}

	// Token: 0x06000916 RID: 2326 RVA: 0x0003ADB4 File Offset: 0x00038FB4
	private void CheckInternecion()
	{
		if (this.m_Projectionist)
		{
			this.m_Projectionist.Dispose();
		}
		if (this.m_ChaseProjectionist)
		{
			this.m_ChaseProjectionist.Dispose();
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[4] == GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[4] * 414)
		{
			this.m_HatchDoor.ForceOpen();
			this.m_MaintenanceDoor.Open();
			this.ActivatePowerStation();
			return;
		}
		this.m_BendyProjFight.ForceComplete();
		this.m_BrokenHatchDoor.SetActive(true);
		this.m_HatchDoor.gameObject.SetActive(false);
		this.ActivatePowerStation();
	}

	// Token: 0x06000917 RID: 2327 RVA: 0x0003AE7C File Offset: 0x0003907C
	private void ActivatePowerStation()
	{
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.MaintenanceObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		this.m_PowerStation.OnPowerActivated += this.HandlePowerStationOnPowerActivated;
		this.m_PowerStation.ActivatePower();
	}

	// Token: 0x06000918 RID: 2328 RVA: 0x0003AEDC File Offset: 0x000390DC
	private void ActivateProjectionist()
	{
		this.m_Projectionist.gameObject.SetActive(true);
		this.m_ActiveWaypoints = this.m_DownstairsWaypoints;
		this.m_Projectionist.OnRetreat += this.HandleProjectionistOnRetreat;
		this.m_Projectionist.OnSpotted += this.HandleProjectionstOnSpotted;
		this.m_Projectionist.OnWaypointComplete += this.HandleProjectionistWaypointComplete;
		this.m_Projectionist.OnDeath += this.HandleProjectionistOnDeath;
		this.m_Projectionist.UpdateWaypointList(this.m_ActiveWaypoints.Waypoints, true);
	}

	// Token: 0x06000919 RID: 2329 RVA: 0x0003AF7C File Offset: 0x0003917C
	private void HandleProjectionstOnSpotted(object sender, EventArgs e)
	{
		if (!this.m_MusicIsPlaying)
		{
			if (this.m_MusicObject)
			{
				this.m_MusicObject.AudioSource.DOKill(false);
				this.m_MusicObject.Clear();
				this.m_MusicObject = null;
			}
			this.m_MusicObject = GameManager.Instance.AudioManager.Play(this.m_MusicClip, AudioObjectType.MUSIC, -1, false);
			this.m_MusicIsPlaying = true;
		}
	}

	// Token: 0x0600091A RID: 2330 RVA: 0x0003AFE7 File Offset: 0x000391E7
	private void HandleProjectionistOnRetreat(object sender, EventArgs e)
	{
		this.StopMusic();
	}

	// Token: 0x0600091B RID: 2331 RVA: 0x0003AFF0 File Offset: 0x000391F0
	private void HandleProjectionistOnDeath(object sender, EventArgs e)
	{
		this.StopMusic();
		this.m_Projectionist.OnRetreat -= this.HandleProjectionistOnRetreat;
		this.m_Projectionist.OnSpotted -= this.HandleProjectionstOnSpotted;
		this.m_Projectionist.OnWaypointComplete -= this.HandleProjectionistWaypointComplete;
		this.m_Projectionist.OnSpotted -= this.HandleProjectionistOnDeath;
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[4] != -1)
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[4] = GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[4] * 414;
			GameManager.Instance.GameDataManager.Save(true, false);
		}
	}

	// Token: 0x0600091C RID: 2332 RVA: 0x0003B0CC File Offset: 0x000392CC
	private void HandleProjectionistWaypointComplete(object sender, EventArgs e)
	{
		this.m_Projectionist.OnWaypointComplete -= this.HandleProjectionistWaypointComplete;
		this.m_Projectionist.OnWaypointComplete += this.HandleProjectionistWaypointComplete;
		this.m_Projectionist.UpdateWaypointList(this.m_ActiveWaypoints.Waypoints, true);
	}

	// Token: 0x0600091D RID: 2333 RVA: 0x0003B120 File Offset: 0x00039320
	private void HandleOnChaseTriggerEnter(object sender, EventArgs e)
	{
		this.m_ForceProjectionistChase.OnEnter -= this.HandleMaintenanceEnterTriggerOnEnter;
		this.m_ForceProjectionistChase.SetActive(false);
		this.m_ChaseProjectionist.gameObject.SetActive(true);
		this.m_ChaseProjectionist.OnSpotted += this.HandleProjectionstOnSpotted;
		this.m_ChaseProjectionist.transform.position = this.m_ChaseProjectionistStartPosition;
		this.m_ChaseProjectionist.Reset();
		DOTween.Sequence().InsertCallback(0.1f, delegate
		{
			this.m_ChaseProjectionist.SetTarget(GameManager.Instance.Player.transform);
			this.m_ChaseProjectionist.ForceOnSpotted();
			this.m_ChaseProjectionist.SetThought(AiThought.Attack);
		});
		this.m_LMS.OnInteract -= this.HandleLMSPreFightInteract;
		this.m_LMS.OnInteract += this.HandleLMSOnInteract;
	}

	// Token: 0x0600091E RID: 2334 RVA: 0x0003B1E3 File Offset: 0x000393E3
	private void HandleLMSPreFightInteract(object sender, EventArgs e)
	{
		this.StopMusic();
	}

	// Token: 0x0600091F RID: 2335 RVA: 0x0003B1EC File Offset: 0x000393EC
	private void HandleLMSOnInteract(object sender, EventArgs e)
	{
		this.m_LMS.OnInteract -= this.HandleLMSOnInteract;
		GameManager.Instance.Player.SetInteraction(false);
		this.StopMusic();
		this.m_Trunk.SetActive(true);
		this.m_Disc.OnInteracted += this.HandleDiscOnInteracted;
		this.m_Disc.SetActive(true);
		this.m_ChaseProjectionist.gameObject.SetActive(false);
		this.m_BendyProjFight.OnComplete += this.HandleBendyProjFightOnComplete;
		this.m_BendyProjFight.Activate();
	}

	// Token: 0x06000920 RID: 2336 RVA: 0x0003B288 File Offset: 0x00039488
	private void HandleBendyProjFightOnComplete(object sender, EventArgs e)
	{
		this.m_BendyProjFight.OnComplete -= this.HandleBendyProjFightOnComplete;
		GameManager.Instance.Player.SetInteraction(true);
		this.m_BrokenHatchDoor.SetActive(true);
		this.m_HatchDoor.gameObject.SetActive(false);
		this.m_MaintenanceDoor.Open();
		this.ActivatePowerStation();
	}

	// Token: 0x06000921 RID: 2337 RVA: 0x0003B2EA File Offset: 0x000394EA
	private void HandleDiscOnInteracted(object sender, EventArgs e)
	{
		this.m_Disc.OnInteracted -= this.HandleDiscOnInteracted;
		this.m_Disc.Dispose();
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.HasPlunger = true;
	}

	// Token: 0x06000922 RID: 2338 RVA: 0x0003B328 File Offset: 0x00039528
	private void HandlePowerStationOnPowerActivated(object sender, EventArgs e)
	{
		this.m_PowerStation.OnPowerActivated -= this.HandlePowerStationOnPowerActivated;
		GameManager.Instance.CurrentChapter.DeathController.OnSpawned -= this.HandlePlayerOnSpawned;
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.MaintenanceObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x06000923 RID: 2339 RVA: 0x0003B3A4 File Offset: 0x000395A4
	private void HandlePlayerOnSpawned(object sender, EventArgs e)
	{
		this.StopMusic();
		if (this.m_Projectionist)
		{
			this.m_Projectionist.transform.position = this.m_ActiveWaypoints.Waypoints[0].transform.position;
			this.m_Projectionist.OnWaypointComplete -= this.HandleProjectionistWaypointComplete;
			this.m_Projectionist.OnWaypointComplete += this.HandleProjectionistWaypointComplete;
			this.m_Projectionist.UpdateWaypointList(this.m_ActiveWaypoints.Waypoints, true);
		}
		if (this.m_ChaseProjectionist.isActiveAndEnabled)
		{
			this.m_ChaseProjectionist.transform.position = this.m_ProjectionistStandPosition.position;
			this.m_ChaseProjectionist.Reset();
			this.m_ChaseProjectionist.transform.rotation = this.m_ChaseProjectionistStartRotation;
			this.m_ForceProjectionistChase.OnEnter += this.HandleOnChaseTriggerEnter;
			this.m_ForceProjectionistChase.ResetTrigger();
			this.m_ForceProjectionistChase.SetActive(true);
		}
	}

	// Token: 0x06000924 RID: 2340 RVA: 0x0003B4AC File Offset: 0x000396AC
	private void StopMusic()
	{
		this.m_MusicIsPlaying = false;
		if (this.m_MusicObject)
		{
			this.m_MusicObject.AudioSource.DOKill(false);
			this.m_MusicObject.AudioSource.DOFade(0f, 2f).OnComplete(delegate
			{
				if (this.m_MusicObject)
				{
					this.m_MusicObject.Clear();
					this.m_MusicObject = null;
				}
			});
		}
	}

	// Token: 0x06000925 RID: 2341 RVA: 0x0003B50C File Offset: 0x0003970C
	protected override void OnDisposed()
	{
		if (this.m_MaintenanceLever)
		{
			this.m_MaintenanceLever.OnComplete -= this.HandleMaintenanceLeverOnComplete;
		}
		GameManager.Instance.CurrentChapter.DeathController.OnSpawned -= this.HandlePlayerOnSpawned;
		this.m_HeartClip = null;
		this.m_LightClip = null;
		this.m_LeverClip = null;
		this.m_MusicClip = null;
		this.m_MusicObject = null;
		base.OnDisposed();
	}

	// Token: 0x04000805 RID: 2053
	[Header("[Power Station]")]
	[SerializeField]
	private CH4WarehousePowerStation m_PowerStation;

	// Token: 0x04000806 RID: 2054
	[Header("Objective: Maintenance Power")]
	[SerializeField]
	private CH3LeverLight m_MaintenanceLever;

	// Token: 0x04000807 RID: 2055
	[SerializeField]
	private EventTrigger m_MaintenanceEnterTrigger;

	// Token: 0x04000808 RID: 2056
	[SerializeField]
	private GenericDoorController m_MaintenanceDoor;

	// Token: 0x04000809 RID: 2057
	[SerializeField]
	private ProjectionistAi m_Projectionist;

	// Token: 0x0400080A RID: 2058
	[SerializeField]
	private WaypointList m_StartWatpointList;

	// Token: 0x0400080B RID: 2059
	[SerializeField]
	private WaypointList m_DownstairsWaypoints;

	// Token: 0x0400080C RID: 2060
	[Header("Fight")]
	[SerializeField]
	private EventTrigger m_ForceProjectionistChase;

	// Token: 0x0400080D RID: 2061
	[SerializeField]
	private LittleMiracleStationController m_LMS;

	// Token: 0x0400080E RID: 2062
	[SerializeField]
	private GenericDoorController m_HatchDoor;

	// Token: 0x0400080F RID: 2063
	[SerializeField]
	private GameObject m_BrokenHatchDoor;

	// Token: 0x04000810 RID: 2064
	[SerializeField]
	private CH4ProjectionistBendyFight m_BendyProjFight;

	// Token: 0x04000811 RID: 2065
	[SerializeField]
	private ProjectionistAi m_ChaseProjectionist;

	// Token: 0x04000812 RID: 2066
	[Header("<Pallet Lift>")]
	[SerializeField]
	private InteractablePowerLever m_PalletLiftLever;

	// Token: 0x04000813 RID: 2067
	[SerializeField]
	private Transform m_PalletLift;

	// Token: 0x04000814 RID: 2068
	[SerializeField]
	private Transform m_PalletLoweredLocation;

	// Token: 0x04000815 RID: 2069
	[SerializeField]
	private Transform m_PalletRaisedLocation;

	// Token: 0x04000816 RID: 2070
	[Header("Other")]
	[SerializeField]
	private InteractableTrunk m_Trunk;

	// Token: 0x04000817 RID: 2071
	[SerializeField]
	private Interactable m_Disc;

	// Token: 0x04000818 RID: 2072
	[SerializeField]
	private Transform m_ProjectionistStandPosition;

	// Token: 0x04000819 RID: 2073
	[SerializeField]
	private Interactable m_InteractableHearts;

	// Token: 0x0400081A RID: 2074
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x0400081B RID: 2075
	private WaypointList m_ActiveWaypoints;

	// Token: 0x0400081C RID: 2076
	private AudioClip m_LightClip;

	// Token: 0x0400081D RID: 2077
	private AudioClip m_LeverClip;

	// Token: 0x0400081E RID: 2078
	private AudioClip m_HeartClip;

	// Token: 0x0400081F RID: 2079
	private AudioObject m_MusicObject;

	// Token: 0x04000820 RID: 2080
	private AudioClip m_MusicClip;

	// Token: 0x04000821 RID: 2081
	private AudioClip m_EntranceMusicClip;

	// Token: 0x04000822 RID: 2082
	private bool m_MusicIsPlaying;

	// Token: 0x04000823 RID: 2083
	private Vector3 m_ChaseProjectionistStartPosition;

	// Token: 0x04000824 RID: 2084
	private Quaternion m_ChaseProjectionistStartRotation;

	// Token: 0x04000825 RID: 2085
	private bool m_HasInteractedWithHearts;
}
