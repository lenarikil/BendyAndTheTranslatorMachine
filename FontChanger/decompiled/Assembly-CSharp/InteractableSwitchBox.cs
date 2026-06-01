using System;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020001A2 RID: 418
public class InteractableSwitchBox : TMGMonoBehaviour
{
	// Token: 0x14000095 RID: 149
	// (add) Token: 0x06001236 RID: 4662 RVA: 0x00066074 File Offset: 0x00064274
	// (remove) Token: 0x06001237 RID: 4663 RVA: 0x000660AC File Offset: 0x000642AC
	public event EventHandler OnComplete;

	// Token: 0x06001238 RID: 4664 RVA: 0x000660E1 File Offset: 0x000642E1
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Door.SetActive(false);
		this.m_Switch.SetActive(false);
		this.m_doorSound = base.GetComponentInChildren<S13AudioSource>();
	}

	// Token: 0x06001239 RID: 4665 RVA: 0x0006610D File Offset: 0x0006430D
	public void ActivateDoor()
	{
		if (!this.m_IsDoorOpen)
		{
			this.m_Door.OnInteracted += this.HandleDoorOnInteracted;
			this.m_Door.SetActive(true);
			return;
		}
		this.ActivateSwitch();
	}

	// Token: 0x0600123A RID: 4666 RVA: 0x00066144 File Offset: 0x00064344
	private void HandleDoorOnInteracted(object sender, EventArgs e)
	{
		this.m_Door.OnInteracted -= this.HandleDoorOnInteracted;
		this.m_Door.SetActive(false);
		this.m_IsDoorOpen = true;
		this.m_doorSound.Play();
		this.m_Door.transform.DOLocalRotate(new Vector3(0f, 0f, 180f), 0.5f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad).OnComplete(new TweenCallback(this.ActivateSwitch));
	}

	// Token: 0x0600123B RID: 4667 RVA: 0x000661C8 File Offset: 0x000643C8
	public void ActivateSwitch()
	{
		this.m_Switch.OnInteracted += this.HandleSwitchOnInteracted;
		this.m_Switch.SetActive(true);
	}

	// Token: 0x0600123C RID: 4668 RVA: 0x000661F0 File Offset: 0x000643F0
	private void HandleSwitchOnInteracted(object sender, EventArgs e)
	{
		this.m_Switch.OnInteracted -= this.HandleSwitchOnInteracted;
		this.m_Switch.SetActive(false);
		this.m_Switch.transform.DOLocalRotate(new Vector3(0f, 20f, 0f), 0.1f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).OnComplete(new TweenCallback(this.SendOnComplete));
	}

	// Token: 0x0600123D RID: 4669 RVA: 0x00066264 File Offset: 0x00064464
	public void ForceDoorOpen()
	{
		this.m_Door.OnInteracted -= this.HandleDoorOnInteracted;
		this.m_Door.transform.localEulerAngles = new Vector3(0f, 0f, 180f);
		this.m_IsDoorOpen = true;
	}

	// Token: 0x0600123E RID: 4670 RVA: 0x000662B3 File Offset: 0x000644B3
	public void ForceSwitchOn()
	{
		this.m_Switch.OnInteracted -= this.HandleSwitchOnInteracted;
		this.m_Switch.transform.localEulerAngles = new Vector3(0f, 10f, 0f);
	}

	// Token: 0x0600123F RID: 4671 RVA: 0x000662F0 File Offset: 0x000644F0
	private void SendOnComplete()
	{
		this.m_Light.TurnOff();
		this.OnComplete.Send(this);
	}

	// Token: 0x06001240 RID: 4672 RVA: 0x00066309 File Offset: 0x00064509
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04001194 RID: 4500
	[SerializeField]
	private Interactable m_Door;

	// Token: 0x04001195 RID: 4501
	[SerializeField]
	private Interactable m_Switch;

	// Token: 0x04001196 RID: 4502
	[SerializeField]
	private LightFlicker m_Light;

	// Token: 0x04001197 RID: 4503
	private S13AudioSource m_doorSound;

	// Token: 0x04001198 RID: 4504
	private bool m_IsDoorOpen;
}
