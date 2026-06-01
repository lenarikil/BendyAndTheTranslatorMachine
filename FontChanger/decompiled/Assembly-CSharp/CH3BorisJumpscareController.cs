using System;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x0200007B RID: 123
public class CH3BorisJumpscareController : BaseController
{
	// Token: 0x0600054F RID: 1359 RVA: 0x00021B70 File Offset: 0x0001FD70
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_JumpscareClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Jumpscare_01");
		this.m_Henry24Clip = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/Henry/ch3_henry_24_thiswilldo");
		this.m_HenryBorisScareClip = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Henry/BorisScare/");
		this.m_Door.Lock();
		this.m_Boris = GameManager.Instance.CharacterManager.Boris;
		this.m_Cutout.position = this.m_StartCutoutPosition.position;
		this.m_Cutout.gameObject.SetActive(false);
		this.m_JumpscareTrigger.SetActive(false);
		this.m_AudioTrigger.SetActive(false);
		this.m_EnableGameObjects.SetActive(false);
	}

	// Token: 0x06000550 RID: 1360 RVA: 0x00021C2D File Offset: 0x0001FE2D
	public override void Activate()
	{
		this.m_InstancedPipe = Object.Instantiate<MeleeWeapon>(this.m_Pipe);
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.BorisJumpscareObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x06000551 RID: 1361 RVA: 0x00021C70 File Offset: 0x0001FE70
	private void InternalActivate()
	{
		this.m_InstancedPipe.gameObject.SetActive(true);
		this.m_InstancedPipe.transform.SetParent(this.m_Boris.PipeHand);
		this.m_InstancedPipe.transform.localPosition = Vector3.zero;
		this.m_InstancedPipe.transform.localEulerAngles = Vector3.zero;
		this.m_InstancedPipe.Interaction.SetActive(false);
		this.m_JumpscareTrigger.OnEnter += this.HandleJumpscareTriggerOnEnter;
		this.m_JumpscareTrigger.SetActive(true);
	}

	// Token: 0x06000552 RID: 1362 RVA: 0x00021D08 File Offset: 0x0001FF08
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH3_save_point_06", 0f);
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/OBJECTIVE_FIND_A_NEW_EXIT", string.Empty, 0f, false, 0f));
		this.m_Door.ForceOpen(145f);
		this.m_Door.Lock();
		this.m_PreviousDoor.ForceOpen(145f);
		this.m_PreviousDoor.Lock();
		GameManager.Instance.Player.WeaponGameObject = this.m_InstancedPipe.gameObject;
		this.m_InstancedPipe.gameObject.SetActive(true);
		this.m_InstancedPipe.transform.SetParent(GameManager.Instance.Player.WeaponParent);
		this.m_InstancedPipe.transform.localPosition = Vector3.zero;
		this.m_InstancedPipe.transform.localEulerAngles = Vector3.zero;
		this.m_InstancedPipe.Equip();
		this.m_InstancedPipe.Interaction.SetActive(false);
		this.m_InstancedPipe.Interaction.Dispose();
		this.m_EnableGameObjects.SetActive(true);
		this.m_Cutout.gameObject.SetActive(true);
		this.m_Cutout.position = this.m_EndCutoutPosition.position;
		this.m_Cutout.eulerAngles = this.m_EndCutoutPosition.eulerAngles;
		base.SendOnComplete();
	}

	// Token: 0x06000553 RID: 1363 RVA: 0x00021E78 File Offset: 0x00020078
	private void HandleJumpscareTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_JumpscareTrigger.OnEnter -= this.HandleJumpscareTriggerOnEnter;
		this.m_EnableGameObjects.SetActive(true);
		this.m_Cutout.gameObject.SetActive(true);
		GameManager.Instance.AudioManager.Play(this.m_JumpscareClip, AudioObjectType.SOUND_EFFECT, 0, false);
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		float num2 = 0.225f;
		sequence.Insert(num, this.m_Cutout.DOMove(this.m_ScareCutoutPosition.position, num2, false).SetEase(Ease.OutBack));
		sequence.Insert(num, this.m_Cutout.DORotate(this.m_ScareCutoutPosition.eulerAngles, num2, RotateMode.Fast).SetEase(Ease.OutBack));
		num += 0.825f;
		sequence.Insert(num, this.m_Cutout.DOMove(this.m_StartCutoutPosition.position, num2, false).SetEase(Ease.InBack));
		sequence.Insert(num, this.m_Cutout.DORotate(this.m_StartCutoutPosition.eulerAngles, num2, RotateMode.Fast).SetEase(Ease.InBack));
		sequence.OnComplete(new TweenCallback(this.ScareOnComplete));
	}

	// Token: 0x06000554 RID: 1364 RVA: 0x00021F9C File Offset: 0x0002019C
	private void ScareOnComplete()
	{
		this.m_Cutout.position = this.m_EndCutoutPosition.position;
		this.m_Cutout.eulerAngles = this.m_EndCutoutPosition.eulerAngles;
		this.m_AudioTrigger.SetActive(true);
		this.m_AudioTrigger.OnEnter += this.HandleAudioTriggerOnEnter;
	}

	// Token: 0x06000555 RID: 1365 RVA: 0x00021FF8 File Offset: 0x000201F8
	private void HandleAudioTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_AudioTrigger.OnEnter -= this.HandleAudioTriggerOnEnter;
		for (int i = 0; i < this.m_HenryBorisScareClip.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryBorisScareClip[i], SubtitleConstants.DIA_CH3_HENRY_BORIS_SCARE[i], false));
			if (i == 1)
			{
				audioObject.OnComplete += this.HandleBorisScareOnComplete;
			}
		}
	}

	// Token: 0x06000556 RID: 1366 RVA: 0x00022068 File Offset: 0x00020268
	private void HandleBorisScareOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleBorisScareOnComplete;
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_BORIS_PIPE", "OBJECTIVES/CH3_OBJECTIVE_BORIS_PIPE_TIP", 4f, false, 0f));
		this.m_InstancedPipe.Interaction.SetActive(true);
		this.m_InstancedPipe.OnEquipped += this.HandlePipeOnEquipped;
	}

	// Token: 0x06000557 RID: 1367 RVA: 0x000220E0 File Offset: 0x000202E0
	private void HandlePipeOnEquipped(object sender, EventArgs e)
	{
		this.m_InstancedPipe.OnEquipped -= this.HandlePipeOnEquipped;
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/OBJECTIVE_FIND_A_NEW_EXIT", string.Empty, 0f, false, 0f));
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_Henry24Clip, "DIACH3/DIA_CH3_HENRY_20", false));
		this.m_Door.OnOpen += this.HandleDoorOnOpened;
		this.m_Door.Unlock();
	}

	// Token: 0x06000558 RID: 1368 RVA: 0x0002216C File Offset: 0x0002036C
	private void HandleDoorOnOpened(object sender, EventArgs e)
	{
		this.m_Door.OnOpen -= this.HandleDoorOnOpened;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.BorisJumpscareObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x06000559 RID: 1369 RVA: 0x000221C6 File Offset: 0x000203C6
	protected override void OnDisposed()
	{
		this.m_JumpscareClip = null;
		this.m_Henry24Clip = null;
		this.m_HenryBorisScareClip = null;
		base.OnDisposed();
	}

	// Token: 0x040004D0 RID: 1232
	[Header("Boris")]
	[SerializeField]
	private BorisAi m_Boris;

	// Token: 0x040004D1 RID: 1233
	[SerializeField]
	private MeleeWeapon m_Pipe;

	// Token: 0x040004D2 RID: 1234
	[Header("GameObjects")]
	[SerializeField]
	private GameObject m_EnableGameObjects;

	// Token: 0x040004D3 RID: 1235
	[Header("Transforms")]
	[SerializeField]
	private Transform m_Cutout;

	// Token: 0x040004D4 RID: 1236
	[SerializeField]
	private Transform m_StartCutoutPosition;

	// Token: 0x040004D5 RID: 1237
	[SerializeField]
	private Transform m_ScareCutoutPosition;

	// Token: 0x040004D6 RID: 1238
	[SerializeField]
	private Transform m_EndCutoutPosition;

	// Token: 0x040004D7 RID: 1239
	[Header("Event Triggers")]
	[SerializeField]
	private EventTrigger m_JumpscareTrigger;

	// Token: 0x040004D8 RID: 1240
	[SerializeField]
	private EventTrigger m_AudioTrigger;

	// Token: 0x040004D9 RID: 1241
	[Header("Doors")]
	[SerializeField]
	private BaseDoorController m_Door;

	// Token: 0x040004DA RID: 1242
	[SerializeField]
	private BaseDoorController m_PreviousDoor;

	// Token: 0x040004DB RID: 1243
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x040004DC RID: 1244
	private MeleeWeapon m_InstancedPipe;

	// Token: 0x040004DD RID: 1245
	private AudioClip m_JumpscareClip;

	// Token: 0x040004DE RID: 1246
	private AudioClip m_Henry24Clip;

	// Token: 0x040004DF RID: 1247
	private AudioClip[] m_HenryBorisScareClip;
}
