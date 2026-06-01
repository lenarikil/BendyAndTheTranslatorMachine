using System;
using UnityEngine;

// Token: 0x0200006B RID: 107
public class CH2RitualRoomController : BaseController
{
	// Token: 0x06000463 RID: 1123 RVA: 0x0001B22B File Offset: 0x0001942B
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ScareTrigger.SetActive(false);
		this.m_Door.Lock();
	}

	// Token: 0x06000464 RID: 1124 RVA: 0x0001B24C File Offset: 0x0001944C
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.RitualObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.m_Door.Lock();
		this.m_Plank.OnBroken += this.HandlePlankOnBroken;
	}

	// Token: 0x06000465 RID: 1125 RVA: 0x0001B2A4 File Offset: 0x000194A4
	private void HandlePlankOnBroken(object sender, EventArgs e)
	{
		this.m_Plank.OnBroken -= this.HandlePlankOnBroken;
		this.m_Door.Unlock();
		this.m_ScareTrigger.SetActive(true);
		this.m_ScareTrigger.OnEnter += this.HandleScareTriggerOnEnter;
	}

	// Token: 0x06000466 RID: 1126 RVA: 0x0001B2F8 File Offset: 0x000194F8
	private void HandleScareTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_ScareTrigger.OnEnter -= this.HandleScareTriggerOnEnter;
		this.m_ScarePlank.Destroy(this.m_ScarePlank.transform.position + Vector3.up * 0.5f);
		GameManager.Instance.GameData.CurrentSaveFile.CH2Data.RitualObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x06000467 RID: 1127 RVA: 0x0001B384 File Offset: 0x00019584
	private void ForceComplete()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/CURRENT_OBJECTIVE_HEADER", "OBJECTIVES/OBJECTIVE_FIND_A_NEW_EXIT", string.Empty, 0f, false, 0f));
		GameManager.Instance.Player.WeaponGameObject = this.m_Axe.gameObject;
		GameManager.Instance.Player.EquipWeapon();
		if (this.m_Axe && this.m_Axe.Interaction != null)
		{
			this.m_Axe.Interaction.SetActive(false);
		}
		this.m_Axe.KillInteraction();
		this.m_Axe.Equip();
		this.m_Axe.transform.SetParent(GameManager.Instance.Player.WeaponParent);
		this.m_Axe.transform.localPosition = Vector3.zero;
		this.m_Axe.transform.localEulerAngles = Vector3.zero;
		this.m_Plank.gameObject.SetActive(false);
		this.m_ScarePlank.gameObject.SetActive(false);
		this.m_Door.ForceOpen(145f);
		this.m_Door.Lock();
		base.SendOnComplete();
	}

	// Token: 0x06000468 RID: 1128 RVA: 0x0001B4B6 File Offset: 0x000196B6
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x040003D2 RID: 978
	[Header("Objective: Leave the room!")]
	[SerializeField]
	private Breakable m_Plank;

	// Token: 0x040003D3 RID: 979
	[SerializeField]
	private BaseDoorController m_Door;

	// Token: 0x040003D4 RID: 980
	[Header("Jumpscare: Plank Break")]
	[SerializeField]
	private Breakable m_ScarePlank;

	// Token: 0x040003D5 RID: 981
	[SerializeField]
	private EventTrigger m_ScareTrigger;

	// Token: 0x040003D6 RID: 982
	[Header("Weapon")]
	[SerializeField]
	private MeleeWeapon m_Axe;

	// Token: 0x040003D7 RID: 983
	[Header("DEV CHEATS")]
	[SerializeField]
	private Transform m_CheatPoint;
}
