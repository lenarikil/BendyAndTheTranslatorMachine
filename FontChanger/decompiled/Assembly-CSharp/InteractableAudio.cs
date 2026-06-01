using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200019C RID: 412
public class InteractableAudio : Interactable
{
	// Token: 0x06001209 RID: 4617 RVA: 0x000659C3 File Offset: 0x00063BC3
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_CanInteract = true;
	}

	// Token: 0x0600120A RID: 4618 RVA: 0x000659D4 File Offset: 0x00063BD4
	public override void OnInteract()
	{
		if (!this.m_CanInteract)
		{
			return;
		}
		this.m_CanInteract = false;
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_AudioClip, this.m_AudioLocation.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		base.StartCoroutine(this.HandleAudioClipOnComplete(this.m_AudioClip.length));
	}

	// Token: 0x0600120B RID: 4619 RVA: 0x00065A2E File Offset: 0x00063C2E
	private IEnumerator HandleAudioClipOnComplete(float delay)
	{
		yield return new WaitForSeconds(delay);
		this.m_CanInteract = true;
		yield break;
	}

	// Token: 0x0600120C RID: 4620 RVA: 0x00065A44 File Offset: 0x00063C44
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400117E RID: 4478
	[Header("Audio Player Options")]
	[SerializeField]
	private Transform m_AudioLocation;

	// Token: 0x0400117F RID: 4479
	[SerializeField]
	private AudioClip m_AudioClip;

	// Token: 0x04001180 RID: 4480
	private bool m_CanInteract;
}
