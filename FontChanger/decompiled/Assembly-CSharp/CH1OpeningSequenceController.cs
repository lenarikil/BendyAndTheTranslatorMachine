using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000051 RID: 81
public class CH1OpeningSequenceController : BaseController
{
	// Token: 0x06000339 RID: 825 RVA: 0x000132F3 File Offset: 0x000114F3
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_DoorClip = GameManager.Instance.GetAudioClip("Audio/SFX/Door/SFX_Door_Unlock_Open_Close_01");
		this.m_HenryClip01 = GameManager.Instance.GetAudioClip("Audio/DIA/CH1/Henry/DIA_CH1_HENRY_01");
	}

	// Token: 0x0600033A RID: 826 RVA: 0x00013328 File Offset: 0x00011528
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.InkMachineRevealObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.DOSequence().OnComplete(new TweenCallback(base.SendOnComplete));
	}

	// Token: 0x0600033B RID: 827 RVA: 0x00013374 File Offset: 0x00011574
	private void ForceComplete()
	{
		GameManager.Instance.Player.transform.position = GameManager.Instance.GameData.CurrentSaveFile.CH1Data.PlayerPosition.GetVector();
		GameManager.Instance.Player.LookRotation(Quaternion.Euler(GameManager.Instance.GameData.CurrentSaveFile.CH1Data.PlayerRotation.GetVector()));
		GameManager.Instance.HideScreenBlocker(0.1f, 0.5f, null);
		this.UnlockPlayer();
		base.SendOnComplete();
	}

	// Token: 0x0600033C RID: 828 RVA: 0x00013408 File Offset: 0x00011608
	private Sequence DOSequence()
	{
		this.ResetSequence();
		float num = 1f;
		this.m_Sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.HideScreenBlocker(0.1f, 0f, null);
			GameManager.Instance.AudioManager.Play(this.m_DoorClip, AudioObjectType.SOUND_EFFECT, 0, false);
		});
		this.m_Sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.ShowChapterTitle("MENU/CH1_LABEL", "MENU/CH1_TITLE", true);
		});
		num += 4f;
		this.m_Sequence.InsertCallback(num, new TweenCallback(this.UnlockPlayer));
		this.m_Sequence.InsertCallback(1f + this.m_HenryClip01.length, new TweenCallback(this.PlayInitialDialogue));
		return this.m_Sequence;
	}

	// Token: 0x0600033D RID: 829 RVA: 0x000134B6 File Offset: 0x000116B6
	private void UnlockPlayer()
	{
		GameManager.Instance.Player.SetLock(false, false);
		GameManager.Instance.UnlockPause();
		GameManager.Instance.Player.SetCameraSway(true);
		GameManager.Instance.ShowCrosshair();
	}

	// Token: 0x0600033E RID: 830 RVA: 0x000134F0 File Offset: 0x000116F0
	private void PlayInitialDialogue()
	{
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip01, "DIACH1/DIA_CH1_HENRY_01", false)).OnComplete += delegate(object _sender, EventArgs _e)
		{
			GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH1_OBJ_01", "OBJECTIVES/CH1_OBJ_01_TIP", 4f, false, 0f));
		};
	}

	// Token: 0x0600033F RID: 831 RVA: 0x0001353C File Offset: 0x0001173C
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_Sequence = DOTween.Sequence();
	}

	// Token: 0x06000340 RID: 832 RVA: 0x0001354F File Offset: 0x0001174F
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
	}

	// Token: 0x06000341 RID: 833 RVA: 0x0001356C File Offset: 0x0001176C
	protected override void OnDisposed()
	{
		this.KillSequence();
		this.m_HenryClip01 = null;
		base.OnDisposed();
	}

	// Token: 0x0400029C RID: 668
	private Sequence m_Sequence;

	// Token: 0x0400029D RID: 669
	private AudioClip m_DoorClip;

	// Token: 0x0400029E RID: 670
	private AudioClip m_HenryClip01;
}
