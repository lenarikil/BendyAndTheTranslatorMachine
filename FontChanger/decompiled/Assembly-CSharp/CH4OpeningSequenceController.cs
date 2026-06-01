using System;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000BE RID: 190
public class CH4OpeningSequenceController : BaseController
{
	// Token: 0x06000934 RID: 2356 RVA: 0x0003B934 File Offset: 0x00039B34
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.AccountingObjective.IsStarted)
		{
			this.ForceComplete();
			return;
		}
		this.DOSequence().OnComplete(new TweenCallback(base.SendOnComplete));
	}

	// Token: 0x06000935 RID: 2357 RVA: 0x0003B980 File Offset: 0x00039B80
	private void ForceComplete()
	{
		GameManager.Instance.Player.transform.position = GameManager.Instance.GameData.CurrentSaveFile.CH4Data.PlayerPosition.GetVector();
		GameManager.Instance.Player.LookRotation(Quaternion.Euler(GameManager.Instance.GameData.CurrentSaveFile.CH4Data.PlayerRotation.GetVector()));
		GameManager.Instance.HideScreenBlocker(0.1f, 0.5f, null);
		this.UnlockPlayer();
		base.SendOnComplete();
	}

	// Token: 0x06000936 RID: 2358 RVA: 0x0003BA14 File Offset: 0x00039C14
	private Sequence DOSequence()
	{
		this.ResetSequence();
		float num = 0f;
		this.m_Sequence.InsertCallback(num, delegate
		{
			S13AudioManager.Instance.PlayAudio("vo_henry_ch4_start");
		});
		num += 8.5f;
		this.m_Sequence.InsertCallback(num + 0.1f, delegate
		{
			GameManager.Instance.HideScreenBlocker(0f, 0f, null);
		});
		this.m_Sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.ShowChapterTitle("MENU/CH4_LABEL", "MENU/CH4_TITLE", true);
		});
		num += 4f;
		this.m_Sequence.InsertCallback(num, new TweenCallback(this.UnlockPlayer));
		num += 2.5f;
		this.m_Sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH4_OBJECTIVE_RESCUE_BORIS", string.Empty, 4f, false, 0f));
		});
		return this.m_Sequence;
	}

	// Token: 0x06000937 RID: 2359 RVA: 0x0003BB1A File Offset: 0x00039D1A
	private void UnlockPlayer()
	{
		GameManager.Instance.Player.SetLock(false, false);
		GameManager.Instance.UnlockPause();
		GameManager.Instance.Player.SetCameraSway(true);
		GameManager.Instance.ShowCrosshair();
	}

	// Token: 0x06000938 RID: 2360 RVA: 0x0003BB51 File Offset: 0x00039D51
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_Sequence = DOTween.Sequence();
	}

	// Token: 0x06000939 RID: 2361 RVA: 0x0003BB64 File Offset: 0x00039D64
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
	}

	// Token: 0x0600093A RID: 2362 RVA: 0x0003BB81 File Offset: 0x00039D81
	protected override void OnDisposed()
	{
		this.KillSequence();
		base.OnDisposed();
	}

	// Token: 0x0400082E RID: 2094
	private Sequence m_Sequence;
}
