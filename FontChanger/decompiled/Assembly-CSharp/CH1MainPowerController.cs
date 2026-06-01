using System;
using System.Collections.Generic;
using DG.Tweening;
using I2.Loc;
using S13Audio;
using TMPro;
using UnityEngine;

// Token: 0x02000050 RID: 80
public class CH1MainPowerController : BaseController
{
	// Token: 0x0600032E RID: 814 RVA: 0x00012E80 File Offset: 0x00011080
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_LeverClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Mainr_Power_Lever_Turn_On_01");
		this.m_LightClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Light_Switch_Sammys_Room_01");
		this.m_Lever.SetActive(false);
		for (int i = 0; i < this.m_ActiveGameObjects.Count; i++)
		{
			this.m_ActiveGameObjects[i].SetActive(false);
		}
		this.m_MainPowerLight.TurnOff();
		this.SetScreenLabel("INWORLD/LOW PRESSURE", 0.5f, 0.25f, true);
	}

	// Token: 0x0600032F RID: 815 RVA: 0x00012F14 File Offset: 0x00011114
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.InkMachineObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.InkMachineObjective.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x06000330 RID: 816 RVA: 0x00012F78 File Offset: 0x00011178
	private void InternalActivate()
	{
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH1_OBJ_05", string.Empty, 4f, false, 0f));
		GameManager.Instance.GameData.CurrentSaveFile.CH1Data.InkMachineObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		this.InternalInitialize();
	}

	// Token: 0x06000331 RID: 817 RVA: 0x00012FE4 File Offset: 0x000111E4
	private void InternalInitialize()
	{
		this.SetScreenLabel("INWORLD/PRESSURE_READY", 0.5f, 0.25f, true);
		this.m_Lever.OnComplete += this.HandleLeverOnComplete;
		this.m_Lever.OnInteracted += this.HandleLeverOnInteracted;
		this.m_Lever.SetActive(true);
	}

	// Token: 0x06000332 RID: 818 RVA: 0x00013041 File Offset: 0x00011241
	private void ForceStart()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH1_OBJ_05", string.Empty, 0f, false, 0f));
		this.InternalInitialize();
	}

	// Token: 0x06000333 RID: 819 RVA: 0x00013074 File Offset: 0x00011274
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH1_save_point_04", 0f);
		this.SetScreenLabel("INWORLD/PRESSURE_RUNNING", 0.25f, 0.15f, true);
		for (int i = 0; i < this.m_ActiveGameObjects.Count; i++)
		{
			this.m_ActiveGameObjects[i].SetActive(true);
		}
		for (int j = 0; j < this.m_InkPipes.Count; j++)
		{
			this.m_InkPipes[j].TurnOn();
		}
		for (int k = 0; k < this.m_Pedestals.Count; k++)
		{
			this.m_Pedestals[k].TurnLightOff();
		}
		this.m_InkMachineController.TurnOn();
		this.m_MainPowerLight.TurnOn();
		this.m_HallwayLightController.TurnOff();
		this.m_HallwayLights.SetActive(false);
		this.m_MeatlyController.Activate();
		this.m_BreakRoomDoor.ForceClose();
		this.m_BreakRoomDoor.Lock();
		this.m_Lever.ForceOpen();
		base.SendOnComplete();
	}

	// Token: 0x06000334 RID: 820 RVA: 0x00013180 File Offset: 0x00011380
	private void HandleLeverOnInteracted(object sender, EventArgs e)
	{
		this.m_Lever.OnInteracted -= this.HandleLeverOnInteracted;
		this.m_Lever.SetActive(false);
		GameManager.Instance.AudioManager.Play(this.m_LeverClip, AudioObjectType.SOUND_EFFECT, 0, false);
	}

	// Token: 0x06000335 RID: 821 RVA: 0x000131C0 File Offset: 0x000113C0
	private void HandleLeverOnComplete(object sender, EventArgs e)
	{
		this.m_Lever.OnComplete -= this.HandleLeverOnComplete;
		GameManager.Instance.AudioManager.Play(this.m_LightClip, AudioObjectType.SOUND_EFFECT, 0, false);
		S13AudioManager.Instance.InvokeEvent("evt_main_power_switch_activated", 0f);
		GameManager.Instance.GameData.CurrentSaveFile.CH1Data.InkMachineObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		this.ForceComplete();
	}

	// Token: 0x06000336 RID: 822 RVA: 0x00013248 File Offset: 0x00011448
	private void SetScreenLabel(string label, float duration = 0.5f, float delay = 0.25f, bool toUpper = true)
	{
		this.m_ScreenLbl.DOKill(false);
		string empty = string.Empty;
		if (LocalizationManager.TryGetTranslation(label, out empty, true, 0, true, true, null, null))
		{
			label = empty;
		}
		if (toUpper)
		{
			label = label.ToUpper();
		}
		this.m_ScreenLbl.text = label;
		this.m_ScreenLbl.alpha = 1f;
		this.m_ScreenLbl.DOFade(0.25f, duration).SetDelay(delay).SetLoops(-1, LoopType.Yoyo)
			.SetEase(Ease.InOutQuad);
	}

	// Token: 0x06000337 RID: 823 RVA: 0x000132C8 File Offset: 0x000114C8
	protected override void OnDisposed()
	{
		this.m_ScreenLbl.DOKill(false);
		this.m_LeverClip = null;
		this.m_LightClip = null;
		base.OnDisposed();
	}

	// Token: 0x0400028F RID: 655
	[Header("<Controller>")]
	[SerializeField]
	private MeatlyController m_MeatlyController;

	// Token: 0x04000290 RID: 656
	[SerializeField]
	private List<CH1Pedestal> m_Pedestals;

	// Token: 0x04000291 RID: 657
	[Header("Objective: Turn On Ink Machine")]
	[SerializeField]
	private InkMachineController m_InkMachineController;

	// Token: 0x04000292 RID: 658
	[SerializeField]
	private List<GameObject> m_ActiveGameObjects;

	// Token: 0x04000293 RID: 659
	[SerializeField]
	private TextMeshPro m_ScreenLbl;

	// Token: 0x04000294 RID: 660
	[SerializeField]
	private InteractablePowerLever m_Lever;

	// Token: 0x04000295 RID: 661
	[SerializeField]
	private List<InkPipeController> m_InkPipes;

	// Token: 0x04000296 RID: 662
	[SerializeField]
	private LightController m_MainPowerLight;

	// Token: 0x04000297 RID: 663
	[SerializeField]
	private LightFixtureController m_HallwayLightController;

	// Token: 0x04000298 RID: 664
	[SerializeField]
	private GameObject m_HallwayLights;

	// Token: 0x04000299 RID: 665
	[SerializeField]
	private BaseDoorController m_BreakRoomDoor;

	// Token: 0x0400029A RID: 666
	private AudioClip m_LeverClip;

	// Token: 0x0400029B RID: 667
	private AudioClip m_LightClip;
}
