using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000C1 RID: 193
public class CH4StairwellController : BaseController
{
	// Token: 0x06000958 RID: 2392 RVA: 0x0003C960 File Offset: 0x0003AB60
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_DialogueAliceSpiralStairClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH4/Alice/SpiralStairs");
		this.m_LostOneMusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH4/MUS_TheLostOnes");
		this.m_ArmsTemp.SetActive(false);
		this.m_DoorBlockage.SetActive(false);
		this.m_EntranceTrigger.SetActive(false);
		this.m_AliceDialogueTrigger.SetActive(false);
		this.m_LostOneTrigger.SetActive(false);
		this.m_InkMachineLoop.gameObject.SetActive(false);
	}

	// Token: 0x06000959 RID: 2393 RVA: 0x0003C9EC File Offset: 0x0003ABEC
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.LostOnesObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.m_DoorController.OnInteracted += this.HandleOnDoorOpen;
		this.m_EntranceTrigger.OnEnter += this.HandleEntranceTriggerOnEnter;
		this.m_EntranceTrigger.SetActive(true);
	}

	// Token: 0x0600095A RID: 2394 RVA: 0x0003CA5C File Offset: 0x0003AC5C
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH4_save_point_03", 0f);
		this.m_DoorController.ForceOpen(145f);
		this.m_DoorController.Lock();
		this.m_InkMachineLoop.gameObject.SetActive(true);
		this.m_InkMachineLoop.Activate();
		this.m_DoorEntrance.gameObject.SetActive(false);
		this.m_DoorBlockage.SetActive(true);
		this.m_DoorPortal.open = false;
		base.SendOnComplete();
	}

	// Token: 0x0600095B RID: 2395 RVA: 0x0003CAE4 File Offset: 0x0003ACE4
	private void HandleEntranceTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_EntranceTrigger.OnEnter += this.HandleEntranceTriggerOnEnter;
		GameManager.Instance.GameCamera.VisionEffect.OnStop += this.HandleVisionEffectOnStop;
		GameManager.Instance.GameCamera.VisionEffect.OnStart += this.HandleVisionEffectOnStart;
		GameManager.Instance.GameCamera.VisionEffect.BeginEffect(false);
		DOTween.Sequence().InsertCallback(6f, delegate
		{
			GameManager.Instance.GameCamera.VisionEffect.EndEffect(false);
		});
		this.m_AliceDialogueTrigger.OnEnter += this.HandleAliceDialogueTriggerOnEnter;
		this.m_AliceDialogueTrigger.SetActive(true);
	}

	// Token: 0x0600095C RID: 2396 RVA: 0x0003CBB0 File Offset: 0x0003ADB0
	private void HandleVisionEffectOnStart(object sender, EventArgs e)
	{
		GameManager.Instance.GameCamera.VisionEffect.OnStart -= this.HandleVisionEffectOnStart;
		this.m_DoorEntrance.DOKill(false);
		this.m_DoorEntrance.gameObject.SetActive(false);
		this.m_DoorBlockage.SetActive(true);
		this.m_DoorPortal.open = false;
		GameManager.Instance.Player.SetSlowed(true);
		this.m_ArmsTemp.SetActive(true);
		for (int i = 0; i < this.m_Arms.Count; i++)
		{
			this.m_Arms[i].speed = Random.Range(0.85f, 1f);
			this.m_Arms[i].Play("Arm", 0, Random.Range(0f, 1f));
		}
	}

	// Token: 0x0600095D RID: 2397 RVA: 0x0003CC8C File Offset: 0x0003AE8C
	private void HandleVisionEffectOnStop(object sender, EventArgs e)
	{
		GameManager.Instance.GameCamera.VisionEffect.OnStop -= this.HandleVisionEffectOnStop;
		this.m_InkMachineLoop.gameObject.SetActive(true);
		this.m_InkMachineLoop.Activate();
		this.m_ArmsTemp.SetActive(false);
		this.m_FunnelCollider.SetActive(false);
		GameManager.Instance.Player.SetSlowed(false);
	}

	// Token: 0x0600095E RID: 2398 RVA: 0x0003CD00 File Offset: 0x0003AF00
	private void HandleAliceDialogueTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_AliceDialogueTrigger.OnEnter -= this.HandleAliceDialogueTriggerOnEnter;
		for (int i = 0; i < this.m_DialogueAliceSpiralStairClips.Length; i++)
		{
			AudioClip audioClip = this.m_DialogueAliceSpiralStairClips[i];
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(audioClip, SubtitleConstants.DIALOGUE_CH4_ALICE_SPIRAL_STAIRS[i], true));
		}
		this.m_LostOneTrigger.OnEnter += this.HandleLostOneTriggerOnEnter;
		this.m_LostOneTrigger.SetActive(true);
	}

	// Token: 0x0600095F RID: 2399 RVA: 0x0003CD7C File Offset: 0x0003AF7C
	private void HandleLostOneTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_LostOneTrigger.OnEnter -= this.HandleLostOneTriggerOnEnter;
		this.m_CrazyLostOne.Activate();
	}

	// Token: 0x06000960 RID: 2400 RVA: 0x0003CDA0 File Offset: 0x0003AFA0
	private void HandleOnDoorOpen(object sender, EventArgs e)
	{
		this.m_DoorController.OnInteracted -= this.HandleOnDoorOpen;
		GameManager.Instance.AudioManager.Play(this.m_LostOneMusicClip, AudioObjectType.MUSIC, 0, false);
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.LostOnesObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x06000961 RID: 2401 RVA: 0x0003CE13 File Offset: 0x0003B013
	protected override void OnDisposed()
	{
		this.m_DialogueAliceSpiralStairClips = null;
		this.m_LostOneMusicClip = null;
		base.OnDisposed();
	}

	// Token: 0x0400084E RID: 2126
	[Header("Stairwell")]
	[SerializeField]
	private BaseDoorController m_DoorController;

	// Token: 0x0400084F RID: 2127
	[SerializeField]
	private EventTrigger m_EntranceTrigger;

	// Token: 0x04000850 RID: 2128
	[SerializeField]
	private Transform m_DoorEntrance;

	// Token: 0x04000851 RID: 2129
	[SerializeField]
	private GameObject m_FunnelCollider;

	// Token: 0x04000852 RID: 2130
	[SerializeField]
	private GameObject m_DoorBlockage;

	// Token: 0x04000853 RID: 2131
	[SerializeField]
	private OcclusionPortal m_DoorPortal;

	// Token: 0x04000854 RID: 2132
	[SerializeField]
	private GameObject m_ArmsTemp;

	// Token: 0x04000855 RID: 2133
	[SerializeField]
	private List<Animator> m_Arms;

	// Token: 0x04000856 RID: 2134
	[SerializeField]
	private EventTrigger m_AliceDialogueTrigger;

	// Token: 0x04000857 RID: 2135
	[SerializeField]
	private InkMachineLoopController m_InkMachineLoop;

	// Token: 0x04000858 RID: 2136
	[Header("Wandering Lost One")]
	[SerializeField]
	private CH4LostOneCrazy m_CrazyLostOne;

	// Token: 0x04000859 RID: 2137
	[SerializeField]
	private EventTrigger m_LostOneTrigger;

	// Token: 0x0400085A RID: 2138
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x0400085B RID: 2139
	private AudioClip[] m_DialogueAliceSpiralStairClips;

	// Token: 0x0400085C RID: 2140
	private AudioClip m_LostOneMusicClip;
}
