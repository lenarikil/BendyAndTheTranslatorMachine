using System;
using UnityEngine;

// Token: 0x02000062 RID: 98
public class CH2InfirmaryController : BaseController
{
	// Token: 0x060003F0 RID: 1008 RVA: 0x00017F6E File Offset: 0x0001616E
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_HenryClip11 = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Henry/DIA_CH2_HENRY_11");
		this.m_ValveEventTrigger.SetActive(false);
		this.m_Lever.Disable();
	}

	// Token: 0x060003F1 RID: 1009 RVA: 0x00017FA4 File Offset: 0x000161A4
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.InfirmaryObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.m_Blocker.SetActive(false);
		this.m_ValveEventTrigger.OnEnter += this.HandleValveTriggerOnEnter;
		this.m_ValveEventTrigger.SetActive(true);
	}

	// Token: 0x060003F2 RID: 1010 RVA: 0x00018008 File Offset: 0x00016208
	private void HandleValveTriggerOnEnter(object sender, EventArgs e)
	{
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip11, "DIACH2/DIA_CH2_HENRY_11", false));
		this.m_Valve.SetEmptyCollision(false);
		this.m_Valve.ActivateEmpty();
		this.m_Lever.OnComplete += this.HandleLeverOnComplete;
		this.m_Lever.Activate(false);
	}

	// Token: 0x060003F3 RID: 1011 RVA: 0x0001806C File Offset: 0x0001626C
	private void HandleLeverOnComplete(object sender, EventArgs e)
	{
		this.m_Lever.OnComplete -= this.HandleLeverOnComplete;
		this.m_GateDoor.Open();
		GameManager.Instance.GameData.CurrentSaveFile.CH2Data.InfirmaryObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x060003F4 RID: 1012 RVA: 0x000180D4 File Offset: 0x000162D4
	private void ForceComplete()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.SewersObjective.IsComplete)
		{
			this.m_Valve.ForceComplete();
		}
		else
		{
			this.m_Valve.SetEmptyCollision(false);
			this.m_Valve.ActivateEmpty();
		}
		this.m_Blocker.SetActive(false);
		this.m_GateDoor.ForceOpen();
		this.m_Lever.ForceComplete();
		base.SendOnComplete();
	}

	// Token: 0x060003F5 RID: 1013 RVA: 0x00018150 File Offset: 0x00016350
	protected override void OnDisposed()
	{
		if (this.m_Lever)
		{
			this.m_Lever.OnComplete -= this.HandleLeverOnComplete;
		}
		if (this.m_ValveEventTrigger)
		{
			this.m_ValveEventTrigger.OnEnter -= this.HandleValveTriggerOnEnter;
		}
		this.m_HenryClip11 = null;
		base.OnDisposed();
	}

	// Token: 0x04000353 RID: 851
	[Header("Objective: Go To The Sewers")]
	[SerializeField]
	private CH1PipeValve m_Valve;

	// Token: 0x04000354 RID: 852
	[SerializeField]
	private EventTrigger m_ValveEventTrigger;

	// Token: 0x04000355 RID: 853
	[SerializeField]
	private CH3LeverLight m_Lever;

	// Token: 0x04000356 RID: 854
	[SerializeField]
	private GenericDoorController m_GateDoor;

	// Token: 0x04000357 RID: 855
	[SerializeField]
	private GameObject m_Blocker;

	// Token: 0x04000358 RID: 856
	[SerializeField]
	private GameObject m_SammyDoorBlockage;

	// Token: 0x04000359 RID: 857
	[Header("DEV CHEATS")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x0400035A RID: 858
	private AudioClip m_HenryClip11;
}
