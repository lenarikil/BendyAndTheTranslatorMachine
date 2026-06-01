using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x02000047 RID: 71
public class CH1BasementController : BaseController
{
	// Token: 0x060002AF RID: 687 RVA: 0x0000F5BC File Offset: 0x0000D7BC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Door.Lock();
		this.m_ValveClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Valve_Turn_01");
	}

	// Token: 0x060002B0 RID: 688 RVA: 0x0000F5E4 File Offset: 0x0000D7E4
	public override void Activate()
	{
		this.m_CurrentValve = -1;
		this.SetNextValve();
		this.m_IsActivated = true;
		if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.BasementObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.BasementObjective.IsStarted)
		{
			return;
		}
		DOTween.Sequence().InsertCallback(2f, delegate
		{
			GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH1_OBJ_07", "OBJECTIVES/CH1_OBJ_07_TIP", 4f, false, 0f));
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data.BasementObjective.IsStarted = true;
			GameManager.Instance.GameDataManager.Save(false, true);
		});
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x0000F67C File Offset: 0x0000D87C
	private void Update()
	{
		if (!this.m_IsActivated || base.IsDisposed)
		{
			return;
		}
		bool flag = GameManager.Instance.Player.CurrentFootstepType == FootstepTypes.INK_DEEP;
		GameManager.Instance.Player.SetJump(!flag);
		GameManager.Instance.Player.SetSlowed(flag);
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x0000F6D0 File Offset: 0x0000D8D0
	private void SetNextValve()
	{
		this.m_CurrentValve++;
		if (this.m_CurrentValve > this.m_Valves.Count - 1)
		{
			this.m_Door.Unlock();
			this.m_Door.OnOpen += this.HandleDoorOnOpen;
			return;
		}
		this.SetValve(this.m_Valves[this.m_CurrentValve]);
	}

	// Token: 0x060002B3 RID: 691 RVA: 0x0000F73C File Offset: 0x0000D93C
	private void HandleDoorOnOpen(object sender, EventArgs e)
	{
		this.m_Door.OnOpen -= this.HandleDoorOnOpen;
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH1_OBJ_08", "OBJECTIVES/CH1_OBJ_08_TIP", 4f, false, 0f));
		GameManager.Instance.GameData.CurrentSaveFile.CH1Data.BasementObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x060002B4 RID: 692 RVA: 0x0000F7C0 File Offset: 0x0000D9C0
	private void SetValve(CH1PipeValve valve)
	{
		this.m_NextInkLevel = this.m_InkLevels[this.m_CurrentValve];
		this.m_ActiveValve = valve;
		this.m_ActiveValve.Activate();
		this.m_ActiveValve.OnInteracted += this.HandleValveOnInteracted;
	}

	// Token: 0x060002B5 RID: 693 RVA: 0x0000F80D File Offset: 0x0000DA0D
	private void HandleValveOnInteracted(object sender, EventArgs e)
	{
		this.m_ActiveValve.OnInteracted -= this.HandleValveOnInteracted;
		this.DOValveInteract().OnComplete(new TweenCallback(this.SetNextValve));
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x0000F840 File Offset: 0x0000DA40
	private Sequence DOValveInteract()
	{
		this.ResetSequence();
		float num = 0f;
		float num2 = 1f;
		if (this.m_CurrentValve == 0)
		{
			S13AudioManager.Instance.InvokeEvent("evt_stairwell_valve1", 0f);
		}
		else if (this.m_CurrentValve == 1)
		{
			S13AudioManager.Instance.InvokeEvent("evt_stairwell_valve2", 0f);
		}
		else if (this.m_CurrentValve == 2)
		{
			S13AudioManager.Instance.InvokeEvent("evt_stairwell_valve3", 0f);
		}
		GameManager.Instance.AudioManager.Play(this.m_ValveClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_Sequence.Insert(num, this.m_ActiveValve.DORotate(num2 + 1f));
		num += num2 / 2f;
		num2 = 14f / (float)(this.m_CurrentValve + 1);
		if (this.m_CurrentValve < this.m_Valves.Count - 1)
		{
			DisposableObject disposableObject = this.m_Blockers[this.m_CurrentValve];
			this.m_Sequence.InsertCallback(num + 2f, new TweenCallback(disposableObject.Dispose));
		}
		this.m_Sequence.Insert(num, this.m_Ink.DOLocalMoveY(this.m_NextInkLevel.localPosition.y, num2, false).SetEase(Ease.InOutQuad));
		return this.m_Sequence;
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x0000F988 File Offset: 0x0000DB88
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_Sequence = DOTween.Sequence();
	}

	// Token: 0x060002B8 RID: 696 RVA: 0x0000F99B File Offset: 0x0000DB9B
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x0000F9B8 File Offset: 0x0000DBB8
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH1_save_point_06", 0f);
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH1_OBJ_08", "OBJECTIVES/CH1_OBJ_08_TIP", 0f, false, 0f));
		this.m_Door.ForceOpen(145f);
		this.m_Door.Lock();
		this.m_Ink.gameObject.SetActive(false);
		base.SendOnComplete();
	}

	// Token: 0x060002BA RID: 698 RVA: 0x0000FA34 File Offset: 0x0000DC34
	protected override void OnDisposed()
	{
		this.KillSequence();
		this.m_ActiveValve = null;
		this.m_NextInkLevel = null;
		this.m_ValveClip = null;
		base.OnDisposed();
	}

	// Token: 0x040001F9 RID: 505
	[Header("Objective: Clear Ink")]
	[SerializeField]
	private Transform m_Ink;

	// Token: 0x040001FA RID: 506
	[SerializeField]
	private List<Transform> m_InkLevels;

	// Token: 0x040001FB RID: 507
	[SerializeField]
	private List<CH1PipeValve> m_Valves;

	// Token: 0x040001FC RID: 508
	[SerializeField]
	private List<DisposableObject> m_Blockers;

	// Token: 0x040001FD RID: 509
	[SerializeField]
	private BaseDoorController m_Door;

	// Token: 0x040001FE RID: 510
	[Header("DEV CHEATS")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x040001FF RID: 511
	private CH1PipeValve m_ActiveValve;

	// Token: 0x04000200 RID: 512
	private Transform m_NextInkLevel;

	// Token: 0x04000201 RID: 513
	private Sequence m_Sequence;

	// Token: 0x04000202 RID: 514
	private AudioClip m_ValveClip;

	// Token: 0x04000203 RID: 515
	private bool m_IsActivated;

	// Token: 0x04000204 RID: 516
	private int m_CurrentValve;
}
