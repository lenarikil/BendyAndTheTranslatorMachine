using System;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000BD RID: 189
public class CH4MapRoomController : BaseController
{
	// Token: 0x0600092B RID: 2347 RVA: 0x0003B608 File Offset: 0x00039808
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_LeverClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Mainr_Power_Lever_Turn_On_01");
		this.m_DoorLever.SetActive(false);
		this.m_ExitTrigger.SetActive(false);
		this.m_DarknessHideTrigger.SetActive(false);
		this.m_DarknessShowTrigger.SetActive(false);
	}

	// Token: 0x0600092C RID: 2348 RVA: 0x0003B660 File Offset: 0x00039860
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.MapRoomObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.m_DarknessShowTrigger.OnEnter += this.HandleDarknessShowTriggerOnEnter;
		this.m_DarknessHideTrigger.OnEnter += this.HandleDarknessHideTriggerOnEnter;
		this.m_DarknessHideTrigger.SetActive(true);
		this.m_DoorLever.OnInteracted += this.HandleDoorLeverOnInteracted;
		this.m_DoorLever.SetActive(true);
	}

	// Token: 0x0600092D RID: 2349 RVA: 0x0003B6F4 File Offset: 0x000398F4
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH4_save_point_06", 0f);
		this.m_DoorLever.transform.localEulerAngles += new Vector3(80f, 0f, 0f);
		this.m_DarknessHideTrigger.Dispose();
		this.m_DarknessShowTrigger.Dispose();
		this.m_Darkness.SetActive(false);
		this.m_WarehouseDoor.ForceOpen();
		base.SendOnComplete();
	}

	// Token: 0x0600092E RID: 2350 RVA: 0x0003B777 File Offset: 0x00039977
	private void HandleDarknessHideTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_DarknessHideTrigger.SetActive(false);
		this.m_DarknessShowTrigger.SetActive(true);
		this.m_Darkness.SetActive(false);
	}

	// Token: 0x0600092F RID: 2351 RVA: 0x0003B79D File Offset: 0x0003999D
	private void HandleDarknessShowTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_DarknessShowTrigger.SetActive(false);
		this.m_DarknessHideTrigger.SetActive(true);
		this.m_Darkness.SetActive(true);
	}

	// Token: 0x06000930 RID: 2352 RVA: 0x0003B7C4 File Offset: 0x000399C4
	private void HandleDoorLeverOnInteracted(object sender, EventArgs e)
	{
		this.m_DoorLever.OnInteracted -= this.HandleDoorLeverOnInteracted;
		this.m_DoorLever.SetActive(false);
		GameManager.Instance.AudioManager.Play(this.m_LeverClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_DoorLever.transform.DOLocalRotate(new Vector3(-80f, 0f, 0f), 0.5f, RotateMode.LocalAxisAdd).SetEase(Ease.OutBack);
		this.m_WarehouseDoor.Open();
		this.m_ExitTrigger.OnEnter += this.HandleExitTriggerOnEnter;
		this.m_ExitTrigger.SetActive(true);
	}

	// Token: 0x06000931 RID: 2353 RVA: 0x0003B870 File Offset: 0x00039A70
	private void HandleExitTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_Darkness.SetActive(false);
		this.m_DarknessHideTrigger.OnEnter -= this.HandleDarknessHideTriggerOnEnter;
		this.m_DarknessHideTrigger.SetActive(false);
		this.m_DarknessShowTrigger.OnEnter -= this.HandleDarknessShowTriggerOnEnter;
		this.m_DarknessShowTrigger.SetActive(false);
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.MapRoomObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x06000932 RID: 2354 RVA: 0x0003B905 File Offset: 0x00039B05
	protected override void OnDisposed()
	{
		this.m_DoorLever.OnInteracted -= this.HandleDoorLeverOnInteracted;
		this.m_LeverClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000826 RID: 2086
	[Header("Objective: Open Door")]
	[SerializeField]
	private Interactable m_DoorLever;

	// Token: 0x04000827 RID: 2087
	[SerializeField]
	private GenericDoorController m_WarehouseDoor;

	// Token: 0x04000828 RID: 2088
	[SerializeField]
	private EventTrigger m_ExitTrigger;

	// Token: 0x04000829 RID: 2089
	[Header("Darkness")]
	[SerializeField]
	private GameObject m_Darkness;

	// Token: 0x0400082A RID: 2090
	[SerializeField]
	private EventTrigger m_DarknessHideTrigger;

	// Token: 0x0400082B RID: 2091
	[SerializeField]
	private EventTrigger m_DarknessShowTrigger;

	// Token: 0x0400082C RID: 2092
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x0400082D RID: 2093
	private AudioClip m_LeverClip;
}
