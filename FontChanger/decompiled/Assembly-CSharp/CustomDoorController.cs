using System;
using System.Collections.Generic;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x02000197 RID: 407
public class CustomDoorController : TMGMonoBehaviour
{
	// Token: 0x14000088 RID: 136
	// (add) Token: 0x0600119A RID: 4506 RVA: 0x00063A74 File Offset: 0x00061C74
	// (remove) Token: 0x0600119B RID: 4507 RVA: 0x00063AAC File Offset: 0x00061CAC
	public event EventHandler OnInteract;

	// Token: 0x14000089 RID: 137
	// (add) Token: 0x0600119C RID: 4508 RVA: 0x00063AE4 File Offset: 0x00061CE4
	// (remove) Token: 0x0600119D RID: 4509 RVA: 0x00063B1C File Offset: 0x00061D1C
	public event EventHandler OnOpened;

	// Token: 0x1400008A RID: 138
	// (add) Token: 0x0600119E RID: 4510 RVA: 0x00063B54 File Offset: 0x00061D54
	// (remove) Token: 0x0600119F RID: 4511 RVA: 0x00063B8C File Offset: 0x00061D8C
	public event EventHandler OnClosed;

	// Token: 0x1700014E RID: 334
	// (get) Token: 0x060011A0 RID: 4512 RVA: 0x00063BC1 File Offset: 0x00061DC1
	// (set) Token: 0x060011A1 RID: 4513 RVA: 0x00063BC9 File Offset: 0x00061DC9
	public bool IsLocked { get; private set; }

	// Token: 0x1700014F RID: 335
	// (get) Token: 0x060011A2 RID: 4514 RVA: 0x00063BD2 File Offset: 0x00061DD2
	// (set) Token: 0x060011A3 RID: 4515 RVA: 0x00063BDA File Offset: 0x00061DDA
	public bool IsOpen { get; private set; }

	// Token: 0x060011A4 RID: 4516 RVA: 0x00063BE3 File Offset: 0x00061DE3
	public override void Init()
	{
		base.Init();
		this.IsLocked = this.m_IsLocked;
	}

	// Token: 0x060011A5 RID: 4517 RVA: 0x00063BF7 File Offset: 0x00061DF7
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		if (this.m_DoorInteractable != null)
		{
			this.m_DoorInteractable.OnInteracted += this.HandleDoorOnInteracted;
		}
	}

	// Token: 0x060011A6 RID: 4518 RVA: 0x00063C24 File Offset: 0x00061E24
	private void HandleDoorOnInteracted(object sender, EventArgs e)
	{
		this.Open();
	}

	// Token: 0x060011A7 RID: 4519 RVA: 0x00063C2C File Offset: 0x00061E2C
	public void Lock()
	{
		this.IsLocked = true;
	}

	// Token: 0x060011A8 RID: 4520 RVA: 0x00063C35 File Offset: 0x00061E35
	public void Unlock()
	{
		this.IsLocked = false;
	}

	// Token: 0x060011A9 RID: 4521 RVA: 0x00063C3E File Offset: 0x00061E3E
	public void Open()
	{
		this.Open(this.DoorSpeed, Ease.OutQuad, 145f);
	}

	// Token: 0x060011AA RID: 4522 RVA: 0x00063C52 File Offset: 0x00061E52
	public void Open(float speed)
	{
		this.Open(speed, Ease.OutQuad, 145f);
	}

	// Token: 0x060011AB RID: 4523 RVA: 0x00063C61 File Offset: 0x00061E61
	public void Open(float speed, float rotation)
	{
		this.Open(speed, Ease.OutQuad, rotation);
	}

	// Token: 0x060011AC RID: 4524 RVA: 0x00063C6C File Offset: 0x00061E6C
	public void Open(float speed, Ease ease, float rotation = 145f)
	{
		if (this.IsLocked)
		{
			if (this.m_LockAudioObject == null)
			{
				this.m_LockAudioObject = this.PlayLockedAudio();
				if (this.m_LockAudioObject != null)
				{
					this.m_LockAudioObject.OnComplete += this.HandleLockAudioOnComplete;
					return;
				}
			}
		}
		else
		{
			if (!this.m_IsSilent)
			{
				GameManager.Instance.AudioManager.PlayAtPosition("Audio/SFX/Door/SFX_Door_Generic_Open_01", base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
			}
			this.IsOpen = true;
			this.OnInteract.Send(this);
			this.AnimateDoor(this.m_OpenRotation, speed, ease);
		}
	}

	// Token: 0x060011AD RID: 4525 RVA: 0x00063D0E File Offset: 0x00061F0E
	private void HandleLockAudioOnComplete(object sender, EventArgs e)
	{
		this.m_LockAudioObject.OnComplete -= this.HandleLockAudioOnComplete;
		this.m_LockAudioObject.Clear();
		this.m_LockAudioObject = null;
	}

	// Token: 0x060011AE RID: 4526 RVA: 0x00063D39 File Offset: 0x00061F39
	public void ForceClose()
	{
		this.IsOpen = false;
		this.m_DoorHinge.localEulerAngles = Vector3.zero;
	}

	// Token: 0x060011AF RID: 4527 RVA: 0x00063D52 File Offset: 0x00061F52
	public void Close()
	{
		this.Close(1f, Ease.InQuad);
	}

	// Token: 0x060011B0 RID: 4528 RVA: 0x00063D60 File Offset: 0x00061F60
	public void Close(float speed)
	{
		this.Close(speed, Ease.InQuad);
	}

	// Token: 0x060011B1 RID: 4529 RVA: 0x00063D6A File Offset: 0x00061F6A
	public void Close(float speed, Ease ease)
	{
		GameManager.Instance.AudioManager.PlayAtPosition("Audio/SFX/Door/SFX_Door_Generic_Close_01", base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.IsOpen = false;
		this.AnimateDoor(Vector3.zero, speed, ease);
	}

	// Token: 0x060011B2 RID: 4530 RVA: 0x00063DA4 File Offset: 0x00061FA4
	private void AnimateDoor(Vector3 rotation, float speed, Ease ease)
	{
		this.m_DoorHinge.DOKill(false);
		this.m_DoorHinge.DOLocalRotate(rotation, speed, RotateMode.Fast).SetEase(ease).OnComplete(new TweenCallback(this.AnimateDoorOnComplete));
	}

	// Token: 0x060011B3 RID: 4531 RVA: 0x00063DD9 File Offset: 0x00061FD9
	private void AnimateDoorOnComplete()
	{
		if (this.m_IsSingleInteraction)
		{
			this.IsLocked = true;
		}
		if (this.IsOpen)
		{
			this.OnOpened.Send(this);
			return;
		}
		this.OnClosed.Send(this);
	}

	// Token: 0x060011B4 RID: 4532 RVA: 0x00063E0C File Offset: 0x0006200C
	private AudioObject PlayLockedAudio()
	{
		if (this.m_LockAudioClips.Count <= 0)
		{
			return null;
		}
		int num = Random.Range(0, this.m_LockAudioClips.Count);
		AudioClip audioClip = this.m_LockAudioClips[num];
		AudioObject audioObject = GameManager.Instance.AudioManager.PlayAtPosition(audioClip, base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_LockAudioClips[num] = this.m_LockAudioClips[0];
		this.m_LockAudioClips[0] = audioClip;
		return audioObject;
	}

	// Token: 0x060011B5 RID: 4533 RVA: 0x00063E8C File Offset: 0x0006208C
	public void SetSilent(bool active)
	{
		this.m_IsSilent = active;
	}

	// Token: 0x060011B6 RID: 4534 RVA: 0x00063E95 File Offset: 0x00062095
	protected override void OnDisposed()
	{
		if (this.m_DoorInteractable != null)
		{
			this.m_DoorInteractable.OnInteracted -= this.HandleDoorOnInteracted;
		}
		this.m_DoorHinge.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x0400113B RID: 4411
	[Header("Interactable")]
	[SerializeField]
	private Interactable m_DoorInteractable;

	// Token: 0x0400113C RID: 4412
	[Header("Transforms")]
	[SerializeField]
	private Transform m_DoorHinge;

	// Token: 0x0400113D RID: 4413
	[Header("Options")]
	[SerializeField]
	private bool m_IsLocked;

	// Token: 0x0400113E RID: 4414
	[SerializeField]
	private bool m_IsSingleInteraction;

	// Token: 0x0400113F RID: 4415
	[SerializeField]
	private Vector3 m_OpenRotation;

	// Token: 0x04001140 RID: 4416
	[SerializeField]
	private List<AudioClip> m_LockAudioClips;

	// Token: 0x04001141 RID: 4417
	private AudioObject m_LockAudioObject;

	// Token: 0x04001142 RID: 4418
	private bool m_IsSilent;

	// Token: 0x04001145 RID: 4421
	public float DoorSpeed = 1f;
}
