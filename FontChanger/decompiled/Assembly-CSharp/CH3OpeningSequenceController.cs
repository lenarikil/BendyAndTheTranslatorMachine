using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000089 RID: 137
public class CH3OpeningSequenceController : BaseController
{
	// Token: 0x0600061E RID: 1566 RVA: 0x00027AEA File Offset: 0x00025CEA
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.SafehouseObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x0600061F RID: 1567 RVA: 0x00027B1C File Offset: 0x00025D1C
	private void InternalActivate()
	{
		this.m_GameCamTransform = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		this.m_GameCamTransform.position = this.m_BedPosition.position;
		this.m_GameCamTransform.eulerAngles = this.m_BedPosition.eulerAngles;
		this.DOSequence().OnComplete(new TweenCallback(this.SequenceOnComplete));
	}

	// Token: 0x06000620 RID: 1568 RVA: 0x00027B84 File Offset: 0x00025D84
	private void ForceComplete()
	{
		GameManager.Instance.Player.transform.position = GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PlayerPosition.GetVector();
		GameManager.Instance.Player.LookRotation(Quaternion.Euler(GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PlayerRotation.GetVector()));
		GameManager.Instance.HideScreenBlocker(1f, 0.5f, null);
		GameManager.Instance.Player.SetLock(false, false);
		GameManager.Instance.UnlockPause();
		GameManager.Instance.Player.SetCameraSway(true);
		GameManager.Instance.ShowCrosshair();
		base.SendOnComplete();
	}

	// Token: 0x06000621 RID: 1569 RVA: 0x00027C48 File Offset: 0x00025E48
	private Sequence DOSequence()
	{
		this.ResetSequence();
		float num = 0f;
		this.m_Sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.ShowChapterTitle("MENU/CH3_LABEL", "MENU/CH3_TITLE", true);
		});
		num += 1f;
		this.m_Sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.HideScreenBlocker(1f, 0f, null);
		});
		num += 4f;
		this.m_Sequence.Insert(num, this.m_GameCamTransform.DOMove(this.m_SitPosition.position, 1.75f, false).SetEase(Ease.InOutQuad));
		this.m_Sequence.Insert(num, this.m_GameCamTransform.DORotate(this.m_SitPosition.eulerAngles, 1.75f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num += 2f;
		this.m_Sequence.Insert(num, this.m_GameCamTransform.DOMove(this.m_PosterPosition.position, 2f, false).SetEase(Ease.InOutQuad));
		this.m_Sequence.Insert(num, this.m_GameCamTransform.DORotate(this.m_PosterPosition.eulerAngles, 2f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num += 3.5f;
		this.m_Sequence.Insert(num, this.m_GameCamTransform.DORotate(GameManager.Instance.Player.transform.eulerAngles, 2f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		this.m_Sequence.Insert(num, this.m_GameCamTransform.DOMove(GameManager.Instance.Player.HeadContainer.position, 3.5f, false).SetEase(Ease.InOutQuad));
		return this.m_Sequence;
	}

	// Token: 0x06000622 RID: 1570 RVA: 0x00027E0C File Offset: 0x0002600C
	private void SequenceOnComplete()
	{
		GameManager.Instance.GameCamera.ExitFreeRoamCam();
		GameManager.Instance.Player.SetLock(false, false);
		GameManager.Instance.UnlockPause();
		GameManager.Instance.Player.SetCameraSway(true);
		GameManager.Instance.ShowCrosshair();
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_01", string.Empty, 4f, false, 0f));
		base.SendOnComplete();
	}

	// Token: 0x06000623 RID: 1571 RVA: 0x00027E8C File Offset: 0x0002608C
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_Sequence = DOTween.Sequence();
	}

	// Token: 0x06000624 RID: 1572 RVA: 0x00027E9F File Offset: 0x0002609F
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
	}

	// Token: 0x06000625 RID: 1573 RVA: 0x00027EBC File Offset: 0x000260BC
	protected override void OnDisposed()
	{
		this.KillSequence();
		base.OnDisposed();
	}

	// Token: 0x040005A5 RID: 1445
	[SerializeField]
	private Transform m_BedPosition;

	// Token: 0x040005A6 RID: 1446
	[SerializeField]
	private Transform m_SitPosition;

	// Token: 0x040005A7 RID: 1447
	[SerializeField]
	private Transform m_PosterPosition;

	// Token: 0x040005A8 RID: 1448
	private Transform m_GameCamTransform;

	// Token: 0x040005A9 RID: 1449
	private Sequence m_Sequence;
}
