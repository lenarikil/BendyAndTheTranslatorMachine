using System;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x02000087 RID: 135
public class CH3LiftLandingController : BaseController
{
	// Token: 0x170000BB RID: 187
	// (get) Token: 0x0600060C RID: 1548 RVA: 0x000275B1 File Offset: 0x000257B1
	private BorisAi m_Boris
	{
		get
		{
			return GameManager.Instance.CharacterManager.Boris;
		}
	}

	// Token: 0x0600060D RID: 1549 RVA: 0x000275C2 File Offset: 0x000257C2
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ActivateTrigger.SetActive(false);
		this.m_LiftLowerTrigger.SetActive(false);
		this.m_BorisToLiftTrigger.SetActive(false);
	}

	// Token: 0x0600060E RID: 1550 RVA: 0x000275F0 File Offset: 0x000257F0
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.AliceLairObjective.IsStarted)
		{
			this.ForceGoToAlice();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.EnterLiftObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x0600060F RID: 1551 RVA: 0x00027654 File Offset: 0x00025854
	private void InternalActivate()
	{
		DOTween.Sequence().InsertCallback(0.5f, delegate
		{
			this.m_Boris.AddToWaypointList(this.m_LiftEntrancePath.Waypoints, false);
		});
		this.m_ActivateTrigger.OnEnter += this.HandleActivateTriggerOnEnter;
		this.m_ActivateTrigger.SetActive(true);
	}

	// Token: 0x06000610 RID: 1552 RVA: 0x000276A0 File Offset: 0x000258A0
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH3_save_point_08", 0f);
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/OBJECTIVE_FIND_A_NEW_EXIT", string.Empty, 0f, false, 0f));
		this.m_Boris.StopWaypointPathing();
		this.m_LiftController.EnableBoris();
		this.m_LiftController.GoToFloor(0, true, true);
		this.m_LiftLowerTrigger.OnEnter += this.HandleLiftLowerTriggerOnEnter;
		this.m_LiftLowerTrigger.SetActive(true);
	}

	// Token: 0x06000611 RID: 1553 RVA: 0x00027734 File Offset: 0x00025934
	private void ForceGoToAlice()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_16", "OBJECTIVES/CH3_OBJECTIVE_16_TIP", 0f, false, 0f));
		S13AudioManager.Instance.InvokeEvent("evt_CH3_save_point_08", 0f);
		base.SendOnComplete();
	}

	// Token: 0x06000612 RID: 1554 RVA: 0x00027784 File Offset: 0x00025984
	private void HandleActivateTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_ActivateTrigger.OnEnter -= this.HandleActivateTriggerOnEnter;
		this.m_LiftController.InitialArrival();
		this.m_BorisToLiftTrigger.OnEnter += this.HandleBorisToLiftTriggerOnEnter;
		this.m_BorisToLiftTrigger.SetActive(true);
	}

	// Token: 0x06000613 RID: 1555 RVA: 0x000277D8 File Offset: 0x000259D8
	private void HandleBorisToLiftTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_BorisToLiftTrigger.OnEnter -= this.HandleBorisToLiftTriggerOnEnter;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.EnterLiftObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		this.m_Boris.OnWaypointComplete += this.HandleBorisLiftNodeOnComplete;
		this.m_Boris.AddToWaypointList(this.m_LiftPath.Waypoints, false);
	}

	// Token: 0x06000614 RID: 1556 RVA: 0x0002785C File Offset: 0x00025A5C
	private void HandleBorisLiftNodeOnComplete(object sender, EventArgs e)
	{
		this.m_Boris.OnWaypointComplete -= this.HandleBorisLiftNodeOnComplete;
		this.m_Boris.StopWaypointPathing();
		if (this.m_LiftEntrancePath != null)
		{
			this.m_LiftEntrancePath.Dispose();
		}
		this.m_LiftPath.Dispose();
		this.m_Boris.transform.SetParent(this.m_LiftController.Lift);
		this.m_LiftController.EnableBoris();
		this.m_LiftLowerTrigger.OnEnter += this.HandleLiftLowerTriggerOnEnter;
		this.m_LiftLowerTrigger.SetActive(true);
	}

	// Token: 0x06000615 RID: 1557 RVA: 0x000278F8 File Offset: 0x00025AF8
	private void HandleLiftLowerTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_LiftLowerTrigger.OnEnter -= this.HandleLiftLowerTriggerOnEnter;
		this.m_LiftController.GoToAlice(0f, true);
		base.SendOnComplete();
	}

	// Token: 0x06000616 RID: 1558 RVA: 0x00027928 File Offset: 0x00025B28
	protected override void OnDisposed()
	{
		if (this.m_ActivateTrigger)
		{
			this.m_ActivateTrigger.OnEnter -= this.HandleActivateTriggerOnEnter;
		}
		if (this.m_LiftLowerTrigger)
		{
			this.m_LiftLowerTrigger.OnEnter -= this.HandleLiftLowerTriggerOnEnter;
		}
		if (this.m_BorisToLiftTrigger)
		{
			this.m_BorisToLiftTrigger.OnEnter -= this.HandleBorisToLiftTriggerOnEnter;
		}
		if (this.m_Boris)
		{
			this.m_Boris.OnWaypointComplete -= this.HandleBorisLiftNodeOnComplete;
		}
		base.OnDisposed();
	}

	// Token: 0x0400059B RID: 1435
	[Header("<Controllers>")]
	[SerializeField]
	private CH3LiftController m_LiftController;

	// Token: 0x0400059C RID: 1436
	[Header("Objective: Get To The Lift!")]
	[SerializeField]
	private EventTrigger m_ActivateTrigger;

	// Token: 0x0400059D RID: 1437
	[SerializeField]
	private EventTrigger m_LiftLowerTrigger;

	// Token: 0x0400059E RID: 1438
	[SerializeField]
	private EventTrigger m_BorisToLiftTrigger;

	// Token: 0x0400059F RID: 1439
	[SerializeField]
	private WaypointList m_LiftEntrancePath;

	// Token: 0x040005A0 RID: 1440
	[SerializeField]
	private WaypointList m_LiftPath;

	// Token: 0x040005A1 RID: 1441
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;
}
