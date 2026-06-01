using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x02000071 RID: 113
public class CH2SewerController : BaseController
{
	// Token: 0x060004B0 RID: 1200 RVA: 0x0001D9B0 File Offset: 0x0001BBB0
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ValveClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Valve_Turn_01");
		this.m_ValvePlaceClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/Valves/SFX_CH3_valvepuzzle_valvearray_02");
		this.m_HenryClip12 = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Henry/DIA_CH2_HENRY_12");
		this.m_HenryClip13 = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Henry/DIA_CH2_HENRY_13");
		this.m_HenryClip14 = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Henry/DIA_CH2_HENRY_14");
		this.m_SearcherIdleClip = GameManager.Instance.GetAudioClip("Audio/SFX/Characters/SwollenSearchers/CH3_SWOLLEN_SEARCHER_IDLE");
		this.m_Jack.Valve.SetActive(false);
		this.m_Jack.transform.position = this.m_JackStartLocation.position;
		this.m_Jack.transform.eulerAngles = this.m_JackStartLocation.eulerAngles;
		this.m_JackTrigger.SetActive(false);
		this.m_SearcherAudioTrigger.SetActive(false);
	}

	// Token: 0x060004B1 RID: 1201 RVA: 0x0001DAA0 File Offset: 0x0001BCA0
	public override void Activate()
	{
		this.m_Target = GameManager.Instance.Player.transform;
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.SewersObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.SewersObjective.IsStarted)
		{
			for (int i = 0; i < this.m_BreakablePlanks.Length; i++)
			{
				this.m_BreakablePlanks[i].SetActive(false);
			}
			if (this.m_SearcherIdleObject != null)
			{
				this.m_SearcherIdleObject.Clear();
				this.m_SearcherIdleObject = null;
			}
			this.m_IsReady = false;
			this.ForceMoveJack();
			this.m_Jack.PlayAudio();
			return;
		}
		this.m_Jack.Show();
		this.m_CanKillJack = true;
		this.m_JackTrigger.OnEnter += this.HandleJackTriggerOnEnter;
		this.m_JackTrigger.SetActive(true);
		this.m_SearcherAudioTrigger.OnEnter += this.HandleSearcherAudioTriggerOnEnter;
		this.m_SearcherAudioTrigger.SetActive(true);
		this.m_Jack.PlayAudio();
	}

	// Token: 0x060004B2 RID: 1202 RVA: 0x0001DBC8 File Offset: 0x0001BDC8
	private void HandleSearcherAudioTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_SearcherAudioTrigger.OnEnter -= this.HandleSearcherAudioTriggerOnEnter;
		this.m_SearcherIdleObject = GameManager.Instance.AudioManager.PlayAtPosition(this.m_SearcherIdleClip, this.m_SearcherAudioLocation.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
	}

	// Token: 0x060004B3 RID: 1203 RVA: 0x0001DC18 File Offset: 0x0001BE18
	private void Update()
	{
		if (!this.m_IsReady || !this.m_Target)
		{
			return;
		}
		if (Vector3.Distance(this.m_Jack.transform.position, this.m_Target.position) < 15f)
		{
			this.m_IsReady = false;
			this.HideJack();
		}
	}

	// Token: 0x060004B4 RID: 1204 RVA: 0x0001DC70 File Offset: 0x0001BE70
	private void HandleJackTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_JackTrigger.OnEnter -= this.HandleJackTriggerOnEnter;
		this.m_SearcherIdleObject.AudioSource.DOFade(0f, 1f).OnComplete(delegate
		{
			if (this.m_SearcherIdleObject != null)
			{
				this.m_SearcherIdleObject.Clear();
				this.m_SearcherIdleObject = null;
			}
		});
		this.m_IsReady = false;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip12, "DIACH2/DIA_CH2_HENRY_12", false));
		this.HideJack();
		GameManager.Instance.GameData.CurrentSaveFile.CH2Data.SewersObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x060004B5 RID: 1205 RVA: 0x0001DD1C File Offset: 0x0001BF1C
	public void KillJack()
	{
		this.m_IsReady = false;
		this.m_ValvePickup = this.m_Jack.Valve;
		this.m_ValvePickup.transform.SetParent(this.m_ValveLocation);
		this.m_ValvePickup.transform.localPosition = Vector3.zero;
		this.m_ValvePickup.transform.localEulerAngles = Vector3.zero;
		Transform hat = this.m_Jack.Hat;
		hat.SetParent(this.m_HatLocation);
		hat.localPosition = Vector3.zero;
		hat.localEulerAngles = Vector3.zero;
		this.m_Jack.Kill(false);
		this.m_ShadowSammy.SetActive(false);
		this.m_ValvePickup.OnInteracted += this.HandleValvePickupOnInteracted;
		this.m_ValvePickup.SetActive(true);
	}

	// Token: 0x060004B6 RID: 1206 RVA: 0x0001DDE8 File Offset: 0x0001BFE8
	private void HandleValvePickupOnInteracted(object sender, EventArgs e)
	{
		this.m_ValvePickup.OnInteracted -= this.HandleValvePickupOnInteracted;
		this.m_ValvePickup.Dispose();
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.A_SPECIAL_HAT);
		GameManager.Instance.Player.PlayPickUpSound();
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip13, "DIACH2/DIA_CH2_HENRY_13", false));
		this.m_Valve.OnInteracted += this.HandleValveEmptyOnInteracted;
		this.m_Valve.SetEmptyCollision(true);
	}

	// Token: 0x060004B7 RID: 1207 RVA: 0x0001DE78 File Offset: 0x0001C078
	private void HandleValveEmptyOnInteracted(object sender, EventArgs e)
	{
		this.m_Valve.OnInteracted -= this.HandleValveEmptyOnInteracted;
		GameManager.Instance.AudioManager.Play(this.m_ValvePlaceClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_Valve.OnInteracted += this.HandleValveOnInteracted;
		this.m_Valve.Activate();
	}

	// Token: 0x060004B8 RID: 1208 RVA: 0x0001DED8 File Offset: 0x0001C0D8
	private void HandleValveOnInteracted(object sender, EventArgs e)
	{
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_ValveClip, this.m_Valve.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_Valve.DORotate(2f).OnComplete(new TweenCallback(this.ValveRotationOnComplete));
	}

	// Token: 0x060004B9 RID: 1209 RVA: 0x0001DF34 File Offset: 0x0001C134
	private void ValveRotationOnComplete()
	{
		this.m_SammyDoorBlockage.SetActive(false);
		this.m_SammyDoorInkVolume.enabled = false;
		this.m_Door.Unlock();
		S13AudioManager.Instance.InvokeEvent("evt_office_door_ink_drained", 0f);
		GameManager.Instance.GameData.CurrentSaveFile.CH2Data.SewersObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip14, "DIACH2/DIA_CH2_HENRY_14", true)).OnComplete += delegate(object _sender, EventArgs _e)
		{
			GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_SAMMYS_OFFICE", string.Empty, 4f, false, 0f));
			base.SendOnComplete();
		};
	}

	// Token: 0x060004BA RID: 1210 RVA: 0x0001DFD4 File Offset: 0x0001C1D4
	private void HideJack()
	{
		this.m_Jack.Hide();
		DOTween.Sequence().InsertCallback(1.5f, new TweenCallback(this.MoveJack));
	}

	// Token: 0x060004BB RID: 1211 RVA: 0x0001E000 File Offset: 0x0001C200
	private void ForceMoveJack()
	{
		this.GoToNextPosition();
		if (this.m_Target)
		{
			while (Vector3.Distance(this.m_Jack.transform.position, this.m_Target.position) < 20f)
			{
				this.GoToNextPosition();
			}
		}
		this.m_Jack.Show();
		this.m_CanKillJack = this.m_CurrentLocation == this.m_JackDeathLocation;
		this.m_IsReady = true;
	}

	// Token: 0x060004BC RID: 1212 RVA: 0x0001E078 File Offset: 0x0001C278
	private void MoveJack()
	{
		this.GoToNextPosition();
		if (this.m_Target)
		{
			while (Vector3.Distance(this.m_Jack.transform.position, this.m_Target.position) < 20f)
			{
				this.GoToNextPosition();
			}
		}
		DOTween.Sequence().InsertCallback(1f, new TweenCallback(this.ShowJack));
	}

	// Token: 0x060004BD RID: 1213 RVA: 0x0001E0E3 File Offset: 0x0001C2E3
	private void ShowJack()
	{
		this.m_Jack.Show();
		this.m_CanKillJack = this.m_CurrentLocation == this.m_JackDeathLocation;
		DOTween.Sequence().InsertCallback(1f, delegate
		{
			this.m_IsReady = true;
		});
	}

	// Token: 0x060004BE RID: 1214 RVA: 0x0001E124 File Offset: 0x0001C324
	private void GoToNextPosition()
	{
		Transform nextPosition = this.GetNextPosition();
		this.m_Jack.transform.position = nextPosition.position;
		this.m_Jack.transform.eulerAngles = nextPosition.eulerAngles;
	}

	// Token: 0x060004BF RID: 1215 RVA: 0x0001E164 File Offset: 0x0001C364
	private Transform GetNextPosition()
	{
		int num = 0;
		Transform transform = this.m_JackLocations[num];
		if (this.m_Smasher.IsDown && transform == this.m_JackDeathLocation)
		{
			num = 1;
			transform = this.m_JackLocations[num];
		}
		this.m_CurrentLocation = transform;
		this.m_JackLocations.Add(transform);
		this.m_JackLocations.RemoveAt(num);
		return transform;
	}

	// Token: 0x060004C0 RID: 1216 RVA: 0x0001E1CA File Offset: 0x0001C3CA
	private void Complete()
	{
		this.m_Valve.Disable();
		this.m_SammyDoorBlockage.SetActive(false);
		this.m_Door.Unlock();
		base.SendOnComplete();
	}

	// Token: 0x060004C1 RID: 1217 RVA: 0x0001E1F4 File Offset: 0x0001C3F4
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH2_save_point_10", 0f);
		for (int i = 0; i < this.m_BreakablePlanks.Length; i++)
		{
			this.m_BreakablePlanks[i].SetActive(false);
		}
		this.m_Jack.transform.position = this.m_JackDeathLocation.position;
		this.m_Jack.transform.eulerAngles = this.m_JackDeathLocation.eulerAngles;
		Transform hat = this.m_Jack.Hat;
		hat.SetParent(this.m_HatLocation);
		hat.localPosition = Vector3.zero;
		hat.localEulerAngles = Vector3.zero;
		this.m_Jack.Kill(true);
		this.m_Jack.Valve.Dispose();
		this.m_Valve.Disable();
		this.m_SammyDoorBlockage.SetActive(false);
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.SammysOfficeObjective.IsComplete)
		{
			this.m_Door.ForceOpen(-145f);
			this.m_Door.Lock();
		}
		else
		{
			this.m_Door.Unlock();
		}
		base.SendOnComplete();
	}

	// Token: 0x060004C2 RID: 1218 RVA: 0x0001E31C File Offset: 0x0001C51C
	protected override void OnDisposed()
	{
		if (this.m_ValvePickup)
		{
			this.m_ValvePickup.OnInteracted -= this.HandleValvePickupOnInteracted;
		}
		this.m_Smasher = null;
		this.m_Target = null;
		this.m_CurrentLocation = null;
		this.m_HenryClip12 = null;
		this.m_HenryClip13 = null;
		this.m_HenryClip14 = null;
		this.m_ValveClip = null;
		this.m_SearcherIdleClip = null;
		this.m_SearcherIdleObject = null;
		base.OnDisposed();
	}

	// Token: 0x0400042A RID: 1066
	[Header("Searcher Audio")]
	[SerializeField]
	private EventTrigger m_SearcherAudioTrigger;

	// Token: 0x0400042B RID: 1067
	[SerializeField]
	private Transform m_SearcherAudioLocation;

	// Token: 0x0400042C RID: 1068
	[Header("Objective: Get The Valve")]
	[SerializeField]
	private CH1PipeValve m_Valve;

	// Token: 0x0400042D RID: 1069
	[SerializeField]
	private GameObject m_SammyDoorBlockage;

	// Token: 0x0400042E RID: 1070
	[SerializeField]
	private BaseDoorController m_Door;

	// Token: 0x0400042F RID: 1071
	[SerializeField]
	private CH2SwollenJack m_Jack;

	// Token: 0x04000430 RID: 1072
	[SerializeField]
	private List<Transform> m_JackLocations;

	// Token: 0x04000431 RID: 1073
	[SerializeField]
	private Transform m_JackDeathLocation;

	// Token: 0x04000432 RID: 1074
	[SerializeField]
	private Transform m_JackStartLocation;

	// Token: 0x04000433 RID: 1075
	[SerializeField]
	private Collider m_SammyDoorInkVolume;

	// Token: 0x04000434 RID: 1076
	[SerializeField]
	private GameObject m_ShadowSammy;

	// Token: 0x04000435 RID: 1077
	[Header("<Crusher>")]
	[SerializeField]
	private CH2CSmasherController m_Smasher;

	// Token: 0x04000436 RID: 1078
	[SerializeField]
	private Transform m_HatLocation;

	// Token: 0x04000437 RID: 1079
	[SerializeField]
	private Transform m_ValveLocation;

	// Token: 0x04000438 RID: 1080
	[SerializeField]
	private EventTrigger m_JackTrigger;

	// Token: 0x04000439 RID: 1081
	[Header("Breakables")]
	[SerializeField]
	private GameObject[] m_BreakablePlanks;

	// Token: 0x0400043A RID: 1082
	[Header("DEV CHEATS")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x0400043B RID: 1083
	private Transform m_Target;

	// Token: 0x0400043C RID: 1084
	private Transform m_CurrentLocation;

	// Token: 0x0400043D RID: 1085
	private AudioObject m_SearcherIdleObject;

	// Token: 0x0400043E RID: 1086
	private AudioClip m_ValveClip;

	// Token: 0x0400043F RID: 1087
	private AudioClip m_ValvePlaceClip;

	// Token: 0x04000440 RID: 1088
	private AudioClip m_HenryClip12;

	// Token: 0x04000441 RID: 1089
	private AudioClip m_HenryClip13;

	// Token: 0x04000442 RID: 1090
	private AudioClip m_HenryClip14;

	// Token: 0x04000443 RID: 1091
	private AudioClip m_SearcherIdleClip;

	// Token: 0x04000444 RID: 1092
	private Interactable m_ValvePickup;

	// Token: 0x04000445 RID: 1093
	public bool m_CanKillJack;

	// Token: 0x04000446 RID: 1094
	private bool m_IsReady;
}
