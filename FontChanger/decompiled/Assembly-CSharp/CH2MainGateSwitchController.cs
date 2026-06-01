using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x02000064 RID: 100
public class CH2MainGateSwitchController : BaseController
{
	// Token: 0x060003FF RID: 1023 RVA: 0x0001847C File Offset: 0x0001667C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_GenericButtonClips = GameManager.Instance.GetAudioClips("Audio/SFX/GenericButtons/");
		this.m_HenryClip06 = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Henry/DIA_CH2_HENRY_06");
		this.m_SearcherClip = GameManager.Instance.GetAudioClip("Audio/SFX/Characters/Searchers/Idle/SFX_Searchers_Voiice_Mouth_Open_02");
		this.m_LightClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Light_Switch_Sammys_Room_01");
		this.m_PowerLeverClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Mainr_Power_Lever_Turn_On_01");
		this.m_BaconSoupSwitchBox.ForceDoorOpen();
		this.m_GateObjective.SetActive(false);
		this.m_GateSwitchInteract.SetActive(false);
		this.m_PlankLight.SetActive(false);
		this.m_LightFixture.TurnOn();
		for (int i = 0; i < this.m_GateSwitchLights.Count; i++)
		{
			this.m_GateSwitchLights[i].TurnOn();
		}
	}

	// Token: 0x06000400 RID: 1024 RVA: 0x0001855C File Offset: 0x0001675C
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.GateObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.GateObjective.IsStarted)
		{
			GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_GATE", "OBJECTIVES/CH2_OBJECTIVE_GATE_TIP", 0f, false, 0f));
			this.ActivateSwitchBoxes();
			return;
		}
		this.m_GateObjective.OnEnter += this.HandleObjectiveOnEnter;
		this.m_GateObjective.SetActive(true);
	}

	// Token: 0x06000401 RID: 1025 RVA: 0x00018604 File Offset: 0x00016804
	private void HandleObjectiveOnEnter(object sender, EventArgs e)
	{
		this.m_GateObjective.OnEnter -= this.HandleObjectiveOnEnter;
		this.ActivateSwitchBoxes();
		GameManager.Instance.GameData.CurrentSaveFile.CH2Data.GateObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip06, "DIACH2/DIA_CH2_HENRY_06", true)).OnComplete += delegate(object _sender, EventArgs _e)
		{
			GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_GATE", "OBJECTIVES/CH2_OBJECTIVE_GATE_TIP", 4f, false, 0f));
		};
	}

	// Token: 0x06000402 RID: 1026 RVA: 0x000186A0 File Offset: 0x000168A0
	private void ActivateSwitchBoxes()
	{
		this.m_BaconSoupSwitchBox.ActivateSwitch();
		this.m_BaconSoupSwitchBox.OnComplete += this.HandleSwitchBoxOnComplete;
		for (int i = 0; i < this.m_SwitchBoxes.Count; i++)
		{
			this.m_SwitchBoxes[i].OnComplete += this.HandleSwitchBoxOnComplete;
			this.m_SwitchBoxes[i].ActivateDoor();
		}
	}

	// Token: 0x06000403 RID: 1027 RVA: 0x00018714 File Offset: 0x00016914
	private void HandleSwitchBoxOnComplete(object sender, EventArgs e)
	{
		InteractableSwitchBox interactableSwitchBox = sender as InteractableSwitchBox;
		interactableSwitchBox.OnComplete -= this.HandleSwitchBoxOnComplete;
		this.PlayGenericButtonSound(interactableSwitchBox.transform.position);
		this.m_GateSwitchLights[this.m_ActiveSwitches].TurnOff();
		this.m_ActiveSwitches++;
		if (this.m_ActiveSwitches >= this.m_MaxSwitches)
		{
			GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_RAISE_GATE", string.Empty, 4f, false, 0f));
			this.m_GateSwitchInteract.SetActive(true);
			this.m_GateSwitchInteract.OnInteracted += this.HandleGateSwitchOnInteract;
		}
	}

	// Token: 0x06000404 RID: 1028 RVA: 0x000187C9 File Offset: 0x000169C9
	private void HandleGateSwitchOnInteract(object sender, EventArgs e)
	{
		this.m_GateSwitchInteract.OnInteracted -= this.HandleGateSwitchOnInteract;
		this.DOGateRise().OnComplete(new TweenCallback(this.HandleGateRiseOnComplete));
	}

	// Token: 0x06000405 RID: 1029 RVA: 0x000187FC File Offset: 0x000169FC
	private Sequence DOGateRise()
	{
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		float num2 = 0.5f;
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_PowerLeverClip, this.m_GateSwitch.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		sequence.Insert(num, this.m_GateSwitch.DOLocalMove(this.m_GateSwitchEndPos.localPosition, num2, false).SetEase(Ease.OutQuad));
		num += num2;
		sequence.InsertCallback(num, new TweenCallback(this.TurnOffLights));
		sequence.InsertCallback(num, new TweenCallback(this.m_GateDoor.Open));
		S13AudioManager.Instance.InvokeEvent("evt_enter_music_department", 0f);
		num += 2f;
		for (int i = 0; i < 7; i++)
		{
			sequence.Insert(num + (float)i * 1f, GameManager.Instance.GameCamera.Camera.DOShakePosition(1f, 0.05f, 10, 90f, false));
		}
		num += 7f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.AudioManager.PlayAtPosition(this.m_LightClip, this.m_EntranceAudioLocation.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
			GameManager.Instance.AudioManager.PlayAtPosition(this.m_SearcherClip, this.m_EntranceAudioLocation.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
			this.m_PlankLight.SetActive(true);
		});
		sequence.Insert(num, GameManager.Instance.GameCamera.Camera.DOShakePosition(1f, 0.05f, 10, 90f, true));
		num += 1f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.GameCamera.Camera.transform.localPosition = Vector3.zero;
		});
		return sequence;
	}

	// Token: 0x06000406 RID: 1030 RVA: 0x00018970 File Offset: 0x00016B70
	private void HandleGateRiseOnComplete()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/OBJECTIVE_FIND_A_NEW_EXIT", string.Empty, 0f, false, 0f));
		GameManager.Instance.GameData.CurrentSaveFile.CH2Data.GateObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x06000407 RID: 1031 RVA: 0x000189DC File Offset: 0x00016BDC
	private void TurnOffLights()
	{
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_LightClip, this.m_LightFixture.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_LightFixture.TurnOff();
		this.m_LightObjects.SetActive(false);
	}

	// Token: 0x06000408 RID: 1032 RVA: 0x00018A2C File Offset: 0x00016C2C
	private void PlayGenericButtonSound(Vector3 position)
	{
		if (this.m_GenericButtonClips == null || this.m_GenericButtonClips.Length == 0)
		{
			return;
		}
		int num = Random.Range(0, this.m_GenericButtonClips.Length);
		AudioClip audioClip = this.m_GenericButtonClips[num];
		GameManager.Instance.AudioManager.PlayAtPosition(audioClip, position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_GenericButtonClips[num] = this.m_GenericButtonClips[0];
		this.m_GenericButtonClips[0] = audioClip;
	}

	// Token: 0x06000409 RID: 1033 RVA: 0x00018A94 File Offset: 0x00016C94
	private void RemoveListeners()
	{
		this.m_BaconSoupSwitchBox.OnComplete -= this.HandleSwitchBoxOnComplete;
		for (int i = 0; i < this.m_SwitchBoxes.Count; i++)
		{
			this.m_SwitchBoxes[i].OnComplete -= this.HandleSwitchBoxOnComplete;
		}
		this.m_GateSwitchInteract.OnInteracted -= this.HandleGateSwitchOnInteract;
		this.m_GateObjective.OnEnter -= this.HandleObjectiveOnEnter;
	}

	// Token: 0x0600040A RID: 1034 RVA: 0x00018B1C File Offset: 0x00016D1C
	private void ForceComplete()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/OBJECTIVE_FIND_A_NEW_EXIT", string.Empty, 0f, false, 0f));
		for (int i = 0; i < this.m_GateSwitchLights.Count; i++)
		{
			this.m_GateSwitchLights[i].TurnOff();
		}
		this.m_GateSwitch.localPosition = this.m_GateSwitchEndPos.localPosition;
		this.m_GateDoor.ForceOpen();
		this.m_BaconSoupSwitchBox.ForceDoorOpen();
		this.m_BaconSoupSwitchBox.ForceSwitchOn();
		for (int j = 0; j < this.m_SwitchBoxes.Count; j++)
		{
			this.m_SwitchBoxes[j].ForceDoorOpen();
			this.m_SwitchBoxes[j].ForceSwitchOn();
		}
		this.m_LightFixture.TurnOff();
		this.m_PlankLight.SetActive(true);
		for (int k = 0; k < this.m_PlanksAtDoor.Count; k++)
		{
			this.m_PlanksAtDoor[k].SetActive(false);
		}
		base.SendOnComplete();
	}

	// Token: 0x0600040B RID: 1035 RVA: 0x00018C2D File Offset: 0x00016E2D
	protected override void OnDisposed()
	{
		this.RemoveListeners();
		this.m_GenericButtonClips = null;
		this.m_HenryClip06 = null;
		this.m_SearcherClip = null;
		this.m_LightClip = null;
		this.m_PowerLeverClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000361 RID: 865
	[Header("Objective: Open Gate")]
	[SerializeField]
	private GenericDoorController m_GateDoor;

	// Token: 0x04000362 RID: 866
	[SerializeField]
	private Interactable m_GateSwitchInteract;

	// Token: 0x04000363 RID: 867
	[SerializeField]
	private InteractableSwitchBox m_BaconSoupSwitchBox;

	// Token: 0x04000364 RID: 868
	[SerializeField]
	private List<InteractableSwitchBox> m_SwitchBoxes;

	// Token: 0x04000365 RID: 869
	[SerializeField]
	private List<LightFlicker> m_GateSwitchLights;

	// Token: 0x04000366 RID: 870
	[SerializeField]
	private LightFixtureController m_LightFixture;

	// Token: 0x04000367 RID: 871
	[SerializeField]
	private Transform m_GateSwitch;

	// Token: 0x04000368 RID: 872
	[SerializeField]
	private Transform m_GateSwitchEndPos;

	// Token: 0x04000369 RID: 873
	[SerializeField]
	private GameObject m_LightObjects;

	// Token: 0x0400036A RID: 874
	[SerializeField]
	private EventTrigger m_GateObjective;

	// Token: 0x0400036B RID: 875
	[Header("Objective: Enter Music Lobby")]
	[SerializeField]
	private Transform m_EntranceAudioLocation;

	// Token: 0x0400036C RID: 876
	[SerializeField]
	private GameObject m_PlankLight;

	// Token: 0x0400036D RID: 877
	[SerializeField]
	private List<GameObject> m_PlanksAtDoor;

	// Token: 0x0400036E RID: 878
	[Header("DEV CHEATS")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x0400036F RID: 879
	private AudioClip[] m_GenericButtonClips;

	// Token: 0x04000370 RID: 880
	private AudioClip m_HenryClip06;

	// Token: 0x04000371 RID: 881
	private AudioClip m_SearcherClip;

	// Token: 0x04000372 RID: 882
	private AudioClip m_LightClip;

	// Token: 0x04000373 RID: 883
	private AudioClip m_PowerLeverClip;

	// Token: 0x04000374 RID: 884
	private int m_ActiveSwitches;

	// Token: 0x04000375 RID: 885
	private int m_MaxSwitches = 3;
}
