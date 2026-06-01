using System;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000C3 RID: 195
public class CH4WarehouseController : BaseController
{
	// Token: 0x0600096C RID: 2412 RVA: 0x0003D24C File Offset: 0x0003B44C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_HenryHauntedHouseClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH4/Henry/HauntedHouse/");
		this.m_MusicWelcomeToBendyLand = GameManager.Instance.GetAudioClip("Audio/MUS/CH4/MUS_WelcomeToBendyLand");
		this.m_HauntedHouseLantern.TurnOff();
		this.m_HauntedHouseTrigger.SetActive(false);
		for (int i = 0; i < this.m_HangingLights.Length; i++)
		{
			this.m_HangingLights[i].material.SetInt("_LightOn", 0);
			this.m_ActualLights[i].SetActive(false);
		}
		for (int j = 0; j < this.m_BendyLandLights.Length; j++)
		{
			this.m_BendyLandLights[j].TurnOff();
		}
		for (int k = 0; k < this.m_BendyLandSupportLights.Length; k++)
		{
			this.m_BendyLandSupportLights[k].SetActive(false);
		}
	}

	// Token: 0x0600096D RID: 2413 RVA: 0x0003D31C File Offset: 0x0003B51C
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.WarehouseObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.WarehouseObjective.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.m_EntranceTrigger.OnEnter += this.HandleEntranceTriggerOnEnter;
		this.m_EntranceTrigger.SetActive(true);
	}

	// Token: 0x0600096E RID: 2414 RVA: 0x0003D39C File Offset: 0x0003B59C
	private void ForceStart()
	{
		for (int i = 0; i < this.m_HangingLights.Length; i++)
		{
			this.m_HangingLights[i].material.SetInt("_LightOn", 1);
			this.m_ActualLights[i].SetActive(true);
		}
		this.m_HauntedHouseLantern.TurnOn();
		for (int j = 0; j < this.m_BendyLandLights.Length; j++)
		{
			this.m_BendyLandLights[j].TurnOn();
		}
		this.m_BendyLandSupportLights[0].SetActive(true);
		this.m_BendyLandSupportLights[1].SetActive(true);
		this.m_BendyLandLights[this.m_BendyLandLights.Length - 1].TurnOff();
		for (int k = 0; k < this.m_FinalLight.Length; k++)
		{
			this.m_FinalLight[k].SetActive(false);
		}
		this.m_HauntedHouseTrigger.OnEnter += this.HandleHauntedHouseTriggerOnEnter;
		this.m_HauntedHouseTrigger.SetActive(true);
	}

	// Token: 0x0600096F RID: 2415 RVA: 0x0003D484 File Offset: 0x0003B684
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH4_save_point_07", 0f);
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH4_OBJECTIVE_HAUNTED_HOUSE", "OBJECTIVES/CH4_OBJECTIVE_HAUNTED_HOUSE_TIP", 0f, false, 0f));
		for (int i = 0; i < this.m_HangingLights.Length; i++)
		{
			Material material = this.m_HangingLights[i].material;
			GameObject gameObject = this.m_ActualLights[i];
			material.SetInt("_LightOn", 1);
			gameObject.SetActive(true);
		}
		this.m_HauntedHouseLantern.TurnOn();
		for (int j = 0; j < this.m_BendyLandLights.Length; j++)
		{
			this.m_BendyLandLights[j].TurnOn();
		}
		this.m_BendyLandSupportLights[0].SetActive(true);
		this.m_BendyLandSupportLights[1].SetActive(true);
		this.m_BendyLandLights[this.m_BendyLandLights.Length - 1].TurnOff();
		for (int k = 0; k < this.m_FinalLight.Length; k++)
		{
			this.m_FinalLight[k].SetActive(false);
		}
		base.SendOnComplete();
	}

	// Token: 0x06000970 RID: 2416 RVA: 0x0003D590 File Offset: 0x0003B790
	private void HandleEntranceTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_EntranceTrigger.OnEnter -= this.HandleEntranceTriggerOnEnter;
		GameManager.Instance.AudioManager.Play(this.m_MusicWelcomeToBendyLand, AudioObjectType.MUSIC, 0, false);
		S13AudioManager.Instance.PlayAudio("sfx_warehouse_turns_on");
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		for (int i = 0; i < this.m_HangingLights.Length; i++)
		{
			num = (float)i * 0.5f;
			MeshRenderer meshRenderer = this.m_HangingLights[i];
			Material lightMaterial = meshRenderer.material;
			GameObject actualLight = this.m_ActualLights[i];
			sequence.InsertCallback(num, delegate
			{
				lightMaterial.SetInt("_LightOn", 1);
				actualLight.SetActive(true);
			});
		}
		sequence.InsertCallback(1.5f, new TweenCallback(this.m_HauntedHouseLantern.TurnOn));
		for (int j = 0; j < this.m_BendyLandLights.Length; j++)
		{
			LightBulbController lightBulbController = this.m_BendyLandLights[j];
			sequence.InsertCallback(num, new TweenCallback(lightBulbController.TurnOn));
			num = 1f + (float)j * 0.045f;
		}
		sequence.InsertCallback(1.2f, delegate
		{
			this.m_BendyLandSupportLights[0].SetActive(true);
		});
		sequence.InsertCallback(1.7f, delegate
		{
			this.m_BendyLandSupportLights[1].SetActive(true);
		});
		num += 0.25f;
		LightBulbController brokenBendyLandLight = this.m_BendyLandLights[this.m_BendyLandLights.Length - 1];
		sequence.InsertCallback(num, new TweenCallback(brokenBendyLandLight.TurnOff));
		sequence.InsertCallback(num + 0.15f, new TweenCallback(brokenBendyLandLight.TurnOn));
		sequence.InsertCallback(num + 0.3f, new TweenCallback(brokenBendyLandLight.TurnOff));
		sequence.InsertCallback(num + 0.5f, new TweenCallback(brokenBendyLandLight.TurnOn));
		sequence.InsertCallback(num + 0.6f, delegate
		{
			brokenBendyLandLight.TurnOff();
			for (int k = 0; k < this.m_FinalLight.Length; k++)
			{
				this.m_FinalLight[k].SetActive(false);
			}
			this.m_BendySignSparks.Emit(10);
		});
		sequence.OnComplete(delegate
		{
			this.m_HauntedHouseTrigger.OnEnter += this.HandleHauntedHouseTriggerOnEnter;
			this.m_HauntedHouseTrigger.SetActive(true);
		});
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.WarehouseObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x06000971 RID: 2417 RVA: 0x0003D7DC File Offset: 0x0003B9DC
	private void HandleHauntedHouseTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_HauntedHouseTrigger.OnEnter -= this.HandleHauntedHouseTriggerOnEnter;
		int num = this.m_HenryHauntedHouseClips.Length;
		for (int i = 0; i < num; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryHauntedHouseClips[i], SubtitleConstants.DIALOGUE_CH4_HAUNTED_HOUSE[i], true));
			if (i >= num - 1)
			{
				audioObject.OnComplete += delegate(object _sender, EventArgs _e)
				{
					GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH4_OBJECTIVE_HAUNTED_HOUSE", "OBJECTIVES/CH4_OBJECTIVE_HAUNTED_HOUSE_TIP", 4f, false, 0f));
					base.SendOnComplete();
				};
			}
		}
	}

	// Token: 0x06000972 RID: 2418 RVA: 0x0003D84D File Offset: 0x0003BA4D
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000861 RID: 2145
	[Header("Triggers")]
	[SerializeField]
	private EventTrigger m_EntranceTrigger;

	// Token: 0x04000862 RID: 2146
	[SerializeField]
	private EventTrigger m_HauntedHouseTrigger;

	// Token: 0x04000863 RID: 2147
	[Header("Lighting")]
	[SerializeField]
	private ParticleSystem m_BendySignSparks;

	// Token: 0x04000864 RID: 2148
	[SerializeField]
	private LightBulbController[] m_BendyLandLights;

	// Token: 0x04000865 RID: 2149
	[SerializeField]
	private GameObject[] m_BendyLandSupportLights;

	// Token: 0x04000866 RID: 2150
	[SerializeField]
	private MeshRenderer[] m_HangingLights;

	// Token: 0x04000867 RID: 2151
	[SerializeField]
	private GameObject[] m_ActualLights;

	// Token: 0x04000868 RID: 2152
	[SerializeField]
	private LightController m_HauntedHouseLantern;

	// Token: 0x04000869 RID: 2153
	[SerializeField]
	private GameObject[] m_FinalLight;

	// Token: 0x0400086A RID: 2154
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x0400086B RID: 2155
	private AudioClip[] m_HenryHauntedHouseClips;

	// Token: 0x0400086C RID: 2156
	private AudioClip m_MusicWelcomeToBendyLand;
}
