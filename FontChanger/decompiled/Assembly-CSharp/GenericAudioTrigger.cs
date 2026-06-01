using System;
using UnityEngine;

// Token: 0x02000042 RID: 66
[RequireComponent(typeof(Collider), typeof(AudioSource))]
public class GenericAudioTrigger : MonoBehaviour
{
	// Token: 0x0600028E RID: 654 RVA: 0x0000EC70 File Offset: 0x0000CE70
	private void Awake()
	{
		this.audioSources = base.GetComponents<AudioSource>();
		if (this.audioSources.Equals(null))
		{
			Debug.LogError("The GenericAudioTrigger Can't find any AudioSources.", base.gameObject);
		}
		Collider component = base.GetComponent<Collider>();
		if (component.Equals(null))
		{
			Debug.LogError("The GenericAudioTrigger Can't find any AudioSources.", base.gameObject);
		}
		component.isTrigger = true;
	}

	// Token: 0x0600028F RID: 655 RVA: 0x0000ECCC File Offset: 0x0000CECC
	private void OnTriggerEnter(Collider other)
	{
		if (!this.MatchConditions(other.gameObject))
		{
			return;
		}
		this.PlayAudio();
	}

	// Token: 0x06000290 RID: 656 RVA: 0x0000ECE3 File Offset: 0x0000CEE3
	private void OnTriggerExit(Collider other)
	{
		if (!this.MatchConditions(other.gameObject))
		{
			return;
		}
		this.StopAudio();
	}

	// Token: 0x06000291 RID: 657 RVA: 0x0000ECFC File Offset: 0x0000CEFC
	private bool MatchConditions(GameObject obj)
	{
		return (this.triggerObjectTag != "" && obj.CompareTag(this.triggerObjectTag)) || (this.triggerObjectName != "" && this.triggerObjectName == obj.name) || obj.layer == LayerMask.NameToLayer(this.triggerObjectLayerName);
	}

	// Token: 0x06000292 RID: 658 RVA: 0x0000ED68 File Offset: 0x0000CF68
	private void PlayAudio()
	{
		if (this.triggered && this.triggerOnce)
		{
			return;
		}
		foreach (AudioSource audioSource in this.audioSources)
		{
			if (audioSource != null)
			{
				audioSource.Play();
			}
		}
		this.triggered = true;
	}

	// Token: 0x06000293 RID: 659 RVA: 0x0000EDB8 File Offset: 0x0000CFB8
	private void StopAudio()
	{
		if (!this.triggered)
		{
			return;
		}
		foreach (AudioSource audioSource in this.audioSources)
		{
			if (audioSource != null)
			{
				audioSource.Stop();
			}
		}
		this.triggered = false;
	}

	// Token: 0x040001DB RID: 475
	public string triggerObjectTag = "";

	// Token: 0x040001DC RID: 476
	public string triggerObjectName = "";

	// Token: 0x040001DD RID: 477
	public string triggerObjectLayerName = "Audio";

	// Token: 0x040001DE RID: 478
	public bool triggerOnce;

	// Token: 0x040001DF RID: 479
	private AudioSource[] audioSources;

	// Token: 0x040001E0 RID: 480
	private bool triggered;
}
