using System;
using S13Audio;
using UnityEngine;

// Token: 0x02000082 RID: 130
public class CH3HeavenlyToysController : BaseController
{
	// Token: 0x060005B8 RID: 1464 RVA: 0x000251CC File Offset: 0x000233CC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_EntranceMusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH3/MUS_CH3_formerglory");
		this.m_HummingClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Alice/ch3_alice_01_lobbyhumming");
		this.m_PowerLeverClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Mainr_Power_Lever_Turn_On_01");
		this.m_Henry13Clip = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Henry/ch3_henry_13_wowidontrememberanyofthis");
		this.m_HenryBlockingTheWayClip = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Henry/BlockingTheWay/");
		this.m_EntranceTrigger.SetActive(false);
		this.m_EntranceDialogueTrigger.SetActive(false);
		this.m_BlockageEventTrigger.SetActive(false);
		this.m_ToyMachineLever.SetActive(false);
	}

	// Token: 0x060005B9 RID: 1465 RVA: 0x00025278 File Offset: 0x00023478
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeavenlyToysObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeavenlyToysObjective.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x060005BA RID: 1466 RVA: 0x000252DC File Offset: 0x000234DC
	private void InternalActivate()
	{
		this.m_BlockedDoor.Lock();
		this.m_BlockageEventTrigger.OnEnter += this.HandleBlockageTriggerOnEnter;
		this.m_BlockageEventTrigger.SetActive(true);
		this.m_EntranceTrigger.OnEnter += this.HandleEntranceMusicOnEnter;
		this.m_EntranceTrigger.SetActive(true);
	}

	// Token: 0x060005BB RID: 1467 RVA: 0x0002533C File Offset: 0x0002353C
	private void ForceStart()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH3_save_point_03", 0f);
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_10", "OBJECTIVES/CH3_OBJECTIVE_10_TIP", 0f, false, 0f));
		this.m_BlockedDoor.Lock();
		this.m_ToyMachineLever.OnInteracted += this.HandleToyMachineLeverOnInteracted;
		this.m_ToyMachineLever.OnComplete += this.HandleToyMachineLeverOnComplete;
		this.m_ToyMachineLever.SetActive(true);
	}

	// Token: 0x060005BC RID: 1468 RVA: 0x000253CC File Offset: 0x000235CC
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH3_save_point_03", 0f);
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_12", string.Empty, 0f, false, 0f));
		this.m_ToyMachineLever.ForceOpen();
		this.m_LightFixture.TurnOn();
		this.m_ToyMachine.Activate(true);
		this.m_BlockedDoor.Unlock();
		base.SendOnComplete();
	}

	// Token: 0x060005BD RID: 1469 RVA: 0x0002544C File Offset: 0x0002364C
	private void HandleEntranceMusicOnEnter(object sender, EventArgs e)
	{
		this.m_EntranceTrigger.OnEnter -= this.HandleEntranceMusicOnEnter;
		GameManager.Instance.AudioManager.Play(this.m_EntranceMusicClip, AudioObjectType.MUSIC, 0, false).OnComplete += delegate(object _sender, EventArgs _e)
		{
			GameManager.Instance.AudioManager.Play(this.m_HummingClip, AudioObjectType.SOUND_EFFECT, 0, false);
		};
		this.m_EntranceDialogueTrigger.OnEnter += this.HandleEntranceDialogueOnEnter;
		this.m_EntranceDialogueTrigger.SetActive(true);
	}

	// Token: 0x060005BE RID: 1470 RVA: 0x000254BC File Offset: 0x000236BC
	private void HandleEntranceDialogueOnEnter(object sender, EventArgs e)
	{
		this.m_EntranceDialogueTrigger.OnEnter -= this.HandleEntranceDialogueOnEnter;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_Henry13Clip, "DIACH3/DIA_CH3_HENRY_13", false));
	}

	// Token: 0x060005BF RID: 1471 RVA: 0x000254F4 File Offset: 0x000236F4
	private void HandleBlockageTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_BlockageEventTrigger.OnEnter -= this.HandleBlockageTriggerOnEnter;
		for (int i = 0; i < this.m_HenryBlockingTheWayClip.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryBlockingTheWayClip[i], SubtitleConstants.DIA_CH3_HENRY_BLOCKING_THE_WAY[i], false));
			if (i >= this.m_HenryBlockingTheWayClip.Length - 1)
			{
				audioObject.OnComplete += this.HandleBlockingTheWayOnComplete;
			}
		}
	}

	// Token: 0x060005C0 RID: 1472 RVA: 0x0002556C File Offset: 0x0002376C
	private void HandleBlockingTheWayOnComplete(object sender, EventArgs e)
	{
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_10", "OBJECTIVES/CH3_OBJECTIVE_10_TIP", 4f, false, 0f));
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeavenlyToysObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		this.m_ToyMachineLever.OnInteracted += this.HandleToyMachineLeverOnInteracted;
		this.m_ToyMachineLever.OnComplete += this.HandleToyMachineLeverOnComplete;
		this.m_ToyMachineLever.SetActive(true);
	}

	// Token: 0x060005C1 RID: 1473 RVA: 0x0002560C File Offset: 0x0002380C
	private void HandleToyMachineLeverOnInteracted(object sender, EventArgs e)
	{
		this.m_ToyMachineLever.OnInteracted -= this.HandleToyMachineLeverOnInteracted;
		this.m_ToyMachineLever.SetActive(false);
		GameManager.Instance.AudioManager.Play(this.m_PowerLeverClip, AudioObjectType.SOUND_EFFECT, 0, false);
	}

	// Token: 0x060005C2 RID: 1474 RVA: 0x0002564C File Offset: 0x0002384C
	private void HandleToyMachineLeverOnComplete(object sender, EventArgs e)
	{
		this.m_ToyMachineLever.OnComplete -= this.HandleToyMachineLeverOnComplete;
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_11", "OBJECTIVES/CH3_OBJECTIVE_11_TIP", 4f, false, 0f));
		this.m_LightFixture.TurnOn();
		this.m_ToyMachine.OnComplete += this.HandleToyMachineOnComplete;
		this.m_ToyMachine.Activate(false);
	}

	// Token: 0x060005C3 RID: 1475 RVA: 0x000256C8 File Offset: 0x000238C8
	private void HandleToyMachineOnComplete(object sender, EventArgs e)
	{
		this.m_ToyMachine.OnComplete -= this.HandleToyMachineOnComplete;
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_12", string.Empty, 4f, false, 0f));
		this.m_BlockedDoor.Unlock();
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HeavenlyToysObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x060005C4 RID: 1476 RVA: 0x00025758 File Offset: 0x00023958
	protected override void OnDisposed()
	{
		if (this.m_BlockageEventTrigger)
		{
			this.m_BlockageEventTrigger.OnEnter -= this.HandleBlockageTriggerOnEnter;
		}
		if (this.m_ToyMachineLever)
		{
			this.m_ToyMachineLever.OnInteracted -= this.HandleToyMachineLeverOnInteracted;
		}
		if (this.m_ToyMachineLever)
		{
			this.m_ToyMachineLever.OnComplete -= this.HandleToyMachineLeverOnComplete;
		}
		if (this.m_ToyMachine)
		{
			this.m_ToyMachine.OnComplete -= this.HandleToyMachineOnComplete;
		}
		this.m_EntranceMusicClip = null;
		this.m_HummingClip = null;
		this.m_PowerLeverClip = null;
		this.m_Henry13Clip = null;
		this.m_HenryBlockingTheWayClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000553 RID: 1363
	[Header("Entrance!")]
	[SerializeField]
	private EventTrigger m_EntranceTrigger;

	// Token: 0x04000554 RID: 1364
	[SerializeField]
	private EventTrigger m_EntranceDialogueTrigger;

	// Token: 0x04000555 RID: 1365
	[Header("Objective: Clear Blockage!")]
	[SerializeField]
	private CH3ToyMachine m_ToyMachine;

	// Token: 0x04000556 RID: 1366
	[SerializeField]
	private InteractablePowerLever m_ToyMachineLever;

	// Token: 0x04000557 RID: 1367
	[SerializeField]
	private LightFixtureController m_LightFixture;

	// Token: 0x04000558 RID: 1368
	[SerializeField]
	private BaseDoorController m_BlockedDoor;

	// Token: 0x04000559 RID: 1369
	[SerializeField]
	private EventTrigger m_BlockageEventTrigger;

	// Token: 0x0400055A RID: 1370
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x0400055B RID: 1371
	private AudioClip m_EntranceMusicClip;

	// Token: 0x0400055C RID: 1372
	private AudioClip m_HummingClip;

	// Token: 0x0400055D RID: 1373
	private AudioClip m_PowerLeverClip;

	// Token: 0x0400055E RID: 1374
	private AudioClip m_Henry13Clip;

	// Token: 0x0400055F RID: 1375
	private AudioClip[] m_HenryBlockingTheWayClip;
}
