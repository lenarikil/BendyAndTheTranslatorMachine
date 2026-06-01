using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000BF RID: 191
public class CH4ResearchController : BaseController
{
	// Token: 0x0600093C RID: 2364 RVA: 0x0003BB98 File Offset: 0x00039D98
	public override void Init()
	{
		base.Init();
		for (int i = 0; i < this.m_Ai.Length; i++)
		{
			BaseAiController component = this.m_Ai[i].GetComponent<BaseAiController>();
			this.m_Ai[i].SetActive(false);
			if (component)
			{
				component.OnDeath += this.HandleButcherGangOnDeath;
				this.m_ButcherGang.Add(component);
			}
		}
	}

	// Token: 0x0600093D RID: 2365 RVA: 0x0003BC00 File Offset: 0x00039E00
	private void HandleButcherGangOnDeath(object sender, EventArgs e)
	{
		BaseAiController baseAiController = sender as BaseAiController;
		baseAiController.OnDeath -= this.HandleButcherGangOnDeath;
		if (this.m_ButcherGang.Contains(baseAiController))
		{
			int num = this.m_ButcherGang.IndexOf(baseAiController);
			if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[num] != -1)
			{
				GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[num] = GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[num] * 414;
				GameManager.Instance.GameDataManager.Save(true, false);
			}
		}
	}

	// Token: 0x0600093E RID: 2366 RVA: 0x0003BCAC File Offset: 0x00039EAC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_HenryDialogueResearch = GameManager.Instance.GetAudioClips("Audio/DIA/CH4/Henry/Research/");
		this.m_Henry05Clip = GameManager.Instance.GetAudioClip("Audio/DIA/CH4/Henry/DIA_CH4_HENRY_05");
		this.m_LeverClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Mainr_Power_Lever_Turn_On_01");
		this.m_FakeSoupCan = this.m_InteractableCan.GetComponent<BaconSoupWeapon>();
		this.m_Weapons.SetActive(true);
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.HasDied)
		{
			if (this.m_ActualWeapons)
			{
				Object.Destroy(this.m_ActualWeapons);
			}
		}
		else if (this.m_ActualWeapons)
		{
			this.m_ActualWeapons.SetActive(false);
		}
		this.m_LoseBaconTrigger.SetActive(false);
		this.m_ResearchLever.Disable();
		if (this.m_ResearchDoorLever)
		{
			this.m_ResearchDoorLever.SetActive(false);
		}
		this.m_ResearchEnterTrigger.SetActive(false);
		this.m_ResearchDialogueTrigger.SetActive(false);
		this.m_BaconSoupAudioSwitch = this.m_InteractableCan.GetComponentInChildren<S13Switch>();
	}

	// Token: 0x0600093F RID: 2367 RVA: 0x0003BDC4 File Offset: 0x00039FC4
	public override void Activate()
	{
		GameManager.Instance.Player.OnDeath += this.HandlePlayerOnDeath;
		for (int i = 0; i < this.m_Ai.Length; i++)
		{
			this.m_Ai[i].SetActive(true);
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.ResearchObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.ResearchObjective.IsStarted)
		{
			if (this.m_FakeSoupCan)
			{
				this.m_FakeSoupCan.Dispose();
			}
			if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.HasDied)
			{
				if (this.m_ActualWeapons)
				{
					Object.Destroy(this.m_ActualWeapons);
				}
			}
			else if (this.m_ActualWeapons)
			{
				this.m_ActualWeapons.SetActive(true);
			}
			this.m_ResearchLever.ForceComplete();
			this.m_ResearchDoor.ForceOpen();
			this.m_ResearchDoorLever.ForceOpen();
			this.m_PowerStation.OnPowerActivated += this.HandlePowerStationOnPowerActivated;
			this.m_PowerStation.ActivatePower();
			return;
		}
		this.m_ResearchDoor.Open();
		this.m_ResearchEnterTrigger.OnEnter += this.HandleResearchEnterTriggerOnEnter;
		this.m_ResearchEnterTrigger.SetActive(true);
		this.m_ResearchDialogueTrigger.OnEnter += this.HandleResearchDialogueTriggerOnEnter;
		this.m_ResearchDialogueTrigger.SetActive(true);
		if (this.m_FakeSoupCan)
		{
			this.m_FakeSoupCan.OnHit += this.HandleFakeSoupCanOnHit;
		}
		this.m_InteractableCan.OnInteracted += this.HandleOnCanInteracted;
		this.m_InteractableCan.SetActive(true);
		this.m_ResearchLever.OnComplete += this.HandleResearchLeverOnComplete;
	}

	// Token: 0x06000940 RID: 2368 RVA: 0x0003BFB0 File Offset: 0x0003A1B0
	private void HandleFakeSoupCanOnHit(object sender, EventArgs e)
	{
		this.m_FakeSoupCan.OnHit -= this.HandleFakeSoupCanOnHit;
		this.m_BaconSoupAudioSwitch.Play("land");
	}

	// Token: 0x06000941 RID: 2369 RVA: 0x0003BFDC File Offset: 0x0003A1DC
	private void HandleOnCanInteracted(object sender, EventArgs e)
	{
		this.m_InteractableCan.OnInteracted -= this.HandleOnCanInteracted;
		Rigidbody component = this.m_InteractableCan.GetComponent<Rigidbody>();
		component.isKinematic = false;
		component.velocity = component.transform.up * -10f + component.transform.right * -5f;
	}

	// Token: 0x06000942 RID: 2370 RVA: 0x0003C048 File Offset: 0x0003A248
	private void HandleResearchDialogueTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_ResearchDialogueTrigger.OnEnter -= this.HandleResearchDialogueTriggerOnEnter;
		for (int i = 0; i < this.m_HenryDialogueResearch.Length; i++)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryDialogueResearch[i], SubtitleConstants.DIALOGUE_CH4_HENRY_RESEARCH[i], true));
		}
	}

	// Token: 0x06000943 RID: 2371 RVA: 0x0003C09F File Offset: 0x0003A29F
	private void HandleResearchEnterTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_ResearchEnterTrigger.OnEnter -= this.HandleResearchEnterTriggerOnEnter;
		this.m_ResearchDoor.Close();
		this.m_ResearchLever.Activate(false);
	}

	// Token: 0x06000944 RID: 2372 RVA: 0x0003C0D0 File Offset: 0x0003A2D0
	private void HandleResearchLeverOnComplete(object sender, EventArgs e)
	{
		this.m_ResearchLever.OnComplete -= this.HandleResearchLeverOnComplete;
		this.m_ResearchDoorLever.OnInteracted += this.HandleResearchDoorLeverOnInteracted;
		this.m_ResearchDoorLever.SetActive(true);
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_Henry05Clip, SubtitleConstants.DIA_CH4_HENRY_05, false));
		this.m_LoseBaconTrigger.OnEnter += this.HandleLoseBaconTriggerOnEnter;
		this.m_LoseBaconTrigger.SetActive(true);
		this.m_PowerStation.OnPowerActivated += this.HandlePowerStationOnPowerActivated;
		this.m_PowerStation.ActivatePower();
	}

	// Token: 0x06000945 RID: 2373 RVA: 0x0003C178 File Offset: 0x0003A378
	private void HandleLoseBaconTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_LoseBaconTrigger.OnEnter -= this.HandleLoseBaconTriggerOnEnter;
		Object.Destroy(this.m_Weapons);
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.ResearchObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		if (GameManager.Instance.Player.WeaponGameObject)
		{
			DOTween.Sequence().InsertCallback(0.4f, delegate
			{
				GameManager.Instance.AudioManager.Play(this.m_CanDropClip, AudioObjectType.SOUND_EFFECT, 0, false);
			});
			GameObject gameObject = Object.Instantiate<GameObject>(this.m_BaconSoupPhysicsPrefab);
			gameObject.transform.position = GameManager.Instance.Player.WeaponGameObject.transform.position;
			gameObject.transform.eulerAngles = GameManager.Instance.Player.WeaponGameObject.transform.eulerAngles;
			Object.Destroy(GameManager.Instance.Player.WeaponGameObject);
			GameManager.Instance.Player.UnEquipWeapon();
		}
	}

	// Token: 0x06000946 RID: 2374 RVA: 0x0003C284 File Offset: 0x0003A484
	private void HandleResearchDoorLeverOnInteracted(object sender, EventArgs e)
	{
		this.m_ResearchDoorLever.OnInteracted -= this.HandleResearchDoorLeverOnInteracted;
		this.m_ResearchDoorLever.SetActive(false);
		GameManager.Instance.AudioManager.Play(this.m_LeverClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_ResearchDoor.Open();
	}

	// Token: 0x06000947 RID: 2375 RVA: 0x0003C2D8 File Offset: 0x0003A4D8
	private void HandlePowerStationOnPowerActivated(object sender, EventArgs e)
	{
		this.m_PowerStation.OnPowerActivated -= this.HandlePowerStationOnPowerActivated;
		if (this.m_ActualWeapons)
		{
			this.m_ActualWeapons.SetActive(true);
		}
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.ResearchObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x06000948 RID: 2376 RVA: 0x0003C34B File Offset: 0x0003A54B
	private void HandlePlayerOnDeath(object sender, EventArgs e)
	{
		if (this.m_ActualWeapons)
		{
			Object.Destroy(this.m_ActualWeapons);
		}
	}

	// Token: 0x06000949 RID: 2377 RVA: 0x0003C368 File Offset: 0x0003A568
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH4_save_point_09", 0f);
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.RideStorageObjective.IsStarted)
		{
			if (this.m_ActualWeapons)
			{
				Object.Destroy(this.m_ActualWeapons);
			}
		}
		else if (this.m_ActualWeapons)
		{
			this.m_ActualWeapons.SetActive(true);
		}
		this.m_ResearchLever.ForceComplete();
		this.m_ResearchDoorLever.ForceOpen();
		this.m_ResearchDoor.ForceOpen();
		this.m_PowerStation.ForceActivatePower();
		base.SendOnComplete();
	}

	// Token: 0x0600094A RID: 2378 RVA: 0x0003C410 File Offset: 0x0003A610
	protected override void OnDisposed()
	{
		if (GameManager.Instance.Player)
		{
			GameManager.Instance.Player.OnDeath -= this.HandlePlayerOnDeath;
		}
		this.m_LeverClip = null;
		this.m_Henry05Clip = null;
		base.OnDisposed();
	}

	// Token: 0x0400082F RID: 2095
	[Header("[Power Station]")]
	[SerializeField]
	private CH4WarehousePowerStation m_PowerStation;

	// Token: 0x04000830 RID: 2096
	[Header("Entrance")]
	[SerializeField]
	private EventTrigger m_ResearchEnterTrigger;

	// Token: 0x04000831 RID: 2097
	[SerializeField]
	private EventTrigger m_ResearchDialogueTrigger;

	// Token: 0x04000832 RID: 2098
	[Header("Interactables")]
	[SerializeField]
	private Interactable m_InteractableCan;

	// Token: 0x04000833 RID: 2099
	[Header("<Objective: Power Switch>")]
	[SerializeField]
	private CH3LeverLight m_ResearchLever;

	// Token: 0x04000834 RID: 2100
	[Header("<Objective: Open Door>")]
	[SerializeField]
	private GenericDoorController m_ResearchDoor;

	// Token: 0x04000835 RID: 2101
	[SerializeField]
	private InteractablePowerLever m_ResearchDoorLever;

	// Token: 0x04000836 RID: 2102
	[Header("BACON!")]
	[SerializeField]
	private EventTrigger m_LoseBaconTrigger;

	// Token: 0x04000837 RID: 2103
	[SerializeField]
	private GameObject m_Weapons;

	// Token: 0x04000838 RID: 2104
	[SerializeField]
	private GameObject m_ActualWeapons;

	// Token: 0x04000839 RID: 2105
	[SerializeField]
	private GameObject m_BaconSoupPhysicsPrefab;

	// Token: 0x0400083A RID: 2106
	[SerializeField]
	private AudioClip m_CanDropClip;

	// Token: 0x0400083B RID: 2107
	[Header("Enemies")]
	[SerializeField]
	private GameObject[] m_Ai;

	// Token: 0x0400083C RID: 2108
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x0400083D RID: 2109
	private AudioClip[] m_HenryDialogueResearch;

	// Token: 0x0400083E RID: 2110
	private BaconSoupWeapon m_FakeSoupCan;

	// Token: 0x0400083F RID: 2111
	private S13Switch m_BaconSoupAudioSwitch;

	// Token: 0x04000840 RID: 2112
	private AudioClip m_Henry05Clip;

	// Token: 0x04000841 RID: 2113
	private AudioClip m_LeverClip;

	// Token: 0x04000842 RID: 2114
	private List<BaseAiController> m_ButcherGang = new List<BaseAiController>();
}
