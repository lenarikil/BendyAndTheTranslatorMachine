using System;
using S13Audio;
using UnityEngine;

// Token: 0x02000063 RID: 99
public class CH2LostKeysController : BaseController
{
	// Token: 0x170000A8 RID: 168
	// (get) Token: 0x060003F7 RID: 1015 RVA: 0x000181BA File Offset: 0x000163BA
	public Sprite KeySprite
	{
		get
		{
			return this.m_KeySprite;
		}
	}

	// Token: 0x060003F8 RID: 1016 RVA: 0x000181C2 File Offset: 0x000163C2
	public override void InitOnComplete()
	{
		this.m_KeyClip = GameManager.Instance.GetAudioClip("Audio/SFX/Collectables/SFX_Keys_Pickup_01");
		this.m_Keys.SetActive(false);
		this.m_ClosetDoor.Lock();
	}

	// Token: 0x060003F9 RID: 1017 RVA: 0x000181F0 File Offset: 0x000163F0
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.LostKeysObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.LostKeysObjective.IsStarted)
		{
			ObjectiveDataVO objectiveDataVO = ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_UNLOCK_CLOSET", "OBJECTIVES/CH2_OBJECTIVE_UNLOCK_CLOSET_TIP", 0f, false, 0f);
			objectiveDataVO.AddItemCounter(this.m_KeySprite, 0);
			GameManager.Instance.UpdateObjective(objectiveDataVO);
			this.m_AudioLogController.Activate();
			this.m_Keys.OnInteracted += this.HandleKeysOnCollected;
			this.m_Keys.SetActive(true);
			return;
		}
		this.m_AudioLogController.OnLostKeyObjective += this.HandleLostKeysObjectiveOnActive;
		this.m_AudioLogController.Activate();
	}

	// Token: 0x060003FA RID: 1018 RVA: 0x000182D0 File Offset: 0x000164D0
	private void HandleLostKeysObjectiveOnActive(object sender, EventArgs e)
	{
		GameManager.Instance.GameData.CurrentSaveFile.CH2Data.LostKeysObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		this.m_Keys.OnInteracted += this.HandleKeysOnCollected;
		this.m_Keys.SetActive(true);
	}

	// Token: 0x060003FB RID: 1019 RVA: 0x00018330 File Offset: 0x00016530
	private void HandleKeysOnCollected(object sender, EventArgs e)
	{
		this.m_Keys.OnInteracted -= this.HandleKeysOnCollected;
		this.m_Keys.Dispose();
		GameManager.Instance.ShowCollectable(CollectableDataVO.Create(this.m_KeyClip, "UI/ChapterOneCollectables/ChapterOneCollectables", "collectable_keys"));
		this.m_ClosetDoor.Unlock();
		GameManager.Instance.GameData.CurrentSaveFile.CH2Data.LostKeysObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x060003FC RID: 1020 RVA: 0x000183C0 File Offset: 0x000165C0
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH2_save_point_05", 0f);
		ObjectiveDataVO objectiveDataVO = ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_UNLOCK_CLOSET", "OBJECTIVES/CH2_OBJECTIVE_UNLOCK_CLOSET_TIP", 0f, false, 0f);
		objectiveDataVO.AddItemCounter(this.m_KeySprite, 1);
		GameManager.Instance.UpdateObjective(objectiveDataVO);
		this.m_AudioLogController.Activate();
		this.m_Keys.Dispose();
		this.m_ClosetDoor.Unlock();
		base.SendOnComplete();
	}

	// Token: 0x060003FD RID: 1021 RVA: 0x00018440 File Offset: 0x00016640
	protected override void OnDisposed()
	{
		if (this.m_Keys)
		{
			this.m_Keys.OnInteracted -= this.HandleKeysOnCollected;
		}
		this.m_KeyClip = null;
		base.OnDisposed();
	}

	// Token: 0x0400035B RID: 859
	[Header("<Controllers>")]
	[SerializeField]
	private CH2AudioLogsController m_AudioLogController;

	// Token: 0x0400035C RID: 860
	[Header("Objective: Find The Keys")]
	[SerializeField]
	private Interactable m_Keys;

	// Token: 0x0400035D RID: 861
	[SerializeField]
	private BaseDoorController m_ClosetDoor;

	// Token: 0x0400035E RID: 862
	[SerializeField]
	private Sprite m_KeySprite;

	// Token: 0x0400035F RID: 863
	[Header("DEV CHEATS")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x04000360 RID: 864
	private AudioClip m_KeyClip;
}
