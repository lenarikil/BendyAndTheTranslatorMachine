using System;
using System.Collections.Generic;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x02000196 RID: 406
public class BaseDoorController : TMGMonoBehaviour
{
	// Token: 0x14000085 RID: 133
	// (add) Token: 0x06001177 RID: 4471 RVA: 0x000633F4 File Offset: 0x000615F4
	// (remove) Token: 0x06001178 RID: 4472 RVA: 0x0006342C File Offset: 0x0006162C
	public event EventHandler OnOpen;

	// Token: 0x14000086 RID: 134
	// (add) Token: 0x06001179 RID: 4473 RVA: 0x00063464 File Offset: 0x00061664
	// (remove) Token: 0x0600117A RID: 4474 RVA: 0x0006349C File Offset: 0x0006169C
	public event EventHandler OnClose;

	// Token: 0x14000087 RID: 135
	// (add) Token: 0x0600117B RID: 4475 RVA: 0x000634D4 File Offset: 0x000616D4
	// (remove) Token: 0x0600117C RID: 4476 RVA: 0x0006350C File Offset: 0x0006170C
	public event EventHandler OnInteracted;

	// Token: 0x1700014B RID: 331
	// (get) Token: 0x0600117D RID: 4477 RVA: 0x00063541 File Offset: 0x00061741
	// (set) Token: 0x0600117E RID: 4478 RVA: 0x00063549 File Offset: 0x00061749
	public bool IsSilent { get; private set; }

	// Token: 0x1700014C RID: 332
	// (get) Token: 0x0600117F RID: 4479 RVA: 0x00063552 File Offset: 0x00061752
	// (set) Token: 0x06001180 RID: 4480 RVA: 0x0006355A File Offset: 0x0006175A
	public bool IsLocked { get; private set; }

	// Token: 0x1700014D RID: 333
	// (get) Token: 0x06001181 RID: 4481 RVA: 0x00063563 File Offset: 0x00061763
	// (set) Token: 0x06001182 RID: 4482 RVA: 0x0006356B File Offset: 0x0006176B
	public bool IsOpen { get; private set; }

	// Token: 0x06001183 RID: 4483 RVA: 0x00063574 File Offset: 0x00061774
	public override void Init()
	{
		base.Init();
		this.IsLocked = !this.IsUnlockedAtStart;
		this.m_Portal = base.GetComponent<OcclusionPortal>();
	}

	// Token: 0x06001184 RID: 4484 RVA: 0x00063597 File Offset: 0x00061797
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_DoorOpenClip = GameManager.Instance.GetAudioClip("Audio/SFX/Door/SFX_Door_Generic_Open_01");
		this.m_DoorCloseClip = GameManager.Instance.GetAudioClip("Audio/SFX/Door/SFX_Door_Generic_Close_01");
		this.AddListeners();
	}

	// Token: 0x06001185 RID: 4485 RVA: 0x000635D0 File Offset: 0x000617D0
	private void InternalOpen(float speed, Ease ease, float rotation)
	{
		if (!this.IsSilent && !this.IsOpen)
		{
			GameManager.Instance.AudioManager.PlayAtPosition(this.m_DoorOpenClip, base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		}
		this.IsOpen = true;
		if (this.m_Portal)
		{
			this.m_Portal.open = true;
		}
		this.AnimateDoor(new Vector3(0f, rotation, 0f), 1f, Ease.OutQuad).OnComplete(new TweenCallback(this.SendOpenOnComplete));
	}

	// Token: 0x06001186 RID: 4486 RVA: 0x00063660 File Offset: 0x00061860
	public void ForceOpen(float rotation)
	{
		if (this.m_Portal)
		{
			this.m_Portal.open = true;
		}
		this.m_Door.localEulerAngles = new Vector3(0f, rotation, 0f);
		this.IsOpen = true;
		this.IsSilent = true;
	}

	// Token: 0x06001187 RID: 4487 RVA: 0x000636AF File Offset: 0x000618AF
	public void Open(float speed, Ease ease, float rotation)
	{
		if (this.CheckLocked())
		{
			return;
		}
		if (this.m_Portal)
		{
			this.m_Portal.open = true;
		}
		this.InternalOpen(speed, ease, rotation);
	}

	// Token: 0x06001188 RID: 4488 RVA: 0x000636DC File Offset: 0x000618DC
	public void ForceClose()
	{
		this.m_Door.localEulerAngles = Vector3.zero;
		if (this.m_Portal)
		{
			this.m_Portal.open = false;
		}
		this.IsOpen = false;
		this.IsSilent = false;
	}

	// Token: 0x06001189 RID: 4489 RVA: 0x00063715 File Offset: 0x00061915
	public void Close()
	{
		this.Close(1f, Ease.InQuad);
	}

	// Token: 0x0600118A RID: 4490 RVA: 0x00063724 File Offset: 0x00061924
	public void Close(float speed, Ease ease)
	{
		if (!this.IsSilent && this.IsOpen)
		{
			GameManager.Instance.AudioManager.PlayAtPosition(this.m_DoorCloseClip, base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		}
		this.IsOpen = false;
		this.AnimateDoor(Vector3.zero, speed, ease).OnComplete(new TweenCallback(this.SendCloseOnComplete));
	}

	// Token: 0x0600118B RID: 4491 RVA: 0x0006378C File Offset: 0x0006198C
	private Tweener AnimateDoor(Vector3 rotation, float speed, Ease ease)
	{
		this.m_Door.DOKill(false);
		return this.m_Door.DOLocalRotate(rotation, speed, RotateMode.Fast).SetEase(ease);
	}

	// Token: 0x0600118C RID: 4492 RVA: 0x000637B0 File Offset: 0x000619B0
	private AudioObject PlayLockedAudio()
	{
		if (this.m_LockAudioClips.Count <= 0 || this.IsOpen)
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

	// Token: 0x0600118D RID: 4493 RVA: 0x00063838 File Offset: 0x00061A38
	private void HandleDoorBackOnInteracted(object sender, EventArgs e)
	{
		if (this.CheckLocked())
		{
			return;
		}
		this.OnInteracted.Send(this);
		this.Lock();
		this.InternalOpen(1f, Ease.OutQuad, 145f);
	}

	// Token: 0x0600118E RID: 4494 RVA: 0x00063866 File Offset: 0x00061A66
	private void HandleDoorFrontOnInteracted(object sender, EventArgs e)
	{
		if (this.CheckLocked())
		{
			return;
		}
		this.OnInteracted.Send(this);
		this.Lock();
		this.InternalOpen(1f, Ease.OutQuad, -145f);
	}

	// Token: 0x0600118F RID: 4495 RVA: 0x00063894 File Offset: 0x00061A94
	public bool CheckLocked()
	{
		if (this.IsLocked)
		{
			if (this.m_LockAudioObject == null)
			{
				this.m_LockAudioObject = this.PlayLockedAudio();
				if (this.m_LockAudioObject != null)
				{
					this.m_LockAudioObject.OnComplete += this.HandleLockAudioOnComplete;
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x06001190 RID: 4496 RVA: 0x000638EB File Offset: 0x00061AEB
	public void Lock()
	{
		this.IsLocked = true;
	}

	// Token: 0x06001191 RID: 4497 RVA: 0x000638F4 File Offset: 0x00061AF4
	public void Unlock()
	{
		this.IsLocked = false;
	}

	// Token: 0x06001192 RID: 4498 RVA: 0x000638FD File Offset: 0x00061AFD
	public void UnlockAndActivate()
	{
		this.Unlock();
	}

	// Token: 0x06001193 RID: 4499 RVA: 0x00063905 File Offset: 0x00061B05
	private void HandleLockAudioOnComplete(object sender, EventArgs e)
	{
		this.m_LockAudioObject.OnComplete -= this.HandleLockAudioOnComplete;
		this.m_LockAudioObject.Clear();
		this.m_LockAudioObject = null;
	}

	// Token: 0x06001194 RID: 4500 RVA: 0x00063930 File Offset: 0x00061B30
	private void AddListeners()
	{
		this.m_DoorFront.OnInteracted += this.HandleDoorFrontOnInteracted;
		this.m_DoorFront.SetActive(true);
		this.m_DoorBack.OnInteracted += this.HandleDoorBackOnInteracted;
		this.m_DoorBack.SetActive(true);
	}

	// Token: 0x06001195 RID: 4501 RVA: 0x00063984 File Offset: 0x00061B84
	private void RemoveListeners()
	{
		this.m_DoorBack.OnInteracted -= this.HandleDoorBackOnInteracted;
		this.m_DoorBack.SetActive(false);
		this.m_DoorFront.OnInteracted -= this.HandleDoorFrontOnInteracted;
		this.m_DoorFront.SetActive(false);
	}

	// Token: 0x06001196 RID: 4502 RVA: 0x000639D7 File Offset: 0x00061BD7
	private void SendCloseOnComplete()
	{
		if (this.m_Portal)
		{
			this.m_Portal.open = true;
		}
		this.OnClose.Send(this);
	}

	// Token: 0x06001197 RID: 4503 RVA: 0x000639FE File Offset: 0x00061BFE
	private void SendOpenOnComplete()
	{
		this.OnOpen.Send(this);
	}

	// Token: 0x06001198 RID: 4504 RVA: 0x00063A0C File Offset: 0x00061C0C
	protected override void OnDisposed()
	{
		this.RemoveListeners();
		this.m_Door.DOKill(false);
		this.OnClose = null;
		this.OnOpen = null;
		this.OnInteracted = null;
		this.m_Portal = null;
		this.m_DoorOpenClip = null;
		this.m_DoorCloseClip = null;
		this.m_LockAudioObject = null;
		base.OnDisposed();
	}

	// Token: 0x0400112C RID: 4396
	[Header("Transforms")]
	[SerializeField]
	private Transform m_Door;

	// Token: 0x0400112D RID: 4397
	[Header("Interactables")]
	[SerializeField]
	private Interactable m_DoorFront;

	// Token: 0x0400112E RID: 4398
	[SerializeField]
	private Interactable m_DoorBack;

	// Token: 0x0400112F RID: 4399
	[Header("Audio")]
	[SerializeField]
	private List<AudioClip> m_LockAudioClips;

	// Token: 0x04001130 RID: 4400
	[Header("Door Options")]
	[SerializeField]
	public bool IsUnlockedAtStart = true;

	// Token: 0x04001131 RID: 4401
	private OcclusionPortal m_Portal;

	// Token: 0x04001132 RID: 4402
	private AudioClip m_DoorOpenClip;

	// Token: 0x04001133 RID: 4403
	private AudioClip m_DoorCloseClip;

	// Token: 0x04001134 RID: 4404
	private AudioObject m_LockAudioObject;
}
