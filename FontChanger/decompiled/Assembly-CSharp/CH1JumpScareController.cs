using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x0200004F RID: 79
public class CH1JumpScareController : BaseController
{
	// Token: 0x0600031B RID: 795 RVA: 0x000128BD File Offset: 0x00010ABD
	public override void Init()
	{
		base.Init();
		this.m_BendyDoor.Lock();
	}

	// Token: 0x0600031C RID: 796 RVA: 0x000128D0 File Offset: 0x00010AD0
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.CollectablesObjective.IsStarted)
		{
			this.m_Plank.gameObject.SetActive(false);
			return;
		}
		this.m_PlankFallClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_WoodPlankFall");
		this.m_JumpscareClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Jumpscare_01");
		this.m_HenryClip10 = GameManager.Instance.GetAudioClip("Audio/DIA/CH1/Henry/DIA_CH1_HENRY_10");
		this.m_PlankEventTrigger.SetActive(false);
		this.m_PlankExitTrigger.SetActive(false);
		this.m_Cutout.SetActive(false);
		this.m_JumpScareTrigger.SetActive(false);
		this.m_DestroyTrigger.SetActive(false);
		this.m_DialogueTrigger.SetActive(false);
	}

	// Token: 0x0600031D RID: 797 RVA: 0x0001299C File Offset: 0x00010B9C
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.CollectablesObjective.IsComplete)
		{
			this.ActivateBendyDoor();
			return;
		}
		this.ActivatePlankScare();
	}

	// Token: 0x0600031E RID: 798 RVA: 0x000129CB File Offset: 0x00010BCB
	private void ActivatePlankScare()
	{
		this.m_PlankEventTrigger.SetActive(true);
		this.m_PlankEventTrigger.OnEnter += this.HandleEventTriggerOnEnter;
	}

	// Token: 0x0600031F RID: 799 RVA: 0x000129F0 File Offset: 0x00010BF0
	private void HandleEventTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_PlankEventTrigger.OnEnter -= this.HandleEventTriggerOnEnter;
		this.DOPlankScare().OnComplete(new TweenCallback(this.PlankScareOnComplete));
	}

	// Token: 0x06000320 RID: 800 RVA: 0x00012A24 File Offset: 0x00010C24
	private Sequence DOPlankScare()
	{
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		sequence.Insert(num, this.m_Plank.DOMove(this.m_EndPosition.position, 1f, false).SetEase(Ease.OutBounce, 0.025f));
		num += 0.4f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.AudioManager.Play(this.m_PlankFallClip, AudioObjectType.SOUND_EFFECT, 0, false);
		});
		return sequence;
	}

	// Token: 0x06000321 RID: 801 RVA: 0x00012A88 File Offset: 0x00010C88
	private void PlankScareOnComplete()
	{
		this.m_PlankExitTrigger.SetActive(true);
		this.m_PlankExitTrigger.OnEnter += this.HandlePlankExitTriggerOnEnter;
	}

	// Token: 0x06000322 RID: 802 RVA: 0x00012AAD File Offset: 0x00010CAD
	private void HandlePlankExitTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_PlankExitTrigger.OnEnter -= this.HandlePlankExitTriggerOnEnter;
		this.ActivateCutoutScare();
	}

	// Token: 0x06000323 RID: 803 RVA: 0x00012ACC File Offset: 0x00010CCC
	private void ActivateCutoutScare()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH1Data.CollectablesObjective.IsComplete)
		{
			return;
		}
		this.m_Plank.gameObject.SetActive(false);
		this.m_Cutout.SetActive(true);
		this.m_JumpScareTrigger.SetActive(true);
		this.m_JumpScareTrigger.OnEnter += this.HandleJumpScareTriggerOnEnter;
		this.m_DialogueTrigger.SetActive(true);
		this.m_DialogueTrigger.OnEnter += this.HandleDialogueTriggerOnEnter;
	}

	// Token: 0x06000324 RID: 804 RVA: 0x00012B60 File Offset: 0x00010D60
	private void HandleJumpScareTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_JumpScareTrigger.OnEnter -= this.HandleJumpScareTriggerOnEnter;
		GameManager.Instance.AudioManager.Play(this.m_JumpscareClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_DestroyTrigger.SetActive(true);
		this.m_DestroyTrigger.OnEnter += this.HandleDestroyTriggerOnEnter;
	}

	// Token: 0x06000325 RID: 805 RVA: 0x00012BC0 File Offset: 0x00010DC0
	private void HandleDialogueTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_DialogueTrigger.OnEnter -= this.HandleDialogueTriggerOnEnter;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip10, "DIACH1/DIA_CH1_HENRY_10", false));
	}

	// Token: 0x06000326 RID: 806 RVA: 0x00012BF5 File Offset: 0x00010DF5
	private void HandleDestroyTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_DestroyTrigger.OnEnter -= this.HandleDestroyTriggerOnEnter;
		this.m_Cutout.SetActive(false);
		this.ActivateBendyDoor();
	}

	// Token: 0x06000327 RID: 807 RVA: 0x00012C20 File Offset: 0x00010E20
	private void ActivateBendyDoor()
	{
		this.m_BendyDoor.Unlock();
		this.m_BendyDoor.DoorSpeed = 0.35f;
		this.m_BendyDoor.OnInteract += this.HandleBendyDoorOnInteract;
	}

	// Token: 0x06000328 RID: 808 RVA: 0x00012C54 File Offset: 0x00010E54
	private void HandleBendyDoorOnInteract(object sender, EventArgs e)
	{
		this.m_BendyDoor.OnInteract -= this.HandleBendyDoorOnInteract;
		this.DOBendyDoor().OnComplete(new TweenCallback(base.SendOnComplete));
	}

	// Token: 0x06000329 RID: 809 RVA: 0x00012C88 File Offset: 0x00010E88
	private Sequence DOBendyDoor()
	{
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		float num2 = 0.15f;
		sequence.Insert(num, this.m_BendyDoorCutout.DOLocalMove(this.m_BendyDoorCutoutEndPosition.localPosition, num2, false).SetEase(Ease.Linear));
		sequence.Insert(num, this.m_BendyDoorCutout.DOLocalRotate(this.m_BendyDoorCutoutEndPosition.localEulerAngles, num2, RotateMode.Fast).SetEase(Ease.Linear));
		num += num2 / 2f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.AudioManager.Play(this.m_JumpscareClip, AudioObjectType.SOUND_EFFECT, 0, false);
		});
		sequence.InsertCallback(num + 0.25f, delegate
		{
		});
		return sequence;
	}

	// Token: 0x0600032A RID: 810 RVA: 0x00012D40 File Offset: 0x00010F40
	protected override void OnDisposed()
	{
		this.m_PlankFallClip = null;
		this.m_BendyDoor.OnInteract -= this.HandleBendyDoorOnInteract;
		if (this.m_PlankExitTrigger != null)
		{
			this.m_PlankExitTrigger.OnEnter -= this.HandlePlankExitTriggerOnEnter;
		}
		if (this.m_PlankEventTrigger != null)
		{
			this.m_PlankEventTrigger.OnEnter -= this.HandleEventTriggerOnEnter;
		}
		if (this.m_JumpScareTrigger != null)
		{
			this.m_JumpScareTrigger.OnEnter += this.HandleJumpScareTriggerOnEnter;
		}
		if (this.m_DialogueTrigger != null)
		{
			this.m_DialogueTrigger.OnEnter += this.HandleDialogueTriggerOnEnter;
		}
		if (this.m_DestroyTrigger != null)
		{
			this.m_DestroyTrigger.OnEnter -= this.HandleDestroyTriggerOnEnter;
		}
		this.m_PlankFallClip = null;
		this.m_JumpscareClip = null;
		this.m_HenryClip10 = null;
		base.OnDisposed();
	}

	// Token: 0x04000281 RID: 641
	[Header("Scare: Falling Plank")]
	[SerializeField]
	private Transform m_Plank;

	// Token: 0x04000282 RID: 642
	[SerializeField]
	private Transform m_EndPosition;

	// Token: 0x04000283 RID: 643
	[SerializeField]
	private EventTrigger m_PlankEventTrigger;

	// Token: 0x04000284 RID: 644
	[SerializeField]
	private EventTrigger m_PlankExitTrigger;

	// Token: 0x04000285 RID: 645
	[Header("Scare: Bendy Cutout")]
	[SerializeField]
	private GameObject m_Cutout;

	// Token: 0x04000286 RID: 646
	[SerializeField]
	private EventTrigger m_JumpScareTrigger;

	// Token: 0x04000287 RID: 647
	[SerializeField]
	private EventTrigger m_DestroyTrigger;

	// Token: 0x04000288 RID: 648
	[SerializeField]
	private EventTrigger m_DialogueTrigger;

	// Token: 0x04000289 RID: 649
	[Header("Scare: Behind The Door")]
	[SerializeField]
	private Transform m_BendyDoorCutout;

	// Token: 0x0400028A RID: 650
	[SerializeField]
	private Transform m_BendyDoorCutoutEndPosition;

	// Token: 0x0400028B RID: 651
	[SerializeField]
	private CustomDoorController m_BendyDoor;

	// Token: 0x0400028C RID: 652
	private AudioClip m_PlankFallClip;

	// Token: 0x0400028D RID: 653
	private AudioClip m_JumpscareClip;

	// Token: 0x0400028E RID: 654
	private AudioClip m_HenryClip10;
}
