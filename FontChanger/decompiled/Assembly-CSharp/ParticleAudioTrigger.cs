using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000124 RID: 292
public class ParticleAudioTrigger : MonoBehaviour
{
	// Token: 0x06000DD5 RID: 3541 RVA: 0x00052C10 File Offset: 0x00050E10
	private void OnParticleTrigger()
	{
		int triggerParticles = this.m_Particles.GetTriggerParticles(ParticleSystemTriggerEventType.Enter, this.enter);
		for (int i = 0; i < triggerParticles; i++)
		{
			this.m_AudioSource.PlayOneShot(this.m_AudioSource.clip);
		}
	}

	// Token: 0x04000BEB RID: 3051
	[SerializeField]
	private ParticleSystem m_Particles;

	// Token: 0x04000BEC RID: 3052
	[SerializeField]
	private AudioSource m_AudioSource;

	// Token: 0x04000BED RID: 3053
	private List<ParticleSystem.Particle> enter = new List<ParticleSystem.Particle>();
}
