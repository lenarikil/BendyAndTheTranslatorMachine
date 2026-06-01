using System;
using S13Audio;
using UnityEngine;

// Token: 0x02000080 RID: 128
public class CH3DecisionController : BaseController
{
	// Token: 0x060005A5 RID: 1445 RVA: 0x00024A88 File Offset: 0x00022C88
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_GateCloseClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Gate_Close_01");
		this.m_SlowTrigger.SetActive(false);
		this.m_BendyTrigger.SetActive(false);
		this.m_AliceTrigger.SetActive(false);
		this.m_DecisionCompleteTrigger.SetActive(false);
		this.m_BendyGate.SetActive(false);
		this.m_AliceGate.SetActive(false);
		this.m_BendyWall.SetActive(false);
		this.m_AliceWall.SetActive(false);
	}

	// Token: 0x060005A6 RID: 1446 RVA: 0x00024B10 File Offset: 0x00022D10
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.DecisionObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.m_BendyTrigger.SetActive(true);
		this.m_BendyTrigger.OnEnter += this.HandleBendyTriggerOnEnter;
		this.m_AliceTrigger.SetActive(true);
		this.m_AliceTrigger.OnEnter += this.HandleAliceTriggerOnEnter;
		this.m_DecisionCompleteTrigger.SetActive(true);
		this.m_DecisionCompleteTrigger.OnEnter += this.HandleDecisionTriggerOnComplete;
		this.m_SlowTrigger.SetActive(true);
		this.m_SlowTrigger.OnEnter += this.HandleSlowTriggerOnEnter;
		this.m_SlowTrigger.OnExit += this.HandleSlowTriggerOnExit;
	}

	// Token: 0x060005A7 RID: 1447 RVA: 0x00024BE7 File Offset: 0x00022DE7
	private void HandleSlowTriggerOnEnter(object sender, EventArgs e)
	{
		GameManager.Instance.Player.SetSlowed(true);
		GameManager.Instance.Player.SetJump(false);
	}

	// Token: 0x060005A8 RID: 1448 RVA: 0x00024C09 File Offset: 0x00022E09
	private void HandleSlowTriggerOnExit(object sender, EventArgs e)
	{
		GameManager.Instance.Player.SetSlowed(false);
		GameManager.Instance.Player.SetJump(true);
	}

	// Token: 0x060005A9 RID: 1449 RVA: 0x00024C2C File Offset: 0x00022E2C
	private void HandleBendyTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_BendyTrigger.OnEnter -= this.HandleBendyTriggerOnEnter;
		GameManager.Instance.AudioManager.Play(this.m_GateCloseClip, AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ChoseDevilsPath = true;
		this.m_AliceRoom.Dispose();
		this.m_AliceGate.SetActive(true);
		this.m_AliceWall.SetActive(true);
	}

	// Token: 0x060005AA RID: 1450 RVA: 0x00024CA8 File Offset: 0x00022EA8
	private void HandleAliceTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_AliceTrigger.OnEnter -= this.HandleAliceTriggerOnEnter;
		GameManager.Instance.AudioManager.Play(this.m_GateCloseClip, AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ChoseDevilsPath = false;
		this.m_SlowTrigger.OnEnter -= this.HandleSlowTriggerOnEnter;
		this.m_SlowTrigger.OnExit -= this.HandleSlowTriggerOnExit;
		this.m_BendyRoom.Dispose();
		this.m_BendyGate.SetActive(true);
		this.m_BendyWall.SetActive(true);
	}

	// Token: 0x060005AB RID: 1451 RVA: 0x00024D50 File Offset: 0x00022F50
	private void HandleDecisionTriggerOnComplete(object sender, EventArgs e)
	{
		this.m_DecisionCompleteTrigger.OnEnter -= this.HandleDecisionTriggerOnComplete;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.DecisionObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x060005AC RID: 1452 RVA: 0x00024DAC File Offset: 0x00022FAC
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH3_save_point_05", 0f);
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ChoseDevilsPath)
		{
			this.m_AliceRoom.Dispose();
			this.m_AliceGate.SetActive(true);
			this.m_AliceDoor.ForceOpen(145f);
			this.m_AliceWall.SetActive(true);
			this.m_SlowTrigger.SetActive(true);
			this.m_SlowTrigger.OnEnter += this.HandleSlowTriggerOnEnter;
			this.m_SlowTrigger.OnExit += this.HandleSlowTriggerOnExit;
		}
		else
		{
			this.m_BendyRoom.Dispose();
			this.m_BendyGate.SetActive(true);
			this.m_BendyDoor.ForceOpen(-145f);
			this.m_BendyWall.SetActive(true);
		}
		base.SendOnComplete();
	}

	// Token: 0x060005AD RID: 1453 RVA: 0x00024E90 File Offset: 0x00023090
	protected override void OnDisposed()
	{
		if (this.m_BendyTrigger)
		{
			this.m_BendyTrigger.OnEnter -= this.HandleBendyTriggerOnEnter;
		}
		if (this.m_AliceTrigger)
		{
			this.m_AliceTrigger.OnEnter -= this.HandleAliceTriggerOnEnter;
		}
		if (this.m_DecisionCompleteTrigger)
		{
			this.m_DecisionCompleteTrigger.OnEnter -= this.HandleDecisionTriggerOnComplete;
		}
		if (this.m_SlowTrigger)
		{
			this.m_SlowTrigger.OnEnter -= this.HandleSlowTriggerOnEnter;
		}
		if (this.m_SlowTrigger)
		{
			this.m_SlowTrigger.OnExit -= this.HandleSlowTriggerOnExit;
		}
		this.m_GateCloseClip = null;
		base.OnDisposed();
	}

	// Token: 0x0400053A RID: 1338
	[Header("Choose Bendy!")]
	[SerializeField]
	private EventTrigger m_BendyTrigger;

	// Token: 0x0400053B RID: 1339
	[SerializeField]
	private EventTrigger m_SlowTrigger;

	// Token: 0x0400053C RID: 1340
	[SerializeField]
	private DisposableObject m_AliceRoom;

	// Token: 0x0400053D RID: 1341
	[SerializeField]
	private BaseDoorController m_AliceDoor;

	// Token: 0x0400053E RID: 1342
	[SerializeField]
	private GameObject m_AliceGate;

	// Token: 0x0400053F RID: 1343
	[SerializeField]
	private GameObject m_AliceWall;

	// Token: 0x04000540 RID: 1344
	[Header("Choose Alice!")]
	[SerializeField]
	private EventTrigger m_AliceTrigger;

	// Token: 0x04000541 RID: 1345
	[SerializeField]
	private DisposableObject m_BendyRoom;

	// Token: 0x04000542 RID: 1346
	[SerializeField]
	private BaseDoorController m_BendyDoor;

	// Token: 0x04000543 RID: 1347
	[SerializeField]
	private GameObject m_BendyGate;

	// Token: 0x04000544 RID: 1348
	[SerializeField]
	private GameObject m_BendyWall;

	// Token: 0x04000545 RID: 1349
	[Header("Chosen!")]
	[SerializeField]
	private EventTrigger m_DecisionCompleteTrigger;

	// Token: 0x04000546 RID: 1350
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x04000547 RID: 1351
	private AudioClip m_GateCloseClip;
}
