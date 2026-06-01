using System;
using UnityEngine;

// Token: 0x020000FB RID: 251
public class CH5BeastBendyInkPortal : MonoBehaviour
{
	// Token: 0x06000BF4 RID: 3060 RVA: 0x0004C9DC File Offset: 0x0004ABDC
	public void ActivateStartParticles()
	{
		for (int i = 0; i < this.m_StartWallParticles.Length; i++)
		{
			this.m_StartWallParticles[i].Emit(10);
		}
	}

	// Token: 0x06000BF5 RID: 3061 RVA: 0x0004CA0C File Offset: 0x0004AC0C
	public void ActivateEndParticles()
	{
		for (int i = 0; i < this.m_EndWallParticles.Length; i++)
		{
			this.m_EndWallParticles[i].Emit(10);
		}
	}

	// Token: 0x04000ACB RID: 2763
	public Transform m_StartPoint;

	// Token: 0x04000ACC RID: 2764
	public Transform m_EndPoint;

	// Token: 0x04000ACD RID: 2765
	[SerializeField]
	private ParticleSystem[] m_StartWallParticles;

	// Token: 0x04000ACE RID: 2766
	[SerializeField]
	private ParticleSystem[] m_EndWallParticles;
}
