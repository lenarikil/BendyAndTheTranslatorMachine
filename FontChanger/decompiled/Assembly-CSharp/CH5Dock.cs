using System;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000E8 RID: 232
public class CH5Dock : BaseController
{
	// Token: 0x06000AED RID: 2797 RVA: 0x00044798 File Offset: 0x00042998
	public override void InitOnComplete()
	{
		this.m_OtherBoat.gameObject.SetActive(false);
		this.m_ObjectiveTrigger.SetActive(false);
		this.m_Boat.position = this.m_L1StartLocation.position;
		this.m_Boat.eulerAngles = this.m_L1StartLocation.eulerAngles;
		base.InitOnComplete();
	}

	// Token: 0x06000AEE RID: 2798 RVA: 0x000447F4 File Offset: 0x000429F4
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.DockObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.DockObjective.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x06000AEF RID: 2799 RVA: 0x00044858 File Offset: 0x00042A58
	private void InternalActivate()
	{
		this.m_ObjectiveTrigger.OnEnter += this.HandleObjectiveTriggerOnEnter;
		this.m_ObjectiveTrigger.SetActive(true);
		this.m_ChuteBrakes.OnGo += this.HandleChuteBrakesOnGo;
		this.m_ChuteBrakes.Activate();
		this.m_OtherBoat.gameObject.SetActive(true);
		S13AudioManager.Instance.InvokeEvent("evt_ch5_boat_in_distance", 0f);
		this.m_OtherBoat.DOMove(this.m_OtherBoatEndLocation.position, 15f, false).SetEase(Ease.InQuad);
		this.m_OtherBoat.DORotate(this.m_OtherBoatEndLocation.eulerAngles, 15f, RotateMode.Fast).SetEase(Ease.InQuad).OnComplete(new TweenCallback(this.OtherBoatOnComplete));
	}

	// Token: 0x06000AF0 RID: 2800 RVA: 0x00044928 File Offset: 0x00042B28
	private void ForceStart()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/CURRENT_OBJECTIVE_HEADER", "OBJECTIVES/CH5_OBJECTIVE_LAUNCH_THE_BARGE", string.Empty, 0f, false, 0f));
		this.m_ChuteBrakes.OnGo += this.HandleChuteBrakesOnGo;
		this.m_ChuteBrakes.Activate();
	}

	// Token: 0x06000AF1 RID: 2801 RVA: 0x00044980 File Offset: 0x00042B80
	private void ForceComplete()
	{
		this.m_Boat.position = this.m_L2EndLocation.position;
		this.m_Boat.eulerAngles = this.m_L2EndLocation.eulerAngles;
		this.m_ChuteBrakes.AllowShimmer(false);
		this.m_ChuteBrakes.ForceRemoveEffects();
		this.m_ChuteBrakes.Activate();
		this.m_InitialBoatCollider.SetActive(false);
		base.SendOnComplete();
	}

	// Token: 0x06000AF2 RID: 2802 RVA: 0x000449F0 File Offset: 0x00042BF0
	private void HandleObjectiveTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_ObjectiveTrigger.OnEnter -= this.HandleObjectiveTriggerOnEnter;
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH5_OBJECTIVE_LAUNCH_THE_BARGE", string.Empty, 4f, false, 0f));
	}

	// Token: 0x06000AF3 RID: 2803 RVA: 0x00044A40 File Offset: 0x00042C40
	private void OtherBoatOnComplete()
	{
		this.m_OtherBoat.gameObject.SetActive(false);
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.DockObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x06000AF4 RID: 2804 RVA: 0x00044A90 File Offset: 0x00042C90
	private void HandleChuteBrakesOnGo(object sender, EventArgs e)
	{
		this.m_CurrentLocation++;
		if (this.m_CurrentLocation > this.m_LocationMax)
		{
			return;
		}
		Sequence sequence = DOTween.Sequence();
		if (this.m_CurrentLocation == 1)
		{
			S13AudioManager.Instance.InvokeEvent("evt_boat_chute_slide1", 0f);
			sequence.Insert(0f, this.m_Boat.DOMove(this.m_L1MidLocation.position, 2f, false).SetEase(Ease.InQuad));
			sequence.Insert(2f, this.m_Boat.DOMove(this.m_L1EndLocation.position, 3f, false).SetEase(Ease.Linear));
			sequence.Insert(2f, this.m_Boat.DORotate(this.m_L1EndLocation.eulerAngles, 0.6f, RotateMode.Fast).SetEase(Ease.Linear));
			return;
		}
		if (this.m_CurrentLocation == 2)
		{
			S13AudioManager.Instance.InvokeEvent("evt_boat_chute_slide2", 0f);
			sequence.Insert(0f, this.m_Boat.DOMove(this.m_L2MidLocation.position, 4f, false).SetEase(Ease.InQuad));
			sequence.Insert(4f, this.m_Boat.DOMove(this.m_L2EndLocation.position, 1f, false).SetEase(Ease.OutQuad));
			sequence.Insert(4f, this.m_Boat.DORotate(this.m_L2EndLocation.eulerAngles, 1.75f, RotateMode.Fast).SetEase(Ease.OutQuad));
			sequence.OnComplete(new TweenCallback(this.BoatOnComplete));
		}
	}

	// Token: 0x06000AF5 RID: 2805 RVA: 0x00044C28 File Offset: 0x00042E28
	private void BoatOnComplete()
	{
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.DockObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		this.m_InitialBoatCollider.SetActive(false);
		this.m_ChuteBrakes.OnGo -= this.HandleChuteBrakesOnGo;
		this.m_ChuteBrakes.AllowShimmer(false);
		this.m_ChuteBrakes.ForceRemoveEffects();
		this.m_ChuteBrakes.Activate();
		base.SendOnComplete();
	}

	// Token: 0x06000AF6 RID: 2806 RVA: 0x00044CB0 File Offset: 0x00042EB0
	protected override void OnDisposed()
	{
		if (this.m_ChuteBrakes)
		{
			this.m_ChuteBrakes.OnGo -= this.HandleChuteBrakesOnGo;
		}
		base.OnDisposed();
	}

	// Token: 0x040009A5 RID: 2469
	[Header("Boat Locations")]
	[SerializeField]
	private Transform m_Boat;

	// Token: 0x040009A6 RID: 2470
	[SerializeField]
	private EventTrigger m_ObjectiveTrigger;

	// Token: 0x040009A7 RID: 2471
	[Header("Launch 1")]
	[SerializeField]
	private Transform m_L1StartLocation;

	// Token: 0x040009A8 RID: 2472
	[SerializeField]
	private Transform m_L1MidLocation;

	// Token: 0x040009A9 RID: 2473
	[SerializeField]
	private Transform m_L1EndLocation;

	// Token: 0x040009AA RID: 2474
	[Header("Launch 2")]
	[SerializeField]
	private Transform m_L2MidLocation;

	// Token: 0x040009AB RID: 2475
	[SerializeField]
	private Transform m_L2EndLocation;

	// Token: 0x040009AC RID: 2476
	[Header("Brakes")]
	[SerializeField]
	private CH5ChuteBrakes m_ChuteBrakes;

	// Token: 0x040009AD RID: 2477
	[SerializeField]
	private GameObject m_InitialBoatCollider;

	// Token: 0x040009AE RID: 2478
	[Header("Tom & Alice Boat")]
	[SerializeField]
	private Transform m_OtherBoat;

	// Token: 0x040009AF RID: 2479
	[SerializeField]
	private Transform m_OtherBoatEndLocation;

	// Token: 0x040009B0 RID: 2480
	private int m_CurrentLocation;

	// Token: 0x040009B1 RID: 2481
	private int m_LocationMax = 2;
}
