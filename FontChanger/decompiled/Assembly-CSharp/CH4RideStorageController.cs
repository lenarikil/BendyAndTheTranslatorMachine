using System;
using S13Audio;
using UnityEngine;

// Token: 0x020000C0 RID: 192
public class CH4RideStorageController : BaseController
{
	// Token: 0x0600094D RID: 2381 RVA: 0x0003C48C File Offset: 0x0003A68C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Henry06Clip = GameManager.Instance.GetAudioClip("Audio/DIA/CH4/Henry/DIA_CH4_HENRY_06");
		this.m_StorageLever.Disable();
		this.m_StorageEnterTrigger.SetActive(false);
		for (int i = 0; i < this.m_StorageGates.Length; i++)
		{
			this.m_StorageGates[i].ForceOpen();
		}
	}

	// Token: 0x0600094E RID: 2382 RVA: 0x0003C4EC File Offset: 0x0003A6EC
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.RideStorageObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.RideStorageObjective.IsStarted)
		{
			this.ForceDeath();
			return;
		}
		this.m_StorageDoor.Open();
		this.m_StorageEnterTrigger.OnEnter += this.HandleStorageEnterTriggerOnEnter;
		this.m_StorageEnterTrigger.SetActive(true);
	}

	// Token: 0x0600094F RID: 2383 RVA: 0x0003C578 File Offset: 0x0003A778
	private void ForceDeath()
	{
		if (this.m_ActualWeapons)
		{
			Object.Destroy(this.m_ActualWeapons);
		}
		this.m_StorageLever.ForceComplete();
		this.m_StorageLeverDoor.ForceOpen();
		this.m_StorageDoor.ForceOpen();
		this.m_DeathSpawner.SetActive(false);
		this.m_Bert.ForceComplete();
		this.m_PowerStation.OnPowerActivated += this.HandlePowerStationOnPowerActivated;
		this.m_PowerStation.ActivatePower();
	}

	// Token: 0x06000950 RID: 2384 RVA: 0x0003C5F8 File Offset: 0x0003A7F8
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH4_save_point_10", 0f);
		if (this.m_ActualWeapons)
		{
			Object.Destroy(this.m_ActualWeapons);
		}
		this.m_StorageLever.ForceComplete();
		this.m_StorageLeverDoor.ForceOpen();
		this.m_StorageDoor.ForceOpen();
		this.m_DeathSpawner.SetActive(false);
		this.m_Bert.ForceComplete();
		this.m_PowerStation.ForceActivatePower();
		base.SendOnComplete();
	}

	// Token: 0x06000951 RID: 2385 RVA: 0x0003C67C File Offset: 0x0003A87C
	private void HandleStorageEnterTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_StorageEnterTrigger.OnEnter -= this.HandleStorageEnterTriggerOnEnter;
		if (this.m_ActualWeapons)
		{
			Object.Destroy(this.m_ActualWeapons);
		}
		this.m_StorageDoor.Close();
		this.m_Bert.OnBegin += this.HandleBertOnBegin;
		this.m_Bert.OnComplete += this.HandleBertOnComplete;
		this.m_Bert.Activate();
	}

	// Token: 0x06000952 RID: 2386 RVA: 0x0003C6FC File Offset: 0x0003A8FC
	private void HandleBertOnBegin(object sender, EventArgs e)
	{
		this.m_Bert.OnBegin -= this.HandleBertOnBegin;
		for (int i = 0; i < this.m_StorageGates.Length; i++)
		{
			this.m_StorageGates[i].Close();
		}
	}

	// Token: 0x06000953 RID: 2387 RVA: 0x0003C740 File Offset: 0x0003A940
	private void HandleBertOnComplete(object sender, EventArgs e)
	{
		this.m_Bert.OnComplete -= this.HandleBertOnComplete;
		for (int i = 0; i < this.m_StorageGates.Length; i++)
		{
			this.m_StorageGates[i].Open();
		}
		this.m_StorageLeverDoor.Open();
		if (GameManager.Instance.Player.WeaponGameObject && !GameManager.Instance.Player.WeaponGameObject.GetComponent<MeleeWeapon>() && GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[3] != -1)
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[3] = GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[3] * 414;
		}
		this.m_StorageLever.Activate(false);
		this.m_StorageLever.OnComplete += this.HandleStorageLeverOnComplete;
	}

	// Token: 0x06000954 RID: 2388 RVA: 0x0003C840 File Offset: 0x0003AA40
	private void HandleStorageLeverOnComplete(object sender, EventArgs e)
	{
		this.m_StorageLever.OnComplete -= this.HandleStorageLeverOnComplete;
		this.m_StorageDoor.Open();
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_Henry06Clip, SubtitleConstants.DIA_CH4_HENRY_06, false));
		this.m_DeathSpawner.SetActive(false);
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.RideStorageObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		this.m_PowerStation.OnPowerActivated += this.HandlePowerStationOnPowerActivated;
		this.m_PowerStation.ActivatePower();
	}

	// Token: 0x06000955 RID: 2389 RVA: 0x0003C8EC File Offset: 0x0003AAEC
	private void HandlePowerStationOnPowerActivated(object sender, EventArgs e)
	{
		this.m_PowerStation.OnPowerActivated -= this.HandlePowerStationOnPowerActivated;
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.RideStorageObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x06000956 RID: 2390 RVA: 0x0003C946 File Offset: 0x0003AB46
	protected override void OnDisposed()
	{
		this.m_Henry06Clip = null;
		base.OnDisposed();
	}

	// Token: 0x04000843 RID: 2115
	[Header("[Power Station]")]
	[SerializeField]
	private CH4WarehousePowerStation m_PowerStation;

	// Token: 0x04000844 RID: 2116
	[Header("Objective: Bert!")]
	[SerializeField]
	private CH3LeverLight m_StorageLever;

	// Token: 0x04000845 RID: 2117
	[SerializeField]
	private EventTrigger m_StorageEnterTrigger;

	// Token: 0x04000846 RID: 2118
	[SerializeField]
	private GenericDoorController m_StorageDoor;

	// Token: 0x04000847 RID: 2119
	[SerializeField]
	private GenericDoorController m_StorageLeverDoor;

	// Token: 0x04000848 RID: 2120
	[SerializeField]
	private GenericDoorController[] m_StorageGates;

	// Token: 0x04000849 RID: 2121
	[SerializeField]
	private CH4BertrumController m_Bert;

	// Token: 0x0400084A RID: 2122
	[SerializeField]
	private GameObject m_ActualWeapons;

	// Token: 0x0400084B RID: 2123
	[Header("Spawners")]
	[SerializeField]
	private GameObject m_DeathSpawner;

	// Token: 0x0400084C RID: 2124
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x0400084D RID: 2125
	private AudioClip m_Henry06Clip;
}
