using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x0200009A RID: 154
public class CH3WeaponStationController : BaseController
{
	// Token: 0x1400000F RID: 15
	// (add) Token: 0x06000749 RID: 1865 RVA: 0x000301C8 File Offset: 0x0002E3C8
	// (remove) Token: 0x0600074A RID: 1866 RVA: 0x00030200 File Offset: 0x0002E400
	public event EventHandler OnTaskComplete;

	// Token: 0x14000010 RID: 16
	// (add) Token: 0x0600074B RID: 1867 RVA: 0x00030238 File Offset: 0x0002E438
	// (remove) Token: 0x0600074C RID: 1868 RVA: 0x00030270 File Offset: 0x0002E470
	public event EventHandler OnOpenComplete;

	// Token: 0x170000C0 RID: 192
	// (get) Token: 0x0600074D RID: 1869 RVA: 0x000302A5 File Offset: 0x0002E4A5
	public CH3WeaponStation WeaponStation
	{
		get
		{
			return this.m_WeaponStation;
		}
	}

	// Token: 0x0600074E RID: 1870 RVA: 0x000302AD File Offset: 0x0002E4AD
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_DropboxClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_dropboxinteract");
		this.m_BridgeBlocker.Init();
		this.m_BridgeBlocker.ForceOpen();
	}

	// Token: 0x0600074F RID: 1871 RVA: 0x000302E0 File Offset: 0x0002E4E0
	public void Block()
	{
		this.m_BridgeBlocker.Close();
	}

	// Token: 0x06000750 RID: 1872 RVA: 0x000302ED File Offset: 0x0002E4ED
	public void Unblock()
	{
		this.m_BridgeBlocker.Open();
	}

	// Token: 0x06000751 RID: 1873 RVA: 0x000302FA File Offset: 0x0002E4FA
	public void Open()
	{
		this.m_WeaponStation.OnOpen += this.HandleWeaponStationOnOpen;
		this.m_WeaponStation.Open();
	}

	// Token: 0x06000752 RID: 1874 RVA: 0x0003031E File Offset: 0x0002E51E
	private void HandleWeaponStationOnOpen(object sender, EventArgs e)
	{
		this.m_WeaponStation.OnOpen -= this.HandleWeaponStationOnOpen;
		this.OnOpenComplete.Send(this);
	}

	// Token: 0x06000753 RID: 1875 RVA: 0x00030343 File Offset: 0x0002E543
	public void Close()
	{
		this.m_WeaponStation.OnClose += this.HandleWeaponStationOnClose;
		this.m_WeaponStation.Close();
	}

	// Token: 0x06000754 RID: 1876 RVA: 0x00030367 File Offset: 0x0002E567
	private void HandleWeaponStationOnClose(object sender, EventArgs e)
	{
		this.m_WeaponStation.OnClose -= this.HandleWeaponStationOnClose;
	}

	// Token: 0x06000755 RID: 1877 RVA: 0x00030380 File Offset: 0x0002E580
	public void ActivateDropbox()
	{
		this.m_Dropbox.OnInteracted += this.HandleDropboxOnInteracted;
		this.m_Dropbox.OnDopped += this.HandleDropboxOnDropped;
		this.m_Dropbox.SetActive(true);
	}

	// Token: 0x06000756 RID: 1878 RVA: 0x000303BC File Offset: 0x0002E5BC
	private void HandleDropboxOnInteracted(object sender, EventArgs e)
	{
		this.m_Dropbox.OnInteracted -= this.HandleDropboxOnInteracted;
		this.m_Dropbox.SetActive(false);
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_DropboxClip, this.m_Dropbox.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		PlayerController player = GameManager.Instance.Player;
		if (player.InactiveWeapon)
		{
			Object.Destroy(player.WeaponGameObject);
			player.WeaponGameObject = player.InactiveWeapon;
			player.WeaponGameObject.SetActive(true);
			player.WeaponGameObject.transform.localPosition = Vector3.zero;
			player.WeaponGameObject.transform.localEulerAngles = Vector3.zero;
			player.InactiveWeapon = null;
		}
	}

	// Token: 0x06000757 RID: 1879 RVA: 0x00030482 File Offset: 0x0002E682
	private void HandleDropboxOnDropped(object sender, EventArgs e)
	{
		this.m_Dropbox.OnDopped -= this.HandleDropboxOnDropped;
		this.OnTaskComplete.Send(this);
	}

	// Token: 0x06000758 RID: 1880 RVA: 0x000304A8 File Offset: 0x0002E6A8
	protected override void OnDisposed()
	{
		this.OnTaskComplete = null;
		if (this.m_WeaponStation)
		{
			this.m_WeaponStation.OnOpen -= this.HandleWeaponStationOnOpen;
		}
		if (this.m_WeaponStation)
		{
			this.m_WeaponStation.OnClose -= this.HandleWeaponStationOnClose;
		}
		if (this.m_Dropbox)
		{
			this.m_Dropbox.OnInteracted -= this.HandleDropboxOnInteracted;
			this.m_Dropbox.OnDopped -= this.HandleDropboxOnDropped;
		}
		this.m_DropboxClip = null;
		this.m_BridgeBlocker.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x04000680 RID: 1664
	[Header("Weapon Station")]
	[SerializeField]
	private CH3WeaponStation m_WeaponStation;

	// Token: 0x04000681 RID: 1665
	[SerializeField]
	private CH3Dropbox m_Dropbox;

	// Token: 0x04000682 RID: 1666
	[SerializeField]
	private CH3BridgeBlocker m_BridgeBlocker;

	// Token: 0x04000683 RID: 1667
	private AudioClip m_DropboxClip;
}
