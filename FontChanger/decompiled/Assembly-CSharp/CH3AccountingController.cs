using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000074 RID: 116
public class CH3AccountingController : TMGMonoBehaviour
{
	// Token: 0x060004D3 RID: 1235 RVA: 0x0001E6DC File Offset: 0x0001C8DC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.AccountingRoom.IsComplete)
		{
			this.m_IsUnlocked = true;
			this.m_AccountingDoor.ForceOpen();
			this.m_AccountingDoor.Door.ForceOpen(140f);
			this.m_AccountingDoor.Door.Lock();
			if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.UsedAxe && GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ButcherGangTask.IsStarted)
			{
				if (this.m_HiddenAxe)
				{
					this.m_HiddenAxe.Interaction.SetActive(true);
				}
			}
			else if (this.m_HiddenAxe)
			{
				this.m_HiddenAxe.Dispose();
			}
		}
		else if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.AccountingRoom.IsStarted)
		{
			this.m_AccountingDoor.ForceOpen();
			this.m_AccountingDoor.Door.OnInteracted += this.HandleDoorOnInteracted;
		}
		else if (this.m_HiddenAxe)
		{
			this.m_HiddenAxe.Interaction.SetActive(false);
		}
		this.m_AxeOriginPosition = this.m_HiddenAxe.transform.position;
		this.m_AxeOriginRotation = this.m_HiddenAxe.transform.eulerAngles;
	}

	// Token: 0x060004D4 RID: 1236 RVA: 0x0001E857 File Offset: 0x0001CA57
	public void Activate()
	{
		if (!this.m_IsUnlocked)
		{
			this.m_IsUnlocked = true;
			this.m_AccountingDoor.OnUnlocked += this.HandleAccountingDoorOnUnlocked;
		}
	}

	// Token: 0x060004D5 RID: 1237 RVA: 0x0001E87F File Offset: 0x0001CA7F
	public void ActivateAxe()
	{
		if (this.m_HiddenAxe)
		{
			this.m_HiddenAxe.Interaction.OnInteracted += this.HandleAxeOnInteracted;
			this.m_HiddenAxe.Interaction.SetActive(true);
		}
	}

	// Token: 0x060004D6 RID: 1238 RVA: 0x0001E8BC File Offset: 0x0001CABC
	public void DisableAxe()
	{
		if (this.m_HiddenAxe && this.m_HiddenAxe.Interaction)
		{
			this.m_HiddenAxe.Interaction.SetActive(false);
		}
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.UsedAxe = false;
	}

	// Token: 0x060004D7 RID: 1239 RVA: 0x0001E914 File Offset: 0x0001CB14
	private void HandleAxeOnInteracted(object sender, EventArgs e)
	{
		if (this.m_HiddenAxe)
		{
			if (this.m_HiddenAxe.Interaction)
			{
				this.m_HiddenAxe.Interaction.OnInteracted -= this.HandleAxeOnInteracted;
			}
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data.UsedAxe = true;
		}
	}

	// Token: 0x060004D8 RID: 1240 RVA: 0x0001E978 File Offset: 0x0001CB78
	public void Reset()
	{
		if (this.m_HiddenAxe)
		{
			this.m_HiddenAxe.Dispose();
		}
		this.m_HiddenAxe = GameManager.Instance.AssetManager.CreateAsset<MeleeWeapon>("GamePlay/Weapons/Weapon_Axe");
		this.m_HiddenAxe.transform.position = this.m_AxeOriginPosition;
		this.m_HiddenAxe.transform.eulerAngles = this.m_AxeOriginRotation;
		this.m_HiddenAxe.Interaction.SetActive(false);
	}

	// Token: 0x060004D9 RID: 1241 RVA: 0x0001E9F4 File Offset: 0x0001CBF4
	private void HandleAccountingDoorOnUnlocked(object sender, EventArgs e)
	{
		this.m_AccountingDoor.OnUnlocked -= this.HandleAccountingDoorOnUnlocked;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.AccountingRoom.IsStarted = true;
		this.m_AccountingDoor.Door.OnInteracted += this.HandleDoorOnInteracted;
	}

	// Token: 0x060004DA RID: 1242 RVA: 0x0001EA54 File Offset: 0x0001CC54
	private void HandleDoorOnInteracted(object sender, EventArgs e)
	{
		this.m_AccountingDoor.Door.OnInteracted -= this.HandleDoorOnInteracted;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.AccountingRoom.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x060004DB RID: 1243 RVA: 0x0001EAAD File Offset: 0x0001CCAD
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000460 RID: 1120
	[SerializeField]
	private MeleeWeapon m_HiddenAxe;

	// Token: 0x04000461 RID: 1121
	[SerializeField]
	private BlockedDoorController m_AccountingDoor;

	// Token: 0x04000462 RID: 1122
	private Vector3 m_AxeOriginPosition;

	// Token: 0x04000463 RID: 1123
	private Vector3 m_AxeOriginRotation;

	// Token: 0x04000464 RID: 1124
	private bool m_IsUnlocked;
}
