using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000065 RID: 101
public class CH2MainPowerController : BaseController
{
	// Token: 0x0600040E RID: 1038 RVA: 0x00018CD4 File Offset: 0x00016ED4
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Henry07Clip = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Henry/DIA_CH2_HENRY_07");
		this.m_HenryClip08 = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Henry/DIA_CH2_HENRY_08");
		this.m_PowerLeverClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Mainr_Power_Lever_Turn_On_01");
		this.m_LightClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Light_Switch_Sammys_Room_01");
		this.m_LobbyEntranceMusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH4/MUS_OldLightHead");
		this.m_EntranceTrigger.SetActive(false);
		for (int i = 0; i < this.m_LobbyLights.Count; i++)
		{
			GameObject lights = this.m_LobbyLights[i].Lights;
			if (lights != null)
			{
				foreach (object obj in lights.transform.parent)
				{
					Transform transform = (Transform)obj;
					if (transform.name == lights.name + " REPLACEMENT")
					{
						this.m_LobbyLights[i].Lights = transform.gameObject;
						break;
					}
				}
			}
			this.TurnOffLobbyLight(this.m_LobbyLights[i]);
		}
		for (int j = 0; j < this.m_MusicRoomLights.Count; j++)
		{
			GameObject lights2 = this.m_MusicRoomLights[j].Lights;
			if (lights2 != null)
			{
				foreach (object obj2 in lights2.transform.parent)
				{
					Transform transform2 = (Transform)obj2;
					if (transform2.name == lights2.name + " REPLACEMENT")
					{
						this.m_MusicRoomLights[j].Lights = transform2.gameObject;
						break;
					}
				}
			}
			this.TurnOffLobbyLight(this.m_MusicRoomLights[j]);
		}
		for (int k = 0; k < this.m_LobbyLongLights.Count; k++)
		{
			this.m_LobbyLongLights[k].TurnOff();
		}
		for (int l = 0; l < this.m_RecordingLbls.Count; l++)
		{
			this.m_RecordingLbls[l].SetActive(false);
		}
		this.m_InkStairwellEventTrigger.SetActive(false);
		this.m_DarknessProjection.SetActive(true);
		this.m_Lever.SetActive(false);
	}

	// Token: 0x0600040F RID: 1039 RVA: 0x00018F7C File Offset: 0x0001717C
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.MusicDepartmentObjective.IsStarted)
		{
			this.ForceComplete();
			return;
		}
		this.m_EntranceTrigger.OnEnter += this.HandleEntranceTriggerOnEnter;
		this.m_EntranceTrigger.SetActive(true);
		this.m_InkStairwellEventTrigger.OnEnter += this.HandleInkStairwellEventTriggerOnEnter;
		this.m_InkStairwellEventTrigger.SetActive(true);
		this.m_Lever.OnInteracted += this.HandleLeverOnInteracted;
		this.m_Lever.OnComplete += this.HandleLeverOnComplete;
	}

	// Token: 0x06000410 RID: 1040 RVA: 0x00019024 File Offset: 0x00017224
	private void HandleEntranceTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_EntranceTrigger.OnEnter -= this.HandleEntranceTriggerOnEnter;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_Henry07Clip, "DIACH2/DIA_CH2_HENRY_07", false));
		GameManager.Instance.AudioManager.Play(this.m_LobbyEntranceMusicClip, AudioObjectType.MUSIC, 0, false);
	}

	// Token: 0x06000411 RID: 1041 RVA: 0x00019080 File Offset: 0x00017280
	private void HandleLeverOnInteracted(object sender, EventArgs e)
	{
		this.m_Lever.OnInteracted -= this.HandleLeverOnInteracted;
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_PowerLeverClip, this.m_Lever.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_SearcherSpawnInkDrip.SetActive(true);
	}

	// Token: 0x06000412 RID: 1042 RVA: 0x000190DC File Offset: 0x000172DC
	private void HandleLeverOnComplete(object sender, EventArgs e)
	{
		this.m_Lever.OnComplete -= this.HandleLeverOnComplete;
		GameManager.Instance.GameData.CurrentSaveFile.CH2Data.MusicDepartmentObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		this.DOPowerSequence().OnComplete(new TweenCallback(base.SendOnComplete));
	}

	// Token: 0x06000413 RID: 1043 RVA: 0x00019148 File Offset: 0x00017348
	private void HandleInkStairwellEventTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_InkStairwellEventTrigger.OnEnter -= this.HandleInkStairwellEventTriggerOnEnter;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip08, "DIACH2/DIA_CH2_HENRY_08", false));
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_STAIRWELL", "OBJECTIVES/CH2_OBJECTIVE_STAIRWELL_TIP", 4f, false, 0f));
		this.m_Lever.SetActive(true);
	}

	// Token: 0x06000414 RID: 1044 RVA: 0x000191C0 File Offset: 0x000173C0
	private Sequence DOPowerSequence()
	{
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		for (int i = 0; i < this.m_LobbyLights.Count; i++)
		{
			CH2MainPowerController.LobbyLights lobbyLight = this.m_LobbyLights[i];
			sequence.InsertCallback(num, delegate
			{
				GameManager.Instance.AudioManager.Play(this.m_LightClip, AudioObjectType.SOUND_EFFECT, 0, false);
				this.TurnOnLobbyLight(lobbyLight);
			});
			num += 0.75f;
		}
		for (int j = 0; j < this.m_LobbyLongLights.Count; j++)
		{
			LightController lightController = this.m_LobbyLongLights[j];
			sequence.InsertCallback(num - 0.75f, delegate
			{
				lightController.TurnOff();
			});
		}
		for (int k = 0; k < this.m_MusicRoomLights.Count; k++)
		{
			CH2MainPowerController.LobbyLights musicRoomLight = this.m_MusicRoomLights[k];
			sequence.InsertCallback(num, delegate
			{
				this.TurnOnLobbyLight(musicRoomLight);
			});
		}
		num += 0.5f;
		sequence.InsertCallback(num, new TweenCallback(this.TurnOnRecordingLabels));
		return sequence;
	}

	// Token: 0x06000415 RID: 1045 RVA: 0x000192EC File Offset: 0x000174EC
	private void TurnOnRecordingLabels()
	{
		this.m_DarknessProjection.SetActive(false);
		for (int i = 0; i < this.m_RecordingLbls.Count; i++)
		{
			this.m_RecordingLbls[i].SetActive(true);
		}
	}

	// Token: 0x06000416 RID: 1046 RVA: 0x0001932D File Offset: 0x0001752D
	private void TurnOnLobbyLight(CH2MainPowerController.LobbyLights lobbyLight)
	{
		if (lobbyLight.LightFixture)
		{
			lobbyLight.LightFixture.TurnOn();
		}
		if (lobbyLight.Lights)
		{
			lobbyLight.Lights.SetActive(true);
		}
	}

	// Token: 0x06000417 RID: 1047 RVA: 0x00019360 File Offset: 0x00017560
	private void TurnOffLobbyLight(CH2MainPowerController.LobbyLights lobbyLight)
	{
		if (lobbyLight.LightFixture)
		{
			lobbyLight.LightFixture.TurnOff();
		}
		if (lobbyLight.Lights)
		{
			lobbyLight.Lights.SetActive(false);
		}
	}

	// Token: 0x06000418 RID: 1048 RVA: 0x00019394 File Offset: 0x00017594
	private void ForceComplete()
	{
		this.TurnOnRecordingLabels();
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_STAIRWELL", "OBJECTIVES/CH2_OBJECTIVE_STAIRWELL_TIP", 0f, false, 0f));
		this.m_Lever.ForceOpen();
		this.m_SearcherSpawnInkDrip.SetActive(true);
		for (int i = 0; i < this.m_LobbyLights.Count; i++)
		{
			this.TurnOnLobbyLight(this.m_LobbyLights[i]);
		}
		for (int j = 0; j < this.m_LobbyLongLights.Count; j++)
		{
			this.m_LobbyLongLights[j].TurnOn();
		}
		for (int k = 0; k < this.m_MusicRoomLights.Count; k++)
		{
			this.TurnOnLobbyLight(this.m_MusicRoomLights[k]);
		}
		base.SendOnComplete();
	}

	// Token: 0x06000419 RID: 1049 RVA: 0x00019464 File Offset: 0x00017664
	protected override void OnDisposed()
	{
		this.m_Henry07Clip = null;
		this.m_HenryClip08 = null;
		this.m_LightClip = null;
		this.m_PowerLeverClip = null;
		this.m_LobbyEntranceMusicClip = null;
		if (this.m_InkStairwellEventTrigger != null)
		{
			this.m_InkStairwellEventTrigger.OnEnter -= this.HandleInkStairwellEventTriggerOnEnter;
		}
		base.OnDisposed();
	}

	// Token: 0x04000376 RID: 886
	[Header("Triggers")]
	[SerializeField]
	private EventTrigger m_EntranceTrigger;

	// Token: 0x04000377 RID: 887
	[Header("Objective: Turn On Lobby Lights")]
	[SerializeField]
	private InteractablePowerLever m_Lever;

	// Token: 0x04000378 RID: 888
	[SerializeField]
	private List<GameObject> m_RecordingLbls;

	// Token: 0x04000379 RID: 889
	[SerializeField]
	private List<CH2MainPowerController.LobbyLights> m_LobbyLights;

	// Token: 0x0400037A RID: 890
	[SerializeField]
	private List<LightController> m_LobbyLongLights;

	// Token: 0x0400037B RID: 891
	[SerializeField]
	private List<CH2MainPowerController.LobbyLights> m_MusicRoomLights;

	// Token: 0x0400037C RID: 892
	[SerializeField]
	private EventTrigger m_InkStairwellEventTrigger;

	// Token: 0x0400037D RID: 893
	[SerializeField]
	private GameObject m_DarknessProjection;

	// Token: 0x0400037E RID: 894
	[SerializeField]
	private GameObject m_SearcherSpawnInkDrip;

	// Token: 0x0400037F RID: 895
	[Header("DEV CHEATS")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x04000380 RID: 896
	private AudioClip m_Henry07Clip;

	// Token: 0x04000381 RID: 897
	private AudioClip m_HenryClip08;

	// Token: 0x04000382 RID: 898
	private AudioClip m_PowerLeverClip;

	// Token: 0x04000383 RID: 899
	private AudioClip m_LightClip;

	// Token: 0x04000384 RID: 900
	private AudioClip m_LobbyEntranceMusicClip;

	// Token: 0x02000510 RID: 1296
	[Serializable]
	private class LobbyLights
	{
		// Token: 0x040020C6 RID: 8390
		public LightFixtureController LightFixture;

		// Token: 0x040020C7 RID: 8391
		public GameObject Lights;
	}
}
