using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x0200006F RID: 111
public class CH2SanctuaryController : BaseController
{
	// Token: 0x06000497 RID: 1175 RVA: 0x0001CE70 File Offset: 0x0001B070
	public override void InitOnComplete()
	{
		this.m_Valve.SetActive(false);
		this.m_ValveClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Valve_Turn_Steam_Release_01");
		this.m_JumpscareClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Jumpscare_01");
		this.m_HenryClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Henry/ch3_henry_27_valvepuzzle_trueA");
		for (int i = 0; i < this.m_PipeControllers.Count; i++)
		{
			this.m_PipeControllers[i].TurnOn();
		}
		this.m_ScareInk.SetActive(false);
		this.m_Cutout.position = this.m_CutoutStartPosition.position;
		this.m_Cutout.rotation = this.m_CutoutStartPosition.rotation;
		this.m_Cutout.gameObject.SetActive(false);
	}

	// Token: 0x06000498 RID: 1176 RVA: 0x0001CF38 File Offset: 0x0001B138
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.SanctuaryObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.SanctuaryObjective.IsStarted)
		{
			GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_SECOND_VALVE", string.Empty, 0f, false, 0f));
			S13AudioManager.Instance.InvokeEvent("evt_office_stairs_ink_drained", 0f);
			this.m_JumpscareTrigger.OnEnter += this.HandleJumpscareTriggerOnEnter;
			this.m_JumpscareTrigger.SetActive(true);
			this.m_Cutout.gameObject.SetActive(true);
			this.m_StrikeUpTheBand.SetActive(false);
			this.m_InkBlockage.SetActive(false);
			for (int i = 0; i < this.m_PipeControllers.Count; i++)
			{
				this.m_PipeControllers[i].TurnOff();
			}
			return;
		}
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_ENTER_SANCTUARY", string.Empty, 0f, false, 0f));
		this.m_Valve.OnInteracted += this.HandleValveOnInteracted;
		this.m_Valve.SetActive(true);
	}

	// Token: 0x06000499 RID: 1177 RVA: 0x0001D08C File Offset: 0x0001B28C
	private void HandleValveOnInteracted(object sender, EventArgs e)
	{
		this.m_Valve.OnInteracted -= this.HandleValveOnInteracted;
		this.m_JumpscareTrigger.OnEnter += this.HandleJumpscareTriggerOnEnter;
		this.m_Cutout.gameObject.SetActive(true);
		this.m_JumpscareTrigger.SetActive(true);
		this.m_StrikeUpTheBand.SetActive(false);
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_ValveClip, this.m_Valve.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		DOTween.Sequence().InsertCallback(7.5f, delegate
		{
			this.m_SteamJet.Emit(10);
		});
		this.m_Valve.transform.DOLocalRotate(new Vector3(360f, 0f, 0f), 8f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad).OnComplete(new TweenCallback(this.HandleValveHandleRotateOnComplete));
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip, "DIACH3/DIA_CH3_HENRY_28", true)).OnComplete += this.HandleValveDialogueOnComplete;
		GameManager.Instance.GameData.CurrentSaveFile.CH2Data.SanctuaryObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x0600049A RID: 1178 RVA: 0x0001D1D4 File Offset: 0x0001B3D4
	private void HandleValveDialogueOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleValveDialogueOnComplete;
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_SECOND_VALVE", string.Empty, 4f, false, 0f));
	}

	// Token: 0x0600049B RID: 1179 RVA: 0x0001D224 File Offset: 0x0001B424
	private void HandleValveHandleRotateOnComplete()
	{
		this.m_InkBlockage.SetActive(false);
		S13AudioManager.Instance.InvokeEvent("evt_office_stairs_ink_drained", 0f);
		for (int i = 0; i < this.m_PipeControllers.Count; i++)
		{
			this.m_PipeControllers[i].TurnOff();
		}
	}

	// Token: 0x0600049C RID: 1180 RVA: 0x0001D278 File Offset: 0x0001B478
	private void HandleJumpscareTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_JumpscareTrigger.OnEnter -= this.HandleJumpscareTriggerOnEnter;
		this.m_JumpscareTrigger.SetActive(false);
		this.DOCutoutSequence().OnComplete(new TweenCallback(this.HandleCutoutSequenceOnComplete));
	}

	// Token: 0x0600049D RID: 1181 RVA: 0x0001D2B8 File Offset: 0x0001B4B8
	private Sequence DOCutoutSequence()
	{
		GameManager.Instance.AudioManager.Play(this.m_JumpscareClip, AudioObjectType.SOUND_EFFECT, 0, false);
		Sequence sequence = DOTween.Sequence();
		float num = 0.25f;
		float num2 = 0f;
		sequence.Insert(num2, this.m_Cutout.DOLocalMove(this.m_CutoutScarePosition.localPosition, num, false).SetEase(Ease.OutBack));
		sequence.Insert(num2, this.m_Cutout.DORotateQuaternion(this.m_CutoutScarePosition.localRotation, num).SetEase(Ease.OutBack));
		num2 += 0.55f;
		sequence.Insert(num2, this.m_Cutout.DOMove(this.m_CutoutStartPosition.localPosition, num, false).SetEase(Ease.InBack));
		sequence.Insert(num2, this.m_Cutout.DORotateQuaternion(this.m_CutoutStartPosition.localRotation, num).SetEase(Ease.InBack));
		return sequence;
	}

	// Token: 0x0600049E RID: 1182 RVA: 0x0001D391 File Offset: 0x0001B591
	private void HandleCutoutSequenceOnComplete()
	{
		this.m_Cutout.position = this.m_CutoutEndPosition.position;
		this.m_Cutout.rotation = this.m_CutoutEndPosition.rotation;
		this.m_ScareInk.SetActive(true);
		base.SendOnComplete();
	}

	// Token: 0x0600049F RID: 1183 RVA: 0x0001D3D4 File Offset: 0x0001B5D4
	private void ForceComplete()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_SECOND_VALVE", string.Empty, 0f, false, 0f));
		this.m_StrikeUpTheBand.SetActive(false);
		this.m_Valve.SetActive(false);
		this.m_Valve.transform.localEulerAngles = new Vector3(360f, 0f, 0f);
		this.HandleValveHandleRotateOnComplete();
		this.m_Cutout.gameObject.SetActive(true);
		this.HandleCutoutSequenceOnComplete();
	}

	// Token: 0x060004A0 RID: 1184 RVA: 0x0001D464 File Offset: 0x0001B664
	protected override void OnDisposed()
	{
		if (this.m_Valve)
		{
			this.m_Valve.OnInteracted -= this.HandleValveOnInteracted;
		}
		if (this.m_JumpscareTrigger != null)
		{
			this.m_JumpscareTrigger.OnEnter -= this.HandleJumpscareTriggerOnEnter;
		}
		this.m_ValveClip = null;
		this.m_JumpscareClip = null;
		this.m_HenryClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000410 RID: 1040
	[Header("Objective: Turn Valve")]
	[SerializeField]
	private GameObject m_InkBlockage;

	// Token: 0x04000411 RID: 1041
	[SerializeField]
	private Interactable m_Valve;

	// Token: 0x04000412 RID: 1042
	[SerializeField]
	private List<InkPipeController> m_PipeControllers;

	// Token: 0x04000413 RID: 1043
	[Header("Achievement: Strike Up The Band")]
	[SerializeField]
	private GameObject m_StrikeUpTheBand;

	// Token: 0x04000414 RID: 1044
	[Header("Event Triggers")]
	[SerializeField]
	private EventTrigger m_JumpscareTrigger;

	// Token: 0x04000415 RID: 1045
	[Header("Steam Particles")]
	[SerializeField]
	private ParticleSystem m_SteamJet;

	// Token: 0x04000416 RID: 1046
	[Header("Cutout Jumpscare")]
	[SerializeField]
	private MeshRenderer m_CutoutMeshRenderer;

	// Token: 0x04000417 RID: 1047
	[SerializeField]
	private Transform m_Cutout;

	// Token: 0x04000418 RID: 1048
	[SerializeField]
	private Transform m_CutoutStartPosition;

	// Token: 0x04000419 RID: 1049
	[SerializeField]
	private Transform m_CutoutScarePosition;

	// Token: 0x0400041A RID: 1050
	[SerializeField]
	private Transform m_CutoutEndPosition;

	// Token: 0x0400041B RID: 1051
	[Header("Ink")]
	[SerializeField]
	private GameObject m_ScareInk;

	// Token: 0x0400041C RID: 1052
	[Header("DEV CHEATS")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x0400041D RID: 1053
	private AudioClip m_ValveClip;

	// Token: 0x0400041E RID: 1054
	private AudioClip m_JumpscareClip;

	// Token: 0x0400041F RID: 1055
	private AudioClip m_HenryClip;
}
