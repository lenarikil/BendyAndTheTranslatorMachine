using System;
using System.Collections.Generic;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x0200023B RID: 571
	public class S13ParticleTrigger : MonoBehaviour
	{
		// Token: 0x0600180E RID: 6158 RVA: 0x0007EB4F File Offset: 0x0007CD4F
		private void Start()
		{
			this.m_Particles = base.GetComponent<ParticleSystem>();
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x0007EB5D File Offset: 0x0007CD5D
		private void OnParticleTrigger()
		{
			if (!this.m_Particles || !this.m_AudioSource)
			{
				return;
			}
			if (this.m_Particles.GetTriggerParticles(ParticleSystemTriggerEventType.Enter, this.enter) > 0)
			{
				this.m_AudioSource.Play();
			}
		}

		// Token: 0x040015C3 RID: 5571
		[SerializeField]
		private S13AudioSource m_AudioSource;

		// Token: 0x040015C4 RID: 5572
		private ParticleSystem m_Particles;

		// Token: 0x040015C5 RID: 5573
		private List<ParticleSystem.Particle> enter = new List<ParticleSystem.Particle>();
	}
}
