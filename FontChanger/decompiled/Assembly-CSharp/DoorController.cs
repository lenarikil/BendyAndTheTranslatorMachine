using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000198 RID: 408
public class DoorController : Interactable
{
	// Token: 0x1400008B RID: 139
	// (add) Token: 0x060011B8 RID: 4536 RVA: 0x00063EE4 File Offset: 0x000620E4
	// (remove) Token: 0x060011B9 RID: 4537 RVA: 0x00063F1C File Offset: 0x0006211C
	public event EventHandler OnOpened;

	// Token: 0x1400008C RID: 140
	// (add) Token: 0x060011BA RID: 4538 RVA: 0x00063F54 File Offset: 0x00062154
	// (remove) Token: 0x060011BB RID: 4539 RVA: 0x00063F8C File Offset: 0x0006218C
	public event EventHandler OnClosed;

	// Token: 0x17000150 RID: 336
	// (get) Token: 0x060011BC RID: 4540 RVA: 0x00063FC1 File Offset: 0x000621C1
	// (set) Token: 0x060011BD RID: 4541 RVA: 0x00063FC9 File Offset: 0x000621C9
	public bool IsSilent { get; private set; }

	// Token: 0x17000151 RID: 337
	// (get) Token: 0x060011BE RID: 4542 RVA: 0x00063FD2 File Offset: 0x000621D2
	// (set) Token: 0x060011BF RID: 4543 RVA: 0x00063FDA File Offset: 0x000621DA
	public bool IsLocked { get; private set; }

	// Token: 0x17000152 RID: 338
	// (get) Token: 0x060011C0 RID: 4544 RVA: 0x00063FE3 File Offset: 0x000621E3
	// (set) Token: 0x060011C1 RID: 4545 RVA: 0x00063FEB File Offset: 0x000621EB
	public bool IsOpen { get; private set; }

	// Token: 0x060011C2 RID: 4546 RVA: 0x00063FF4 File Offset: 0x000621F4
	public override void Init()
	{
		base.Init();
		this.IsLocked = this.m_IsLocked;
	}

	// Token: 0x060011C3 RID: 4547 RVA: 0x00064008 File Offset: 0x00062208
	public override void OnInteract()
	{
		if (!this.IsOpen)
		{
			this.Open();
		}
	}

	// Token: 0x060011C4 RID: 4548 RVA: 0x00064018 File Offset: 0x00062218
	public void Lock()
	{
		this.IsLocked = true;
	}

	// Token: 0x060011C5 RID: 4549 RVA: 0x00064021 File Offset: 0x00062221
	public void Unlock()
	{
		this.IsLocked = false;
	}

	// Token: 0x060011C6 RID: 4550 RVA: 0x0006402A File Offset: 0x0006222A
	public void Open()
	{
		this.Open(1f, Ease.OutQuad, null, 145f);
	}

	// Token: 0x060011C7 RID: 4551 RVA: 0x0006403E File Offset: 0x0006223E
	public void Open(float speed)
	{
		this.Open(speed, Ease.OutQuad, null, 145f);
	}

	// Token: 0x060011C8 RID: 4552 RVA: 0x0006404E File Offset: 0x0006224E
	public void Open(float speed, float rotation)
	{
		this.Open(speed, Ease.OutQuad, null, rotation);
	}

	// Token: 0x060011C9 RID: 4553 RVA: 0x0006405C File Offset: 0x0006225C
	public void Open(float speed, Ease ease, Action onComplete, float rotation = 145f)
	{
		if (this.IsLocked)
		{
			if (this.m_LockAudioObject == null)
			{
				this.m_LockAudioObject = this.PlayLockedAudio();
				this.m_LockAudioObject.OnComplete += this.HandleLockAudioOnComplete;
				return;
			}
		}
		else
		{
			if (!this.IsSilent)
			{
				GameManager.Instance.AudioManager.PlayAtPosition("Audio/SFX/Door/SFX_Door_Generic_Open_01", base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
			}
			this.IsOpen = true;
			rotation *= (float)(this.m_IsPush ? (-1) : 1);
			this.AnimateDoor(new Vector3(0f, rotation, 0f), speed, ease, onComplete);
			this.OnOpened.Send(this);
		}
	}

	// Token: 0x060011CA RID: 4554 RVA: 0x00064111 File Offset: 0x00062311
	private void HandleLockAudioOnComplete(object sender, EventArgs e)
	{
		this.m_LockAudioObject.OnComplete -= this.HandleLockAudioOnComplete;
		this.m_LockAudioObject.Clear();
		this.m_LockAudioObject = null;
	}

	// Token: 0x060011CB RID: 4555 RVA: 0x0006413C File Offset: 0x0006233C
	public void Close()
	{
		this.Close(1f, Ease.InQuad, null);
	}

	// Token: 0x060011CC RID: 4556 RVA: 0x0006414B File Offset: 0x0006234B
	public void Close(float speed)
	{
		this.Close(speed, Ease.InQuad, null);
	}

	// Token: 0x060011CD RID: 4557 RVA: 0x00064158 File Offset: 0x00062358
	public void Close(float speed, Ease ease, Action onComplete)
	{
		if (!this.IsSilent)
		{
			GameManager.Instance.AudioManager.PlayAtPosition("Audio/SFX/Door/SFX_Door_Generic_Close_01", base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		}
		this.IsOpen = false;
		this.AnimateDoor(Vector3.zero, speed, ease, onComplete);
		this.OnClosed.Send(this);
	}

	// Token: 0x060011CE RID: 4558 RVA: 0x000641B2 File Offset: 0x000623B2
	public void SetSilent(bool isSilent)
	{
		this.IsSilent = isSilent;
	}

	// Token: 0x060011CF RID: 4559 RVA: 0x000641BC File Offset: 0x000623BC
	private void AnimateDoor(Vector3 rotation, float speed, Ease ease, Action onComplete)
	{
		this.m_DoorCollider.enabled = false;
		this.m_DoorHinge.DOKill(false);
		this.m_DoorHinge.DOLocalRotate(rotation, speed, RotateMode.Fast).SetEase(ease).OnComplete(delegate
		{
			this.m_DoorCollider.enabled = true;
			if (onComplete != null)
			{
				onComplete();
			}
		});
	}

	// Token: 0x060011D0 RID: 4560 RVA: 0x00064220 File Offset: 0x00062420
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

	// Token: 0x060011D1 RID: 4561 RVA: 0x000642A0 File Offset: 0x000624A0
	protected override void OnDisposed()
	{
		this.m_DoorHinge.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x04001148 RID: 4424
	[Header("Transforms")]
	[SerializeField]
	private Transform m_DoorHinge;

	// Token: 0x04001149 RID: 4425
	[Header("Collider")]
	[SerializeField]
	private Collider m_DoorCollider;

	// Token: 0x0400114A RID: 4426
	[Header("Options")]
	[SerializeField]
	private bool m_IsPush;

	// Token: 0x0400114B RID: 4427
	[SerializeField]
	private bool m_IsLocked;

	// Token: 0x0400114C RID: 4428
	[SerializeField]
	private List<AudioClip> m_LockAudioClips;

	// Token: 0x0400114D RID: 4429
	private AudioObject m_LockAudioObject;
}
