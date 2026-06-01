using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x020001B0 RID: 432
public class ParticleManager : TMGAbstractDisposable
{
	// Token: 0x0600130F RID: 4879 RVA: 0x00069724 File Offset: 0x00067924
	public void Initialize()
	{
		this.m_Particles.Clear();
		this.m_SceneParticles = null;
		this.m_SceneParticles = Object.FindObjectsOfType<ParticleSystem>();
		for (int i = 0; i < this.m_SceneParticles.Length; i++)
		{
			ParticleSystem particleSystem = this.m_SceneParticles[i];
			this.m_Particles.Add(new ParticleManager.ParticleData
			{
				ParticleSystem = particleSystem,
				MaxParticles = particleSystem.main.maxParticles
			});
		}
		this.UpdateQuality(GameManager.Instance.PlayerSettings.currentQuality);
	}

	// Token: 0x06001310 RID: 4880 RVA: 0x000697AC File Offset: 0x000679AC
	public void UpdateQuality(int level)
	{
		for (int i = 0; i < this.m_Particles.Count; i++)
		{
			ParticleManager.ParticleData particleData = this.m_Particles[i];
			if (particleData != null && !(particleData.ParticleSystem == null))
			{
				ParticleSystem.MainModule main = particleData.ParticleSystem.main;
				ParticleSystem.SubEmittersModule subEmitters = particleData.ParticleSystem.subEmitters;
				ParticleSystem.CollisionModule collision = particleData.ParticleSystem.collision;
				if (level > 2)
				{
					subEmitters.enabled = true;
					collision.enabled = true;
					main.maxParticles = particleData.MaxParticles;
				}
				else if (level > 1)
				{
					subEmitters.enabled = true;
					collision.enabled = true;
					main.maxParticles = 5;
				}
				else if (level > 0)
				{
					subEmitters.enabled = true;
					collision.enabled = true;
					main.maxParticles = 2;
				}
				else
				{
					subEmitters.enabled = false;
					collision.enabled = false;
					main.maxParticles = 0;
				}
			}
		}
	}

	// Token: 0x0400120E RID: 4622
	private const int MAX_PARTICLES_MEDIUM = 5;

	// Token: 0x0400120F RID: 4623
	private ParticleSystem[] m_SceneParticles;

	// Token: 0x04001210 RID: 4624
	private List<ParticleManager.ParticleData> m_Particles = new List<ParticleManager.ParticleData>();

	// Token: 0x0200058A RID: 1418
	private class ParticleData
	{
		// Token: 0x0400222D RID: 8749
		public ParticleSystem ParticleSystem;

		// Token: 0x0400222E RID: 8750
		public int MaxParticles;
	}
}
