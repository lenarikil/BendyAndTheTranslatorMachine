using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000B5 RID: 181
public class CH4AccountingController : BaseController
{
	// Token: 0x06000871 RID: 2161 RVA: 0x00035CA4 File Offset: 0x00033EA4
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ValveTurnClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Valve_Turn_01");
		this.m_HatchDoorClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_valvepaneldooropen");
		this.m_ValvePlaceClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/Valves/SFX_CH3_valvepuzzle_valvearray_02");
		this.m_TempSafesClip = GameManager.Instance.GetAudioClip("Audio/TEMP/sfx_safes_going_crazy_loop");
		this.m_tempDoor = GameManager.Instance.GetAudioClip("Audio/TEMP/temp_door");
		this.m_HenryClip01 = GameManager.Instance.GetAudioClip("Audio/DIA/CH4/Henry/DIA_CH4_HENRY_01");
		this.m_HenryClip02 = GameManager.Instance.GetAudioClip("Audio/DIA/CH4/Henry/DIA_CH4_HENRY_02");
		this.m_SpotlightMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH4/MUS_LongLongForgotten");
		for (int i = 0; i < this.m_Lights.Count; i++)
		{
			this.m_Lights[i].TurnOff();
		}
		this.m_HatchValve.SetActive(false);
		this.m_FloorValve.SetActive(false);
		this.m_ArchiveDoorTrigger.SetActive(false);
		this.m_ArchiveEntranceTrigger.SetActive(false);
		this.m_ExitTrigger.SetActive(false);
		this.m_EntranceLantern.TurnOff();
		this.m_MeatlyDoor.Lock();
		for (int j = 0; j < this.m_StageLights.Count; j++)
		{
			GameObject gameObject = this.m_StageLights[j];
			S13ObjectComplex componentInChildren = gameObject.GetComponentInChildren<S13ObjectComplex>();
			if (componentInChildren != null)
			{
				this.m_SpotlightAudio.Add(componentInChildren);
			}
			gameObject.SetActive(false);
		}
	}

	// Token: 0x06000872 RID: 2162 RVA: 0x00035E1C File Offset: 0x0003401C
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.AccountingObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.AccountingObjective.IsStarted)
		{
			GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH4_OBJECTIVE_SECRET_PASSAGE", string.Empty, 0f, false, 0f));
			S13AudioManager.Instance.InvokeEvent("evt_starting_lift_exit", 0f);
			this.m_HatchDoor.localEulerAngles = Vector3.zero;
			for (int i = 0; i < this.m_StageLights.Count; i++)
			{
				this.m_StageLights[i].gameObject.SetActive(true);
			}
			this.m_BookPuzzle[0].Book.SetActive(true);
			this.m_BookPuzzle[0].Book.OnInteracted += this.HandleInitialBookOnInteracted;
			return;
		}
		this.m_GrantsDoor.OnInteracted += this.HandleGrantsDoorOnInteracted;
		this.m_ArchiveDoorTrigger.OnEnter += this.HandleArchiveDoorTriggerOnEnter;
		this.m_ArchiveDoorTrigger.SetActive(true);
	}

	// Token: 0x06000873 RID: 2163 RVA: 0x00035F64 File Offset: 0x00034164
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH4_save_point_01", 0f);
		S13AudioManager.Instance.InvokeEvent("evt_accounting_exit_door_open", 0f);
		this.m_Statues.SetActive(false);
		for (int i = 0; i < this.m_Lights.Count; i++)
		{
			this.m_Lights[i].TurnOn();
		}
		for (int j = 0; j < this.m_BookPuzzle.Count; j++)
		{
			CH4AccountingController.BookPuzzle bookPuzzle = this.m_BookPuzzle[j];
			bookPuzzle.Book.transform.position = bookPuzzle.Position.position;
		}
		this.AccountingExitDoor.ForceOpen();
		this.m_LostOnesParent.SetActive(false);
		base.SendOnComplete();
	}

	// Token: 0x06000874 RID: 2164 RVA: 0x00036027 File Offset: 0x00034227
	private void HandleGrantsDoorOnInteracted(object sender, EventArgs e)
	{
		this.m_GrantsDoor.OnInteracted -= this.HandleGrantsDoorOnInteracted;
		S13AudioManager.Instance.InvokeEvent("evt_startinglift_sideroom_opened", 0f);
	}

	// Token: 0x06000875 RID: 2165 RVA: 0x00036054 File Offset: 0x00034254
	private void HandleArchiveDoorTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_ArchiveDoorTrigger.OnEnter -= this.HandleArchiveDoorTriggerOnEnter;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip01, "DIACH4/DIA_CH4_HENRY_01", false)).OnComplete += delegate(object _sender, EventArgs _e)
		{
			GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH4_OBJECTIVE_ENTER_THE_ARCHIVES", "OBJECTIVES/CH4_OBJECTIVE_ENTER_THE_ARCHIVES_TIP", 4f, false, 0f));
		};
		this.m_HatchValve.GetComponent<Collider>().enabled = false;
		this.m_HatchValve.SetActive(true);
		this.m_FloorValve.OnInteracted += this.HandleFloorValveOnInteracted;
		this.m_FloorValve.SetActive(true);
	}

	// Token: 0x06000876 RID: 2166 RVA: 0x000360F8 File Offset: 0x000342F8
	private void HandleFloorValveOnInteracted(object sender, EventArgs e)
	{
		this.m_FloorValve.OnInteracted += this.HandleFloorValveOnInteracted;
		this.m_FloorValve.gameObject.SetActive(false);
		GameManager.Instance.Player.PlayPickUpSound();
		this.m_HatchValve.GetComponent<Collider>().enabled = true;
		this.m_HatchValve.OnInteracted += this.HandleHatchValveOnInteracted;
	}

	// Token: 0x06000877 RID: 2167 RVA: 0x00036164 File Offset: 0x00034364
	private void HandleHatchValveOnInteracted(object sender, EventArgs e)
	{
		this.m_HatchValve.OnInteracted -= this.HandleHatchValveOnInteracted;
		this.m_HatchValve.SetActive(false);
		this.m_FloorValve.gameObject.SetActive(true);
		this.m_FloorValve.transform.SetParent(this.m_HatchValve.transform.parent);
		this.m_FloorValve.transform.localPosition = this.m_HatchValve.transform.localPosition;
		this.m_FloorValve.transform.localEulerAngles = this.m_HatchValve.transform.localEulerAngles;
		this.m_HatchValve.Dispose();
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_ValvePlaceClip, this.m_HatchDoor.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_HatchDoorSequence = DOTween.Sequence();
		float num = 0.5f;
		this.m_HatchDoorSequence.InsertCallback(num, delegate
		{
			GameManager.Instance.AudioManager.PlayAtPosition(this.m_ValveTurnClip, this.m_HatchDoor.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		});
		this.m_HatchDoorSequence.Insert(num, this.m_FloorValve.transform.DOLocalRotate(new Vector3(720f, 0f, 0f), 2f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad));
		num += 2f;
		S13AudioManager.Instance.InvokeEvent("evt_stage_entry_door_open", 0f);
		this.m_HatchDoorSequence.InsertCallback(num, delegate
		{
			GameManager.Instance.AudioManager.PlayAtPosition(this.m_HatchDoorClip, this.m_HatchDoor.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		});
		this.m_HatchDoorSequence.Insert(num, this.m_HatchDoor.DOLocalRotate(new Vector3(0f, -105f, 0f), 1.5f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad));
		this.m_MeatlyController.Activate();
		this.m_MeatlyDoor.Unlock();
		this.m_ArchiveEntranceTrigger.OnEnter += this.HandleArchiveEntranceTriggerOnEnter;
		this.m_ArchiveEntranceTrigger.SetActive(true);
	}

	// Token: 0x06000878 RID: 2168 RVA: 0x00036344 File Offset: 0x00034544
	private void HandleArchiveEntranceTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_ArchiveEntranceTrigger.OnEnter -= this.HandleArchiveEntranceTriggerOnEnter;
		this.m_ArchiveEntranceTrigger.SetActive(false);
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.AccountingObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH4_OBJECTIVE_SECRET_PASSAGE", string.Empty, 4f, false, 0f));
		this.m_HatchDoorSequence.Kill(false);
		this.m_HatchDoorSequence = DOTween.Sequence();
		this.m_HatchDoorSequence.Insert(0f, this.m_HatchDoor.DOLocalRotate(Vector3.zero, 0.25f, RotateMode.Fast).SetEase(Ease.Linear));
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		for (int i = 0; i < this.m_StageLights.Count; i++)
		{
			num += (float)i * 0.75f;
			GameObject go = this.m_StageLights[i];
			S13ObjectComplex s13 = null;
			if (i < this.m_SpotlightAudio.Count)
			{
				s13 = this.m_SpotlightAudio[i];
			}
			sequence.InsertCallback(num, delegate
			{
				go.SetActive(true);
				if (s13 != null)
				{
					s13.Play();
				}
			});
		}
		sequence.InsertCallback(num, delegate
		{
			this.m_EntranceLantern.TurnOn();
		});
		this.m_BookPuzzle[0].Book.SetActive(true);
		this.m_BookPuzzle[0].Book.OnInteracted += this.HandleInitialBookOnInteracted;
		GameManager.Instance.AudioManager.Play(this.m_SpotlightMusic, AudioObjectType.MUSIC, 0, false);
		S13AudioManager.Instance.InvokeEvent("evt_starting_lift_exit", 0f);
	}

	// Token: 0x06000879 RID: 2169 RVA: 0x0003650C File Offset: 0x0003470C
	private void HandleInitialBookOnInteracted(object sender, EventArgs e)
	{
		this.m_Statues.SetActive(false);
		CH4AccountingController.BookPuzzle bookPuzzle = this.m_BookPuzzle[0];
		bookPuzzle.Book.OnInteracted -= this.HandleInitialBookOnInteracted;
		bookPuzzle.Book.GetComponentInChildren<S13ObjectComplex>().Play();
		Transform lightPosition = this.m_Lights[0].transform;
		this.m_LostOnesParent.SetActive(false);
		GameManager.Instance.Player.SetLockedMovement(true);
		Transform freeRoamCam = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		Sequence sequence = DOTween.Sequence();
		sequence.Insert(0f, bookPuzzle.Book.transform.DOMove(bookPuzzle.Position.position, 0.5f, false).SetEase(Ease.OutQuad));
		TweenCallback <>9__2;
		sequence.InsertCallback(0.5f, delegate
		{
			Tweener tweener = freeRoamCam.DOLookAt(lightPosition.position, 1f, AxisConstraint.None, null).SetEase(Ease.InOutQuad);
			TweenCallback tweenCallback;
			if ((tweenCallback = <>9__2) == null)
			{
				tweenCallback = (<>9__2 = delegate
				{
					GameManager.Instance.GameCamera.ExitFreeRoamCam();
					GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip02, "DIACH4/DIA_CH4_HENRY_02", false));
				});
			}
			tweener.OnComplete(tweenCallback);
		});
		sequence.InsertCallback(1.5f, delegate
		{
			this.CheckLights();
			for (int i = 1; i < this.m_BookPuzzle.Count; i++)
			{
				CH4AccountingController.BookPuzzle bookPuzzle2 = this.m_BookPuzzle[i];
				bookPuzzle2.Book.SetActive(true);
				bookPuzzle2.Book.OnInteracted += this.HandleBookOnInteracted;
			}
		});
	}

	// Token: 0x0600087A RID: 2170 RVA: 0x00036618 File Offset: 0x00034818
	private void HandleBookOnInteracted(object sender, EventArgs e)
	{
		Interactable interactable = (Interactable)sender;
		CH4AccountingController.BookPuzzle bookPuzzle = null;
		for (int i = 0; i < this.m_BookPuzzle.Count; i++)
		{
			if (this.m_BookPuzzle[i].Book == interactable)
			{
				bookPuzzle = this.m_BookPuzzle[i];
				break;
			}
		}
		bookPuzzle.Book.OnInteracted -= this.HandleBookOnInteracted;
		interactable.GetComponentInChildren<S13ObjectComplex>().Play();
		bookPuzzle.Book.transform.DOMove(bookPuzzle.Position.position, 0.5f, false).SetEase(Ease.OutQuad).OnComplete(new TweenCallback(this.CheckLights));
	}

	// Token: 0x0600087B RID: 2171 RVA: 0x000366C8 File Offset: 0x000348C8
	private void CheckLights()
	{
		if (this.m_Lights.Count > 0)
		{
			LightBulbController lightBulbController = this.m_Lights[0];
			lightBulbController.OnTurnedOn += this.HandleLightTurnedOn;
			lightBulbController.TurnOn();
			S13AudioManager.Instance.PlayAudio("sfx_lightbulb_detail");
		}
	}

	// Token: 0x0600087C RID: 2172 RVA: 0x00036718 File Offset: 0x00034918
	private void HandleLightTurnedOn(object sender, EventArgs e)
	{
		LightBulbController lightBulbController = (LightBulbController)sender;
		lightBulbController.OnTurnedOn -= this.HandleLightTurnedOn;
		if (this.m_Lights.Contains(lightBulbController))
		{
			this.m_Lights.Remove(lightBulbController);
		}
		if (this.m_Lights.Count <= 0)
		{
			this.m_ExitTrigger.OnEnter += this.HandleExitTriggerOnEnter;
			this.m_ExitTrigger.SetActive(true);
			return;
		}
		if (this.m_Lights.Count == 2)
		{
			GameManager.Instance.GameCamera.VisionEffect.OnStart += this.HandleVisionEffectOnStart;
			GameManager.Instance.GameCamera.VisionEffect.OnStop += this.HandleVisionEffectOnStop;
			GameManager.Instance.GameCamera.VisionEffect.BeginEffect(false);
			DOTween.Sequence().InsertCallback(4f, delegate
			{
				GameManager.Instance.GameCamera.VisionEffect.EndEffect(false);
			});
		}
	}

	// Token: 0x0600087D RID: 2173 RVA: 0x00036820 File Offset: 0x00034A20
	private void HandleVisionEffectOnStart(object sender, EventArgs e)
	{
		GameManager.Instance.GameCamera.VisionEffect.OnStart -= this.HandleVisionEffectOnStart;
		this.m_TempSafes = GameManager.Instance.AudioManager.Play(this.m_TempSafesClip, AudioObjectType.SOUND_EFFECT, 0, false);
		for (int i = 0; i < this.m_SafeDoors.Count; i++)
		{
			this.m_SafeDoors[i].OpenAndShut();
		}
		for (int j = 0; j < this.m_Lanterns.Count; j++)
		{
			this.m_Lanterns[j].EnableHeavySway(20f);
		}
		this.m_SwayDelaySequence = DOTween.Sequence();
		this.m_SwayDelaySequence.InsertCallback(25f, delegate
		{
			for (int k = 0; k < this.m_Lanterns.Count; k++)
			{
				this.m_Lanterns[k].DisableSway();
			}
		});
	}

	// Token: 0x0600087E RID: 2174 RVA: 0x000368E8 File Offset: 0x00034AE8
	private void HandleVisionEffectOnStop(object sender, EventArgs e)
	{
		GameManager.Instance.GameCamera.VisionEffect.OnStop -= this.HandleVisionEffectOnStop;
		this.m_TempSafes.Stop();
		for (int i = 0; i < this.m_SafeDoors.Count; i++)
		{
			this.m_SafeDoors[i].ResetDoor();
		}
		for (int j = 0; j < this.m_Lanterns.Count; j++)
		{
			this.m_Lanterns[j].ResetSway();
		}
	}

	// Token: 0x0600087F RID: 2175 RVA: 0x00036970 File Offset: 0x00034B70
	private void HandleExitTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_ExitTrigger.OnEnter -= this.HandleExitTriggerOnEnter;
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_tempDoor, this.AccountingExitDoor.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.AccountingExitDoor.OnOpen += this.HandleAccountingExitDoorOnOpen;
		this.AccountingExitDoor.Open(1.6f);
	}

	// Token: 0x06000880 RID: 2176 RVA: 0x000369E8 File Offset: 0x00034BE8
	private void HandleAccountingExitDoorOnOpen(object sender, EventArgs e)
	{
		this.AccountingExitDoor.OnOpen -= this.HandleAccountingExitDoorOnOpen;
		this.m_SwayDelaySequence.Kill(false);
		for (int i = 0; i < this.m_Lanterns.Count; i++)
		{
			this.m_Lanterns[i].DisableSway();
		}
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH4_OBJECTIVE_ENTER_THE_DARKNESS", string.Empty, 4f, false, 0f));
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.AccountingObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x06000881 RID: 2177 RVA: 0x00036AA0 File Offset: 0x00034CA0
	protected override void OnDisposed()
	{
		this.m_SwayDelaySequence.Kill(false);
		this.m_HatchDoorSequence.Kill(false);
		this.m_TempSafes = null;
		this.m_TempSafesClip = null;
		this.m_tempDoor = null;
		this.m_ValvePlaceClip = null;
		this.m_HatchDoorClip = null;
		this.m_ValveTurnClip = null;
		this.m_HenryClip01 = null;
		this.m_HenryClip02 = null;
		base.OnDisposed();
	}

	// Token: 0x0400076D RID: 1901
	[Header("Grants Office")]
	[SerializeField]
	private BaseDoorController m_GrantsDoor;

	// Token: 0x0400076E RID: 1902
	[Header("Objective: Archive Enter")]
	[SerializeField]
	private Interactable m_HatchValve;

	// Token: 0x0400076F RID: 1903
	[SerializeField]
	private Interactable m_FloorValve;

	// Token: 0x04000770 RID: 1904
	[SerializeField]
	private Transform m_HatchDoor;

	// Token: 0x04000771 RID: 1905
	[SerializeField]
	private EventTrigger m_ArchiveDoorTrigger;

	// Token: 0x04000772 RID: 1906
	[SerializeField]
	private EventTrigger m_ArchiveEntranceTrigger;

	// Token: 0x04000773 RID: 1907
	[SerializeField]
	private List<GameObject> m_StageLights;

	// Token: 0x04000774 RID: 1908
	[SerializeField]
	private LightController m_EntranceLantern;

	// Token: 0x04000775 RID: 1909
	[SerializeField]
	private GameObject m_LostOnesParent;

	// Token: 0x04000776 RID: 1910
	[Header("Objective: Archive Exit")]
	[SerializeField]
	private GameObject m_Statues;

	// Token: 0x04000777 RID: 1911
	[SerializeField]
	private List<LightBulbController> m_Lights;

	// Token: 0x04000778 RID: 1912
	[SerializeField]
	private List<CH4AccountingController.BookPuzzle> m_BookPuzzle;

	// Token: 0x04000779 RID: 1913
	[SerializeField]
	private List<CH4SafeDoors> m_SafeDoors;

	// Token: 0x0400077A RID: 1914
	[SerializeField]
	private List<SwayController> m_Lanterns;

	// Token: 0x0400077B RID: 1915
	[SerializeField]
	private CH4CurvedDoor AccountingExitDoor;

	// Token: 0x0400077C RID: 1916
	[SerializeField]
	private EventTrigger m_ExitTrigger;

	// Token: 0x0400077D RID: 1917
	[Header("Meatly Achievement")]
	[SerializeField]
	private BaseDoorController m_MeatlyDoor;

	// Token: 0x0400077E RID: 1918
	[SerializeField]
	private MeatlyController m_MeatlyController;

	// Token: 0x0400077F RID: 1919
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x04000780 RID: 1920
	private List<S13ObjectComplex> m_SpotlightAudio = new List<S13ObjectComplex>();

	// Token: 0x04000781 RID: 1921
	private Sequence m_SwayDelaySequence;

	// Token: 0x04000782 RID: 1922
	private Sequence m_HatchDoorSequence;

	// Token: 0x04000783 RID: 1923
	private AudioObject m_TempSafes;

	// Token: 0x04000784 RID: 1924
	private AudioClip m_TempSafesClip;

	// Token: 0x04000785 RID: 1925
	private AudioClip m_tempDoor;

	// Token: 0x04000786 RID: 1926
	private AudioClip m_ValvePlaceClip;

	// Token: 0x04000787 RID: 1927
	private AudioClip m_HatchDoorClip;

	// Token: 0x04000788 RID: 1928
	private AudioClip m_ValveTurnClip;

	// Token: 0x04000789 RID: 1929
	private AudioClip m_HenryClip01;

	// Token: 0x0400078A RID: 1930
	private AudioClip m_HenryClip02;

	// Token: 0x0400078B RID: 1931
	private AudioClip m_SpotlightMusic;

	// Token: 0x0200053E RID: 1342
	[Serializable]
	public class BookPuzzle
	{
		// Token: 0x0400214D RID: 8525
		public Interactable Book;

		// Token: 0x0400214E RID: 8526
		public Transform Position;
	}
}
