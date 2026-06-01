using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x0200006D RID: 109
public class CH2SammyHallwayController : BaseController
{
	// Token: 0x0600047D RID: 1149 RVA: 0x0001C104 File Offset: 0x0001A304
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_HorrorCueAudioClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH2/MUS_Horror_Cue_02");
		this.m_HenryClip03 = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Henry/DIA_CH2_HENRY_03");
		this.m_HenryClip04 = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Henry/DIA_CH2_HENRY_04");
		this.m_HenryClip05 = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Henry/DIA_CH2_HENRY_05");
		this.m_SammyDialogueClip_01 = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Sammy/DIA_Sammy_01");
		this.m_Sammy.gameObject.SetActive(false);
		this.m_SammyEvent.SetActive(false);
	}

	// Token: 0x0600047E RID: 1150 RVA: 0x0001C1A0 File Offset: 0x0001A3A0
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.GateObjective.IsStarted)
		{
			this.ForceComplete();
			return;
		}
		this.m_SammyEvent.OnEnter += this.HandleSammyEventOnEnter;
		this.m_SammyEvent.SetActive(true);
		this.m_LobbyEventTrigger.OnEnter += this.HandleLobbyEventTriggerOnEnter;
		this.m_LobbyEventTrigger.SetActive(true);
	}

	// Token: 0x0600047F RID: 1151 RVA: 0x0001C21A File Offset: 0x0001A41A
	private void HandleLobbyEventTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_LobbyEventTrigger.OnEnter -= this.HandleLobbyEventTriggerOnEnter;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip03, "DIACH2/DIA_CH2_HENRY_03", true));
	}

	// Token: 0x06000480 RID: 1152 RVA: 0x0001C250 File Offset: 0x0001A450
	private void HandleSammyEventOnEnter(object sender, EventArgs e)
	{
		this.m_SammyEvent.OnEnter -= this.HandleSammyEventOnEnter;
		this.m_Sammy.gameObject.SetActive(true);
		this.m_Sammy.localPosition = this.m_SammyStartPos.localPosition;
		GameManager.Instance.AudioManager.Play(this.m_HorrorCueAudioClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_DialogueAudio = GameManager.Instance.AudioManager.PlayAtPosition(this.m_SammyDialogueClip_01, this.m_AudioPosition.position, AudioObjectType.DIALOGUE, 0, false, this.m_Sammy);
		this.DOSammyEvent().OnComplete(new TweenCallback(this.HandleSammyEventOnComplete));
	}

	// Token: 0x06000481 RID: 1153 RVA: 0x0001C2FC File Offset: 0x0001A4FC
	private Sequence DOSammyEvent()
	{
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		sequence.Insert(num, this.m_Sammy.DOLocalMove(this.m_SammyEndPos.localPosition, this.m_WalkDuration, false).SetEase(Ease.Linear).OnComplete(new TweenCallback(this.HandleSammyMoveOnComplete)));
		num += 1f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip04, "DIACH2/DIA_CH2_HENRY_04", true));
		});
		return sequence;
	}

	// Token: 0x06000482 RID: 1154 RVA: 0x0001C36C File Offset: 0x0001A56C
	private void HandleSammyEventOnComplete()
	{
		this.m_SammyEndEvent.SetActive(true);
		this.m_SammyEndEvent.OnEnter += this.HandleSammyEndEventOnEnter;
	}

	// Token: 0x06000483 RID: 1155 RVA: 0x0001C391 File Offset: 0x0001A591
	private void HandleSammyEndEventOnEnter(object sender, EventArgs e)
	{
		this.m_SammyEndEvent.OnEnter -= this.HandleSammyEndEventOnEnter;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip05, "DIACH2/DIA_CH2_HENRY_05", true));
		base.SendOnComplete();
	}

	// Token: 0x06000484 RID: 1156 RVA: 0x0001C3CC File Offset: 0x0001A5CC
	private void HandleSammyMoveOnComplete()
	{
		if (!this.m_DialogueAudio)
		{
			return;
		}
		this.m_DialogueAudio.transform.SetParent(null);
		this.m_DialogueAudio.transform.DOLocalMoveX(this.m_DialogueAudio.transform.localPosition.x + 25f, 5f, false);
		this.m_DialogueAudio.OnComplete += delegate(object sender, EventArgs e)
		{
			if (this.m_DialogueAudio)
			{
				this.m_DialogueAudio.transform.DOKill(false);
				this.m_DialogueAudio.Clear();
				this.m_DialogueAudio = null;
			}
		};
		Object.Destroy(this.m_Sammy.gameObject);
	}

	// Token: 0x06000485 RID: 1157 RVA: 0x0001C454 File Offset: 0x0001A654
	private void ForceComplete()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_GATE", "OBJECTIVES/CH2_OBJECTIVE_GATE_TIP", 0f, false, 0f));
		Object.Destroy(this.m_Sammy.gameObject);
		base.SendOnComplete();
	}

	// Token: 0x06000486 RID: 1158 RVA: 0x0001C4A0 File Offset: 0x0001A6A0
	protected override void OnDisposed()
	{
		if (this.m_SammyEvent)
		{
			this.m_SammyEvent.OnEnter -= this.HandleSammyEventOnEnter;
		}
		if (this.m_SammyEndEvent)
		{
			this.m_SammyEndEvent.OnEnter -= this.HandleSammyEndEventOnEnter;
		}
		if (this.m_LobbyEventTrigger)
		{
			this.m_LobbyEventTrigger.OnEnter -= this.HandleLobbyEventTriggerOnEnter;
		}
		this.m_HorrorCueAudioClip = null;
		this.m_HenryClip03 = null;
		this.m_HenryClip04 = null;
		this.m_HenryClip05 = null;
		this.m_SammyDialogueClip_01 = null;
		this.m_DialogueAudio = null;
		base.OnDisposed();
	}

	// Token: 0x040003F4 RID: 1012
	[Header("< Audio Event >")]
	[SerializeField]
	private EventTrigger m_LobbyEventTrigger;

	// Token: 0x040003F5 RID: 1013
	[Header("Jumpscare: Sammy!")]
	[SerializeField]
	private Transform m_Sammy;

	// Token: 0x040003F6 RID: 1014
	[SerializeField]
	private Transform m_SammyStartPos;

	// Token: 0x040003F7 RID: 1015
	[SerializeField]
	private Transform m_SammyEndPos;

	// Token: 0x040003F8 RID: 1016
	[SerializeField]
	private Transform m_AudioPosition;

	// Token: 0x040003F9 RID: 1017
	[SerializeField]
	private EventTrigger m_SammyEvent;

	// Token: 0x040003FA RID: 1018
	[SerializeField]
	private EventTrigger m_SammyEndEvent;

	// Token: 0x040003FB RID: 1019
	[SerializeField]
	private float m_WalkDuration = 5.58f;

	// Token: 0x040003FC RID: 1020
	[Header("DEV CHEATS")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x040003FD RID: 1021
	private AudioObject m_DialogueAudio;

	// Token: 0x040003FE RID: 1022
	private AudioClip m_HorrorCueAudioClip;

	// Token: 0x040003FF RID: 1023
	private AudioClip m_HenryClip03;

	// Token: 0x04000400 RID: 1024
	private AudioClip m_HenryClip04;

	// Token: 0x04000401 RID: 1025
	private AudioClip m_HenryClip05;

	// Token: 0x04000402 RID: 1026
	private AudioClip m_SammyDialogueClip_01;
}
