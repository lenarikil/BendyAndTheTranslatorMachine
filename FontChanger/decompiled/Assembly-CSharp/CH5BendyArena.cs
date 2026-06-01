using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x020000E2 RID: 226
public class CH5BendyArena : BaseController
{
	// Token: 0x06000AC0 RID: 2752 RVA: 0x00043B90 File Offset: 0x00041D90
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_PillarRoomEntranceBrokenDoor.SetActive(false);
		this.m_Bendy.gameObject.SetActive(false);
		this.m_MazeExitTrigger.SetActive(false);
		for (int i = 0; i < this.m_HallwayLevers.Length; i++)
		{
			this.m_HallwayLevers[i].SetActive(false);
		}
		this.m_LeverClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Mainr_Power_Lever_Turn_On_01");
		this.m_InkDemonMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_TheInkDemon");
	}

	// Token: 0x06000AC1 RID: 2753 RVA: 0x00043C18 File Offset: 0x00041E18
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.BendyArenaObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.BendyArenaObjective.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x06000AC2 RID: 2754 RVA: 0x00043C7C File Offset: 0x00041E7C
	private void InternalActivate()
	{
		for (int i = 0; i < this.m_HallwayLevers.Length; i++)
		{
			InteractablePowerLever interactablePowerLever = this.m_HallwayLevers[i];
			interactablePowerLever.OnInteracted += this.HandleLeverOnInteracted;
			interactablePowerLever.OnComplete += this.HandleLeverOnComplete;
			interactablePowerLever.SetActive(true);
		}
		this.m_MusicObject = GameManager.Instance.AudioManager.Play(this.m_InkDemonMusic, AudioObjectType.MUSIC, -1, false);
		this.m_MusicObject.AudioSource.volume = 0f;
		this.m_MusicObject.AudioSource.DOFade(1f, 1f).SetEase(Ease.Linear).OnComplete(new TweenCallback(this.m_BendyChargeController.Activate));
	}

	// Token: 0x06000AC3 RID: 2755 RVA: 0x00043D38 File Offset: 0x00041F38
	private void ForceStart()
	{
	}

	// Token: 0x06000AC4 RID: 2756 RVA: 0x00043D3A File Offset: 0x00041F3A
	private void ForceComplete()
	{
		base.SendOnComplete();
	}

	// Token: 0x06000AC5 RID: 2757 RVA: 0x00043D44 File Offset: 0x00041F44
	private void HandleLeverOnInteracted(object sender, EventArgs e)
	{
		InteractablePowerLever interactablePowerLever = sender as InteractablePowerLever;
		interactablePowerLever.OnInteracted -= this.HandleLeverOnInteracted;
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_LeverClip, interactablePowerLever.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
	}

	// Token: 0x06000AC6 RID: 2758 RVA: 0x00043D90 File Offset: 0x00041F90
	private void HandleLeverOnComplete(object sender, EventArgs e)
	{
		(sender as InteractablePowerLever).OnComplete -= this.HandleLeverOnComplete;
		this.m_HallwayDoors[this.m_DoorIndex].Open();
		this.m_DoorIndex++;
		if (this.m_DoorIndex >= this.m_HallwayDoors.Length)
		{
			this.m_MazeExitTrigger.OnEnter += this.HandleMazeExitTriggerOnEnter;
			this.m_MazeExitTrigger.SetActive(true);
		}
	}

	// Token: 0x06000AC7 RID: 2759 RVA: 0x00043E08 File Offset: 0x00042008
	private void HandleMazeExitTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_MazeExitTrigger.OnEnter -= this.HandleMazeExitTriggerOnEnter;
		Sequence sequence = DOTween.Sequence();
		float num = 0.5f;
		for (int i = 0; i < this.m_HallwayDoors.Length; i++)
		{
			sequence.InsertCallback(num, new TweenCallback(this.m_HallwayDoors[i].Close));
			num += 0.15f;
		}
		sequence.InsertCallback(num, new TweenCallback(this.m_PillarRoomEntranceDoor.Open));
		if (this.m_MusicObject)
		{
			this.m_MusicObject.AudioSource.DOFade(0f, 2f).OnComplete(delegate
			{
				if (this.m_MusicObject)
				{
					this.m_MusicObject.Clear();
					this.m_MusicObject = null;
				}
			});
		}
		this.m_BendyChargeController.Deactivate();
		this.m_PowerStation.OnStartUpComplete += this.HandleOnStartUpComplete;
		this.m_PowerStation.OnPowerShutDown += this.HandlePowerStationOnPowerShutDown;
		this.m_PowerStation.Activate();
	}

	// Token: 0x06000AC8 RID: 2760 RVA: 0x00043F04 File Offset: 0x00042104
	private void HandleOnStartUpComplete(object sender, EventArgs e)
	{
		this.m_PowerStation.OnStartUpComplete -= this.HandleOnStartUpComplete;
		this.m_PillarRoomEntranceDoor.Close();
		for (int i = 0; i < this.m_Pillars.Length; i++)
		{
			this.m_Pillars[i].OnHit += this.HandlePillarOnHit;
			this.m_Pillars[i].TurnOn();
		}
		this.m_MusicObject = GameManager.Instance.AudioManager.Play(this.m_InkDemonMusic, AudioObjectType.MUSIC, -1, false);
		this.m_MusicObject.AudioSource.volume = 0f;
		this.m_MusicObject.AudioSource.DOFade(1f, 0.5f).SetEase(Ease.Linear);
		this.m_Bendy.gameObject.SetActive(true);
		Vector3 vector = this.m_Bendy.transform.position + Vector3.up * 3f;
		GameManager.Instance.GameCamera.FreeRoamCam.DOLookAt(vector, 0.5f, AxisConstraint.None, null).SetEase(Ease.InOutQuad).OnComplete(new TweenCallback(GameManager.Instance.GameCamera.ExitFreeRoamCam));
	}

	// Token: 0x06000AC9 RID: 2761 RVA: 0x0004403B File Offset: 0x0004223B
	private void HandlePillarOnHit(object sender, EventArgs e)
	{
		(sender as CH5ArenaPillar).OnHit -= this.HandlePillarOnHit;
		this.m_PowerStation.PowerDown();
	}

	// Token: 0x06000ACA RID: 2762 RVA: 0x00044060 File Offset: 0x00042260
	private void HandlePowerStationOnPowerShutDown(object sender, EventArgs e)
	{
		this.m_PowerStation.OnPowerShutDown -= this.HandlePowerStationOnPowerShutDown;
		if (this.m_MusicObject)
		{
			this.m_MusicObject.Clear();
			this.m_MusicObject = null;
		}
		RenderSettings.ambientIntensity = 0f;
		this.m_Bendy.gameObject.SetActive(false);
		this.m_Lights.SetActive(false);
		for (int i = 0; i < this.m_LightFixtures.Length; i++)
		{
			this.m_LightFixtures[i].TurnOff();
		}
		this.m_PillarRoomEntranceDoor.gameObject.SetActive(false);
		this.m_PillarRoomEntranceBrokenDoor.SetActive(true);
		this.m_PillarRoomExitDoor.Open();
		DOTween.Sequence().InsertCallback(4f, delegate
		{
			DOTweenUtil.DOAmbientLightColor(1f, 9f, null);
		});
		base.SendOnComplete();
	}

	// Token: 0x06000ACB RID: 2763 RVA: 0x00044147 File Offset: 0x00042347
	protected override void OnDisposed()
	{
		this.m_LeverClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000985 RID: 2437
	[SerializeField]
	private EventTrigger m_MazeExitTrigger;

	// Token: 0x04000986 RID: 2438
	[SerializeField]
	private Ch5BeastBendyChargeController m_BendyChargeController;

	// Token: 0x04000987 RID: 2439
	[SerializeField]
	private GenericDoorController m_PillarRoomEntranceDoor;

	// Token: 0x04000988 RID: 2440
	[SerializeField]
	private GameObject m_PillarRoomEntranceBrokenDoor;

	// Token: 0x04000989 RID: 2441
	[SerializeField]
	private CH5ArenaPillar[] m_Pillars;

	// Token: 0x0400098A RID: 2442
	[SerializeField]
	private GameObject m_Lights;

	// Token: 0x0400098B RID: 2443
	[SerializeField]
	private LightFixtureController[] m_LightFixtures;

	// Token: 0x0400098C RID: 2444
	[SerializeField]
	private GenericDoorController m_PillarRoomExitDoor;

	// Token: 0x0400098D RID: 2445
	[SerializeField]
	private GenericDoorController[] m_HallwayDoors;

	// Token: 0x0400098E RID: 2446
	[SerializeField]
	private InteractablePowerLever[] m_HallwayLevers;

	// Token: 0x0400098F RID: 2447
	[Header("Final Bendy")]
	[SerializeField]
	private BeastBendy_Ai m_Bendy;

	// Token: 0x04000990 RID: 2448
	[SerializeField]
	private CH5PowerStation m_PowerStation;

	// Token: 0x04000991 RID: 2449
	private AudioClip m_LeverClip;

	// Token: 0x04000992 RID: 2450
	private AudioClip m_InkDemonMusic;

	// Token: 0x04000993 RID: 2451
	private AudioObject m_MusicObject;

	// Token: 0x04000994 RID: 2452
	private int m_DoorIndex;
}
