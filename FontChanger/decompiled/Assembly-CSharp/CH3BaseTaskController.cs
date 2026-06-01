using System;
using UnityEngine;

// Token: 0x02000093 RID: 147
public class CH3BaseTaskController : BaseController
{
	// Token: 0x1400000C RID: 12
	// (add) Token: 0x06000696 RID: 1686 RVA: 0x0002A870 File Offset: 0x00028A70
	// (remove) Token: 0x06000697 RID: 1687 RVA: 0x0002A8A8 File Offset: 0x00028AA8
	public event EventHandler OnReady;

	// Token: 0x1400000D RID: 13
	// (add) Token: 0x06000698 RID: 1688 RVA: 0x0002A8E0 File Offset: 0x00028AE0
	// (remove) Token: 0x06000699 RID: 1689 RVA: 0x0002A918 File Offset: 0x00028B18
	public event EventHandler OnBegin;

	// Token: 0x1400000E RID: 14
	// (add) Token: 0x0600069A RID: 1690 RVA: 0x0002A950 File Offset: 0x00028B50
	// (remove) Token: 0x0600069B RID: 1691 RVA: 0x0002A988 File Offset: 0x00028B88
	public event EventHandler OnRestart;

	// Token: 0x170000BF RID: 191
	// (get) Token: 0x0600069C RID: 1692 RVA: 0x0002A9BD File Offset: 0x00028BBD
	public BaseWeapon Weapon
	{
		get
		{
			return this.m_Weapon;
		}
	}

	// Token: 0x0600069D RID: 1693 RVA: 0x0002A9C5 File Offset: 0x00028BC5
	public override void Activate()
	{
		if (this.m_Weapon)
		{
			this.m_Weapon.gameObject.SetActive(true);
		}
	}

	// Token: 0x0600069E RID: 1694 RVA: 0x0002A9E5 File Offset: 0x00028BE5
	protected void SetWeapon(BaseWeapon weapon)
	{
		this.m_Weapon = weapon;
		if (this.m_Weapon)
		{
			this.m_Weapon.Interaction.SetActive(false);
			this.m_Weapon.gameObject.SetActive(false);
		}
	}

	// Token: 0x0600069F RID: 1695 RVA: 0x0002AA1D File Offset: 0x00028C1D
	protected void EnableWeapon()
	{
		if (this.m_Weapon)
		{
			this.m_WeaponStationController.OnOpenComplete += this.HandleOnOpenComplete;
			this.m_WeaponStationController.Open();
		}
	}

	// Token: 0x060006A0 RID: 1696 RVA: 0x0002AA50 File Offset: 0x00028C50
	private void HandleOnOpenComplete(object sender, EventArgs e)
	{
		this.m_WeaponStationController.OnOpenComplete -= this.HandleOnOpenComplete;
		this.m_Weapon.OnEquipped += this.HandleWeaponOnEquipped;
		this.m_Weapon.Interaction.SetActive(true);
	}

	// Token: 0x060006A1 RID: 1697 RVA: 0x0002AA9C File Offset: 0x00028C9C
	private void HandleWeaponOnEquipped(object sender, EventArgs e)
	{
		this.m_Weapon.OnEquipped -= this.HandleWeaponOnEquipped;
		this.m_WeaponStationController.Close();
		this.m_WeaponStationController.Unblock();
		this.BeginTask();
	}

	// Token: 0x060006A2 RID: 1698 RVA: 0x0002AAD1 File Offset: 0x00028CD1
	protected virtual void BeginTask()
	{
	}

	// Token: 0x060006A3 RID: 1699 RVA: 0x0002AAD3 File Offset: 0x00028CD3
	protected void ActivateDropbox()
	{
		this.m_WeaponStationController.OnTaskComplete += this.HandleTaskOnComplete;
		this.m_WeaponStationController.ActivateDropbox();
	}

	// Token: 0x060006A4 RID: 1700 RVA: 0x0002AAF7 File Offset: 0x00028CF7
	private void HandleTaskOnComplete(object sender, EventArgs e)
	{
		this.m_WeaponStationController.OnTaskComplete -= this.HandleTaskOnComplete;
		base.SendOnComplete();
	}

	// Token: 0x060006A5 RID: 1701 RVA: 0x0002AB16 File Offset: 0x00028D16
	public void SendOnBegin()
	{
		this.OnBegin.Send(this);
	}

	// Token: 0x060006A6 RID: 1702 RVA: 0x0002AB24 File Offset: 0x00028D24
	public void SendOnReady()
	{
		this.OnReady.Send(this);
	}

	// Token: 0x060006A7 RID: 1703 RVA: 0x0002AB32 File Offset: 0x00028D32
	public void SendOnRestart()
	{
		this.OnRestart.Send(this);
	}

	// Token: 0x060006A8 RID: 1704 RVA: 0x0002AB40 File Offset: 0x00028D40
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000601 RID: 1537
	[Header("<Controllers>")]
	[SerializeField]
	protected CH3WeaponStationController m_WeaponStationController;

	// Token: 0x04000602 RID: 1538
	[SerializeField]
	protected CH3BendyController m_BendyController;

	// Token: 0x04000603 RID: 1539
	[SerializeField]
	protected CH3SearcherController m_SearcherController;

	// Token: 0x04000604 RID: 1540
	[SerializeField]
	protected CH3GangsterController m_GangsterController;

	// Token: 0x04000605 RID: 1541
	[HideInInspector]
	public int ID;

	// Token: 0x04000606 RID: 1542
	protected BaseWeapon m_Weapon;
}
