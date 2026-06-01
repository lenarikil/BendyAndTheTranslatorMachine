using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x020001A3 RID: 419
public class InteractableTrunk : Interactable
{
	// Token: 0x06001242 RID: 4674 RVA: 0x00066319 File Offset: 0x00064519
	public override void Init()
	{
		base.Init();
		base.SetActive(this.m_Active);
	}

	// Token: 0x06001243 RID: 4675 RVA: 0x00066330 File Offset: 0x00064530
	public override void OnInteract()
	{
		base.OnInteract();
		base.SetActive(false);
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_AudioClip, base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_Lid.DOLocalRotate(new Vector3(0f, 0f, -105f), 1f, RotateMode.LocalAxisAdd).SetEase(Ease.OutBack);
		this.m_TriggerCollider.enabled = false;
	}

	// Token: 0x06001244 RID: 4676 RVA: 0x000663A8 File Offset: 0x000645A8
	public void ForceOpen()
	{
		base.SetActive(false);
		this.m_Lid.localEulerAngles = new Vector3(0f, 0f, -105f);
		this.m_TriggerCollider.enabled = false;
	}

	// Token: 0x06001245 RID: 4677 RVA: 0x000663DC File Offset: 0x000645DC
	protected override void OnDisposed()
	{
		this.m_Lid.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x04001199 RID: 4505
	[Header("Trunk Options")]
	[SerializeField]
	private Transform m_Lid;

	// Token: 0x0400119A RID: 4506
	[SerializeField]
	private Collider m_TriggerCollider;

	// Token: 0x0400119B RID: 4507
	[SerializeField]
	private AudioClip m_AudioClip;
}
