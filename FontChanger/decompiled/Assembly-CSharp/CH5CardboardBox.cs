using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x02000101 RID: 257
public class CH5CardboardBox : TMGMonoBehaviour
{
	// Token: 0x1400003D RID: 61
	// (add) Token: 0x06000C1C RID: 3100 RVA: 0x0004D04C File Offset: 0x0004B24C
	// (remove) Token: 0x06000C1D RID: 3101 RVA: 0x0004D084 File Offset: 0x0004B284
	public event EventHandler OnInteracted;

	// Token: 0x06000C1E RID: 3102 RVA: 0x0004D0B9 File Offset: 0x0004B2B9
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_BoxOpenClip = GameManager.Instance.GetAudioClip("Audio/SFX/sfx_boxopen");
		if (this.m_IsActive)
		{
			this.Activate();
		}
	}

	// Token: 0x06000C1F RID: 3103 RVA: 0x0004D0E4 File Offset: 0x0004B2E4
	public void Activate()
	{
		this.m_Interactable.OnInteracted += this.HandleInteractableOnInteracted;
		this.m_Interactable.SetActive(true);
	}

	// Token: 0x06000C20 RID: 3104 RVA: 0x0004D10C File Offset: 0x0004B30C
	private void HandleInteractableOnInteracted(object sender, EventArgs e)
	{
		this.m_Interactable.OnInteracted -= this.HandleInteractableOnInteracted;
		this.m_Interactable.Dispose();
		this.OnInteracted.Send(this);
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_BoxOpenClip, base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_LidLeft.DOLocalRotate(new Vector3(-125f, 0f, 0f), 0.5f, RotateMode.Fast).SetEase(Ease.InOutQuad);
		this.m_LidRight.DOLocalRotate(new Vector3(125f, 0f, 0f), 0.5f, RotateMode.Fast).SetEase(Ease.InOutQuad);
	}

	// Token: 0x06000C21 RID: 3105 RVA: 0x0004D1C4 File Offset: 0x0004B3C4
	public void ForceOpen()
	{
		this.m_Interactable.Dispose();
		this.m_LidLeft.localEulerAngles = new Vector3(-125f, 0f, 0f);
		this.m_LidRight.localEulerAngles = new Vector3(125f, 0f, 0f);
	}

	// Token: 0x06000C22 RID: 3106 RVA: 0x0004D21A File Offset: 0x0004B41A
	protected override void OnDisposed()
	{
		this.OnInteracted = null;
		if (this.m_Interactable)
		{
			this.m_Interactable.OnInteracted -= this.HandleInteractableOnInteracted;
		}
		base.OnDisposed();
	}

	// Token: 0x04000ADE RID: 2782
	[SerializeField]
	private Interactable m_Interactable;

	// Token: 0x04000ADF RID: 2783
	[SerializeField]
	private Transform m_LidLeft;

	// Token: 0x04000AE0 RID: 2784
	[SerializeField]
	private Transform m_LidRight;

	// Token: 0x04000AE1 RID: 2785
	[SerializeField]
	private bool m_IsActive;

	// Token: 0x04000AE2 RID: 2786
	private AudioClip m_BoxOpenClip;
}
