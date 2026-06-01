using System;
using System.Collections.Generic;
using S13Audio;
using TMG.Controls;
using UnityEngine;

// Token: 0x0200004B RID: 75
public class CH1FinaleController : BaseController
{
	// Token: 0x060002F5 RID: 757 RVA: 0x000117C8 File Offset: 0x0000F9C8
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_HenryClip07 = GameManager.Instance.GetAudioClip("Audio/DIA/CH1/Henry/DIA_CH1_HENRY_07");
		this.m_BoardsBreakClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Floor_Boards_Break_01.L");
		this.m_CollapsedVisuals.SetActive(false);
		this.m_Door.Lock();
		this.m_CeilingSpill.SetActive(false);
		this.m_AxeWeapon.Interaction.SetActive(false);
	}

	// Token: 0x060002F6 RID: 758 RVA: 0x0001183C File Offset: 0x0000FA3C
	public override void Activate()
	{
		this.m_AxeWeapon.OnEquipped += this.HandleAxeOnEquipped;
		this.m_AxeWeapon.Interaction.SetActive(true);
		this.m_CeilingPlank.OnBroken += this.HandleCeilingPlankOnBroken;
	}

	// Token: 0x060002F7 RID: 759 RVA: 0x00011888 File Offset: 0x0000FA88
	private void HandleCeilingPlankOnBroken(object sender, EventArgs e)
	{
		this.m_CeilingPlank.OnBroken -= this.HandleCeilingPlankOnBroken;
		this.m_CeilingSpill.SetActive(true);
	}

	// Token: 0x060002F8 RID: 760 RVA: 0x000118B0 File Offset: 0x0000FAB0
	private void HandleAxeOnEquipped(object sender, EventArgs e)
	{
		GameManager.Instance.ShowTutorial(new TutorialDataVO("Tutorial/TUTORIAL_ATTACK"));
		this.m_ShowAttackTutorial = true;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip07, "DIACH1/DIA_CH1_HENRY_07", false));
		for (int i = 0; i < this.m_Breakables.Count; i++)
		{
			this.m_Breakables[i].OnBroken += this.HandleOnBroken;
		}
	}

	// Token: 0x060002F9 RID: 761 RVA: 0x00011927 File Offset: 0x0000FB27
	private void Update()
	{
		if (this.m_ShowAttackTutorial && PlayerInput.Attack())
		{
			GameManager.Instance.HideTutorial();
			this.m_ShowAttackTutorial = false;
		}
	}

	// Token: 0x060002FA RID: 762 RVA: 0x0001194C File Offset: 0x0000FB4C
	private void HandleOnBroken(object sender, EventArgs e)
	{
		for (int i = 0; i < this.m_Breakables.Count; i++)
		{
			this.m_Breakables[i].OnBroken -= this.HandleOnBroken;
		}
		this.m_Door.Unlock();
		this.m_Door.OnInteracted += this.HandleDoorOnOpened;
	}

	// Token: 0x060002FB RID: 763 RVA: 0x000119B0 File Offset: 0x0000FBB0
	private void HandleDoorOnOpened(object sender, EventArgs e)
	{
		this.m_Door.OnInteracted -= this.HandleDoorOnOpened;
		this.m_CollapsedVisuals.SetActive(true);
		GameManager.Instance.AudioManager.Play(this.m_BoardsBreakClip, AudioObjectType.SOUND_EFFECT, 0, false);
		S13AudioManager.Instance.PlayAudioDelayed("sfx_collapse_ink", 1f);
		base.SendOnComplete();
	}

	// Token: 0x060002FC RID: 764 RVA: 0x00011A13 File Offset: 0x0000FC13
	protected override void OnDisposed()
	{
		this.m_HenryClip07 = null;
		this.m_BoardsBreakClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000255 RID: 597
	[Header("Axe")]
	[SerializeField]
	private MeleeWeapon m_AxeWeapon;

	// Token: 0x04000256 RID: 598
	[Header("Objective: Enter The Ritual Room")]
	[SerializeField]
	private GameObject m_CollapsedVisuals;

	// Token: 0x04000257 RID: 599
	[SerializeField]
	private BaseDoorController m_Door;

	// Token: 0x04000258 RID: 600
	[SerializeField]
	private List<Breakable> m_Breakables;

	// Token: 0x04000259 RID: 601
	[Header("Ceiling Plank")]
	[SerializeField]
	private Breakable m_CeilingPlank;

	// Token: 0x0400025A RID: 602
	[SerializeField]
	private GameObject m_CeilingSpill;

	// Token: 0x0400025B RID: 603
	private AudioClip m_HenryClip07;

	// Token: 0x0400025C RID: 604
	private AudioClip m_BoardsBreakClip;

	// Token: 0x0400025D RID: 605
	private bool m_ShowAttackTutorial;
}
