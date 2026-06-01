using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x0200006A RID: 106
public class CH2RecordingStudioController : BaseController
{
	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x06000441 RID: 1089 RVA: 0x0001A4E1 File Offset: 0x000186E1
	// (set) Token: 0x06000442 RID: 1090 RVA: 0x0001A4E9 File Offset: 0x000186E9
	public bool IsTiming { get; private set; }

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x06000443 RID: 1091 RVA: 0x0001A4F2 File Offset: 0x000186F2
	// (set) Token: 0x06000444 RID: 1092 RVA: 0x0001A4FA File Offset: 0x000186FA
	public bool IsSuccess { get; private set; }

	// Token: 0x170000AB RID: 171
	// (get) Token: 0x06000445 RID: 1093 RVA: 0x0001A503 File Offset: 0x00018703
	// (set) Token: 0x06000446 RID: 1094 RVA: 0x0001A50B File Offset: 0x0001870B
	public bool IsDoorOpening { get; private set; }

	// Token: 0x170000AC RID: 172
	// (get) Token: 0x06000447 RID: 1095 RVA: 0x0001A514 File Offset: 0x00018714
	// (set) Token: 0x06000448 RID: 1096 RVA: 0x0001A51C File Offset: 0x0001871C
	public List<int> InstrumentOrder { get; private set; }

	// Token: 0x06000449 RID: 1097 RVA: 0x0001A528 File Offset: 0x00018728
	public override void InitOnComplete()
	{
		this.m_ProjectorRunningWildClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Projector_Running_Wild_01");
		this.m_PianoJumpscareClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Piano_Lid_Close_Jumpscare");
		this.m_ProjectorClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Projector_Switch_Turn_On_01");
		this.m_HenryClip10 = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Henry/DIA_CH2_HENRY_10");
		this.m_StrikeUpTheBandMax = this.m_BendyCutouts.Count;
		for (int i = 0; i < this.m_Instruments.Count; i++)
		{
			InteractableMusicalInstrument interactableMusicalInstrument = this.m_Instruments[i];
			if (interactableMusicalInstrument.InstrumentType == InstrumentType.PIANO)
			{
				interactableMusicalInstrument.SetActive(false);
			}
			interactableMusicalInstrument.OnNotePlayed += this.HandleInstrumentOnNotePlayed;
		}
		this.GenerateCutoutPositions();
		this.m_LightController.TurnOff();
		foreach (object obj in this.m_Lights.transform.parent)
		{
			Transform transform = (Transform)obj;
			if (transform.name == "Sanctuary_Light REPLACEMENT")
			{
				this.m_Lights = transform.gameObject;
				break;
			}
		}
		this.m_Lights.SetActive(false);
		this.m_ProjectorController.InitTurnOff();
		this.m_ProjectorInteract.OnInteracted += this.HandleProjectorOnInteracted;
		this.m_ProjectorInteract.SetActive(true);
		this.m_PianoJumpscare.OnEnter += this.HandlePianoJumpscareOnEnter;
		this.m_PianoJumpscare.SetActive(true);
		this.m_LowerTrigger.OnEnter += this.HandleLowerTriggerOnEnter;
		this.m_LowerTrigger.SetActive(true);
		this.m_UpperTrigger.OnEnter += this.HandleUpperTriggerOnEnter;
		this.m_UpperTrigger.SetActive(true);
	}

	// Token: 0x0600044A RID: 1098 RVA: 0x0001A708 File Offset: 0x00018908
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.MusicPuzzleObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.MusicPuzzleObjective.IsStarted)
		{
			this.m_ClosetDoor.ForceOpen(145f);
			this.m_CanSolve = true;
			GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_SANCTUARY", "OBJECTIVES/CH2_OBJECTIVE_SANCTUARY_TIP", 0f, false, 0f));
		}
		else
		{
			this.m_AudioLogController.OnFavoriteSongObjective += this.HandleFavoriteSongObjectiveOnActive;
		}
		this.m_AudioLogController.ActivateFavoriteSong();
	}

	// Token: 0x0600044B RID: 1099 RVA: 0x0001A7C0 File Offset: 0x000189C0
	private void HandleFavoriteSongObjectiveOnActive(object sender, EventArgs e)
	{
		GameManager.Instance.GameData.CurrentSaveFile.CH2Data.MusicPuzzleObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		this.m_CanSolve = true;
	}

	// Token: 0x0600044C RID: 1100 RVA: 0x0001A7FC File Offset: 0x000189FC
	private void GenerateCutoutPositions()
	{
		this.m_BendyCutouts.Shuffle<Transform>();
		this.m_StagePositions.Shuffle<Transform>();
		this.m_BalconyPositions.Shuffle<Transform>();
		for (int i = 0; i < this.m_StrikeUpTheBandMax; i++)
		{
			CH2RecordingStudioController.Cutout cutout = new CH2RecordingStudioController.Cutout
			{
				Trans = this.m_BendyCutouts[i],
				StagePosition = this.m_StagePositions[i].position,
				StageRotation = this.m_StagePositions[i].rotation,
				BalconyPosition = this.m_BalconyPositions[i].position,
				BalconyRotation = this.m_BalconyPositions[i].rotation
			};
			this.m_ActiveCutouts.Add(cutout);
		}
	}

	// Token: 0x0600044D RID: 1101 RVA: 0x0001A8C1 File Offset: 0x00018AC1
	public void GeneratePuzzle()
	{
		this.InstrumentOrder = new List<int>();
		this.SetupInstruments();
		this.InstrumentOrder.Shuffle<int>();
	}

	// Token: 0x0600044E RID: 1102 RVA: 0x0001A8E0 File Offset: 0x00018AE0
	private void SetupInstruments()
	{
		if (this.m_AvailableInstruments != null)
		{
			this.m_AvailableInstruments.Clear();
			this.m_AvailableInstruments = null;
		}
		this.m_AvailableInstruments = new List<CH2RecordingStudioController.Instrument>();
		this.m_AvailableInstruments.Add(new CH2RecordingStudioController.Instrument
		{
			InstrumentType = InstrumentType.BANJO,
			AvailableMax = 2
		});
		this.m_AvailableInstruments.Add(new CH2RecordingStudioController.Instrument
		{
			InstrumentType = InstrumentType.DRUM,
			AvailableMax = 2
		});
		this.m_AvailableInstruments.Add(new CH2RecordingStudioController.Instrument
		{
			InstrumentType = InstrumentType.BASS_FIDDLE,
			AvailableMax = 2
		});
		this.m_AvailableInstruments.Add(new CH2RecordingStudioController.Instrument
		{
			InstrumentType = InstrumentType.VIOLIN,
			AvailableMax = 2
		});
		this.m_AvailableInstruments.Add(new CH2RecordingStudioController.Instrument
		{
			InstrumentType = InstrumentType.PIANO,
			AvailableMax = 2
		});
		for (int i = 0; i < 4; i++)
		{
			this.FindNextInstrument();
		}
	}

	// Token: 0x0600044F RID: 1103 RVA: 0x0001A9BC File Offset: 0x00018BBC
	private void FindNextInstrument()
	{
		int num = Random.Range(0, this.m_AvailableInstruments.Count);
		if (this.m_AvailableInstruments[num].AvailableMax <= 0)
		{
			this.FindNextInstrument();
			return;
		}
		this.m_AvailableInstruments[num].AvailableMax--;
		this.InstrumentOrder.Add(num);
	}

	// Token: 0x06000450 RID: 1104 RVA: 0x0001AA1C File Offset: 0x00018C1C
	private void Update()
	{
		if (GameManager.Instance.isPaused)
		{
			return;
		}
		if (this.IsSuccess && this.m_IsCompleted && !this.IsDoorOpening && this.m_CanSolve)
		{
			this.DOSuccess();
		}
		if (this.IsTiming && !this.m_IsCompleted)
		{
			this.DOTimer();
		}
	}

	// Token: 0x06000451 RID: 1105 RVA: 0x0001AA72 File Offset: 0x00018C72
	private void DOTimer()
	{
		this.m_Timer += Time.deltaTime;
		if (this.m_Timer > this.m_TimerMax)
		{
			this.Reset();
		}
	}

	// Token: 0x06000452 RID: 1106 RVA: 0x0001AA9C File Offset: 0x00018C9C
	private void DOSuccess()
	{
		this.m_SuccessTimer += Time.deltaTime;
		if (this.m_SuccessTimer > this.m_SuccessTimerMax)
		{
			this.IsDoorOpening = true;
			GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_ENTER_SANCTUARY", string.Empty, 4f, false, 0f));
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.MY_FAVORITE_SONG);
			this.m_LightController.TurnOn();
			this.m_Lights.SetActive(true);
			this.TurnOffProjector();
			this.OpenGate();
		}
	}

	// Token: 0x06000453 RID: 1107 RVA: 0x0001AB2C File Offset: 0x00018D2C
	private void HandlePianoJumpscareOnEnter(object sender, EventArgs e)
	{
		this.m_PianoJumpscare.OnEnter -= this.HandlePianoJumpscareOnEnter;
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_PianoJumpscareClip, this.m_PianoLid.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_PianoLid.DOKill(false);
		this.m_PianoLid.DOLocalRotate(Vector3.zero, 0.5f, RotateMode.Fast).SetEase(Ease.OutBounce).OnComplete(new TweenCallback(this.PianoJumpscareOnComplete));
	}

	// Token: 0x06000454 RID: 1108 RVA: 0x0001ABB4 File Offset: 0x00018DB4
	private void PianoJumpscareOnComplete()
	{
		for (int i = 0; i < this.m_Instruments.Count; i++)
		{
			InteractableMusicalInstrument interactableMusicalInstrument = this.m_Instruments[i];
			if (interactableMusicalInstrument.InstrumentType == InstrumentType.PIANO)
			{
				interactableMusicalInstrument.SetActive(true);
			}
		}
	}

	// Token: 0x06000455 RID: 1109 RVA: 0x0001ABF4 File Offset: 0x00018DF4
	private void HandleInstrumentOnNotePlayed(object sender, EventArgs e)
	{
		if (!this.IsTiming || this.m_IsCompleted)
		{
			return;
		}
		InteractableMusicalInstrument interactableMusicalInstrument = (InteractableMusicalInstrument)sender;
		if (interactableMusicalInstrument == null)
		{
			return;
		}
		this.m_InstrumentsPlayed.Add((int)interactableMusicalInstrument.InstrumentType);
		if (this.InstrumentOrder.Count == this.m_InstrumentsPlayed.Count)
		{
			for (int i = 0; i < this.InstrumentOrder.Count; i++)
			{
				if (this.InstrumentOrder[i] != this.m_InstrumentsPlayed[i])
				{
					this.IsSuccess = false;
					break;
				}
				this.IsSuccess = true;
			}
		}
		if (this.m_InstrumentsPlayed.Count > 4)
		{
			this.Reset();
			return;
		}
		if (this.IsSuccess)
		{
			this.IsTiming = false;
			this.m_IsCompleted = true;
			this.m_Timer = 0f;
			if (this.m_StrikeUpTheBandCount >= this.m_StrikeUpTheBandMax)
			{
				GameManager.Instance.AchievementManager.SetAchievement(AchievementName.STRIKE_UP_THE_BAND);
				return;
			}
		}
		else if (!this.IsSuccess && this.m_InstrumentsPlayed.Count == 4)
		{
			this.Reset();
		}
	}

	// Token: 0x06000456 RID: 1110 RVA: 0x0001AD00 File Offset: 0x00018F00
	private void Reset()
	{
		this.IsSuccess = false;
		this.m_Timer = 0f;
		this.IsTiming = false;
		this.IsSuccess = false;
		this.TurnOffProjector();
		this.m_ProjectorInteract.OnInteracted += this.HandleProjectorOnInteracted;
		this.m_ProjectorInteract.SetActive(true);
		if (this.m_ProjectorRunningWildObject != null)
		{
			this.m_ProjectorRunningWildObject.Clear();
			this.m_ProjectorRunningWildObject = null;
		}
		if (this.m_InstrumentsPlayed != null)
		{
			this.m_InstrumentsPlayed.Clear();
		}
		this.m_StrikeUpTheBandCount++;
	}

	// Token: 0x06000457 RID: 1111 RVA: 0x0001AD98 File Offset: 0x00018F98
	private void TurnOffProjector()
	{
		GameManager.Instance.AudioManager.Play(this.m_ProjectorClip, AudioObjectType.SOUND_EFFECT, 0, false);
		if (this.m_ProjectorRunningWildObject != null)
		{
			this.m_ProjectorRunningWildObject.Clear();
			this.m_ProjectorRunningWildObject = null;
		}
		this.m_ProjectorController.TurnOffSilent();
	}

	// Token: 0x06000458 RID: 1112 RVA: 0x0001ADE9 File Offset: 0x00018FE9
	private void HandleLowerTriggerOnEnter(object sender, EventArgs e)
	{
		this.MoveCutoutsToBalcony();
	}

	// Token: 0x06000459 RID: 1113 RVA: 0x0001ADF1 File Offset: 0x00018FF1
	private void HandleUpperTriggerOnEnter(object sender, EventArgs e)
	{
		this.MoveCutoutsToStage();
	}

	// Token: 0x0600045A RID: 1114 RVA: 0x0001ADFC File Offset: 0x00018FFC
	private void MoveCutoutsToStage()
	{
		int num = 0;
		while (num < this.m_StrikeUpTheBandCount && num < this.m_StrikeUpTheBandMax)
		{
			CH2RecordingStudioController.Cutout cutout = this.m_ActiveCutouts[num];
			cutout.Trans.position = cutout.StagePosition;
			cutout.Trans.rotation = cutout.StageRotation;
			num++;
		}
	}

	// Token: 0x0600045B RID: 1115 RVA: 0x0001AE54 File Offset: 0x00019054
	private void MoveCutoutsToBalcony()
	{
		int num = 0;
		while (num < this.m_StrikeUpTheBandCount && num < this.m_StrikeUpTheBandMax)
		{
			CH2RecordingStudioController.Cutout cutout = this.m_ActiveCutouts[num];
			cutout.Trans.position = cutout.BalconyPosition;
			cutout.Trans.rotation = cutout.BalconyRotation;
			num++;
		}
	}

	// Token: 0x0600045C RID: 1116 RVA: 0x0001AEAC File Offset: 0x000190AC
	private void OpenGate()
	{
		this.m_Gate.Open();
		if (this.m_PianoJumpscare != null)
		{
			this.m_PianoJumpscare.OnEnter -= this.HandlePianoJumpscareOnEnter;
		}
		this.m_PianoLid.localEulerAngles = Vector3.zero;
		this.PianoJumpscareOnComplete();
		for (int i = 0; i < this.m_Instruments.Count; i++)
		{
			this.m_Instruments[i].ForceRemoveEffects();
		}
		GameManager.Instance.GameData.CurrentSaveFile.CH2Data.MusicPuzzleObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x0600045D RID: 1117 RVA: 0x0001AF5C File Offset: 0x0001915C
	public void EnableTip()
	{
		this.m_PuzzleTip.OnEnter += this.HandlePuzzleTipOnEnter;
		this.m_PuzzleTip.SetActive(true);
		this.m_HasTip = true;
	}

	// Token: 0x0600045E RID: 1118 RVA: 0x0001AF88 File Offset: 0x00019188
	private void HandlePuzzleTipOnEnter(object sender, EventArgs e)
	{
		this.m_PuzzleTip.OnEnter -= this.HandlePuzzleTipOnEnter;
		if (this.m_HasTip)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip10, "DIACH2/DIA_CH2_HENRY_10", false));
		}
	}

	// Token: 0x0600045F RID: 1119 RVA: 0x0001AFC8 File Offset: 0x000191C8
	private void HandleProjectorOnInteracted(object sender, EventArgs e)
	{
		this.m_ProjectorInteract.SetActive(false);
		this.m_ProjectorInteract.OnInteracted -= this.HandleProjectorOnInteracted;
		this.m_ProjectorController.TurnOn(false);
		this.m_ProjectorRunningWildObject = GameManager.Instance.AudioManager.PlayAtPosition(this.m_ProjectorRunningWildClip, this.m_ProjectorController.transform.position, AudioObjectType.SOUND_EFFECT, -1, false, null);
		this.IsTiming = true;
		this.m_HasTip = false;
	}

	// Token: 0x06000460 RID: 1120 RVA: 0x0001B044 File Offset: 0x00019244
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH2_save_point_06", 0f);
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_ENTER_SANCTUARY", string.Empty, 0f, false, 0f));
		for (int i = 0; i < this.m_Instruments.Count; i++)
		{
			this.m_Instruments[i].ForceRemoveEffects();
		}
		this.m_AudioLogController.ActivateFavoriteSong();
		this.m_ClosetDoor.ForceOpen(145f);
		this.m_CanSolve = false;
		this.m_PuzzleTip.OnEnter -= this.HandlePuzzleTipOnEnter;
		this.m_PuzzleTip.SetActive(false);
		this.m_Gate.ForceOpen();
		this.m_LightController.TurnOn();
		this.m_Lights.SetActive(true);
		base.SendOnComplete();
	}

	// Token: 0x06000461 RID: 1121 RVA: 0x0001B124 File Offset: 0x00019324
	protected override void OnDisposed()
	{
		this.m_ProjectorInteract.OnInteracted -= this.HandleProjectorOnInteracted;
		this.m_LowerTrigger.OnEnter -= this.HandleLowerTriggerOnEnter;
		this.m_UpperTrigger.OnEnter -= this.HandleUpperTriggerOnEnter;
		if (this.m_PianoJumpscare != null)
		{
			this.m_PianoJumpscare.OnEnter -= this.HandlePianoJumpscareOnEnter;
		}
		for (int i = 0; i < this.m_Instruments.Count; i++)
		{
			this.m_Instruments[i].OnNotePlayed -= this.HandleInstrumentOnNotePlayed;
		}
		this.m_PianoJumpscareClip = null;
		this.m_ProjectorRunningWildClip = null;
		this.m_ProjectorClip = null;
		this.m_HenryClip10 = null;
		base.OnDisposed();
	}

	// Token: 0x040003AC RID: 940
	[Header("<Controllers>")]
	[SerializeField]
	private CH2AudioLogsController m_AudioLogController;

	// Token: 0x040003AD RID: 941
	[Header("Wally Closet Door")]
	[SerializeField]
	private BaseDoorController m_ClosetDoor;

	// Token: 0x040003AE RID: 942
	[Header("Transforms")]
	[SerializeField]
	private GenericDoorController m_Gate;

	// Token: 0x040003AF RID: 943
	[SerializeField]
	private Transform m_PianoLid;

	// Token: 0x040003B0 RID: 944
	[Header("Projector")]
	[SerializeField]
	private ProjectorController m_ProjectorController;

	// Token: 0x040003B1 RID: 945
	[SerializeField]
	private Interactable m_ProjectorInteract;

	// Token: 0x040003B2 RID: 946
	[Header("Light Fixture")]
	[SerializeField]
	private LightFixtureController m_LightController;

	// Token: 0x040003B3 RID: 947
	[SerializeField]
	private GameObject m_Lights;

	// Token: 0x040003B4 RID: 948
	[Header("Instruments")]
	[SerializeField]
	private List<InteractableMusicalInstrument> m_Instruments;

	// Token: 0x040003B5 RID: 949
	[Header("Event Triggers")]
	[SerializeField]
	private EventTrigger m_PianoJumpscare;

	// Token: 0x040003B6 RID: 950
	[SerializeField]
	private EventTrigger m_PuzzleTip;

	// Token: 0x040003B7 RID: 951
	[Header("Strike Up The Band")]
	[SerializeField]
	private EventTrigger m_LowerTrigger;

	// Token: 0x040003B8 RID: 952
	[SerializeField]
	private EventTrigger m_UpperTrigger;

	// Token: 0x040003B9 RID: 953
	[SerializeField]
	private List<Transform> m_StagePositions;

	// Token: 0x040003BA RID: 954
	[SerializeField]
	private List<Transform> m_BalconyPositions;

	// Token: 0x040003BB RID: 955
	[SerializeField]
	private List<Transform> m_BendyCutouts;

	// Token: 0x040003BC RID: 956
	[Header("DEV CHEATS")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x040003BD RID: 957
	private List<CH2RecordingStudioController.Instrument> m_AvailableInstruments;

	// Token: 0x040003BE RID: 958
	private List<int> m_InstrumentsPlayed = new List<int>();

	// Token: 0x040003BF RID: 959
	private List<CH2RecordingStudioController.Cutout> m_ActiveCutouts = new List<CH2RecordingStudioController.Cutout>();

	// Token: 0x040003C0 RID: 960
	private AudioClip m_PianoJumpscareClip;

	// Token: 0x040003C1 RID: 961
	private AudioClip m_ProjectorRunningWildClip;

	// Token: 0x040003C2 RID: 962
	private AudioClip m_ProjectorClip;

	// Token: 0x040003C3 RID: 963
	private AudioClip m_HenryClip10;

	// Token: 0x040003C4 RID: 964
	private AudioObject m_ProjectorRunningWildObject;

	// Token: 0x040003C5 RID: 965
	private float m_Timer;

	// Token: 0x040003C6 RID: 966
	private float m_TimerMax = 45f;

	// Token: 0x040003C7 RID: 967
	private float m_SuccessTimer;

	// Token: 0x040003C8 RID: 968
	private float m_SuccessTimerMax = 1f;

	// Token: 0x040003C9 RID: 969
	private int m_StrikeUpTheBandCount = 1;

	// Token: 0x040003CA RID: 970
	private int m_StrikeUpTheBandMax;

	// Token: 0x040003CD RID: 973
	private bool m_IsCompleted;

	// Token: 0x040003D0 RID: 976
	private bool m_HasTip;

	// Token: 0x040003D1 RID: 977
	private bool m_CanSolve;

	// Token: 0x02000517 RID: 1303
	private class Instrument
	{
		// Token: 0x040020D7 RID: 8407
		public InstrumentType InstrumentType;

		// Token: 0x040020D8 RID: 8408
		public int AvailableMax;
	}

	// Token: 0x02000518 RID: 1304
	public class Cutout
	{
		// Token: 0x040020D9 RID: 8409
		public Transform Trans;

		// Token: 0x040020DA RID: 8410
		public Vector3 StagePosition;

		// Token: 0x040020DB RID: 8411
		public Quaternion StageRotation;

		// Token: 0x040020DC RID: 8412
		public Vector3 BalconyPosition;

		// Token: 0x040020DD RID: 8413
		public Quaternion BalconyRotation;
	}
}
