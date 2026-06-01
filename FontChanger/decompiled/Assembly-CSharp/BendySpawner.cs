using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x0200012C RID: 300
public class BendySpawner : TMGMonoBehaviour
{
	// Token: 0x1700010B RID: 267
	// (get) Token: 0x06000E4A RID: 3658 RVA: 0x00055041 File Offset: 0x00053241
	public List<WaypointNode> Watpoints
	{
		get
		{
			return this.m_Waypoints;
		}
	}

	// Token: 0x1700010C RID: 268
	// (get) Token: 0x06000E4B RID: 3659 RVA: 0x00055049 File Offset: 0x00053249
	// (set) Token: 0x06000E4C RID: 3660 RVA: 0x00055051 File Offset: 0x00053251
	public BendySpawnerList BendySpawnerList { get; private set; }

	// Token: 0x06000E4D RID: 3661 RVA: 0x0005505A File Offset: 0x0005325A
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_BendyController = Object.FindObjectOfType<CH3BendyController>();
		this.m_CH5BendyController = Object.FindObjectOfType<CH5Administration>();
	}

	// Token: 0x06000E4E RID: 3662 RVA: 0x00055078 File Offset: 0x00053278
	public void Initialize(BendySpawnerList list = null)
	{
		this.BendySpawnerList = list;
	}

	// Token: 0x06000E4F RID: 3663 RVA: 0x00055084 File Offset: 0x00053284
	public void Update()
	{
		if (this.m_BendyController != null && this.m_BendyController.Bendy)
		{
			if (Vector3.Distance(this.m_BendyController.Bendy.transform.position, base.transform.position) < 10f)
			{
				if (!this.m_Particles.isPlaying)
				{
					this.m_Particles.Play();
					return;
				}
			}
			else if (this.m_Particles.isPlaying)
			{
				this.m_Particles.Stop();
				return;
			}
		}
		else if (this.m_CH5BendyController != null && this.m_CH5BendyController.Bendy)
		{
			if (Vector3.Distance(this.m_CH5BendyController.Bendy.transform.position, base.transform.position) < 10f)
			{
				if (!this.m_Particles.isPlaying)
				{
					this.m_Particles.Play();
					return;
				}
			}
			else if (this.m_Particles.isPlaying)
			{
				this.m_Particles.Stop();
				return;
			}
		}
		else
		{
			this.Disable();
		}
	}

	// Token: 0x06000E50 RID: 3664 RVA: 0x00055199 File Offset: 0x00053399
	public void Disable()
	{
		if (this.m_Particles.isPlaying)
		{
			this.m_Particles.Stop();
		}
	}

	// Token: 0x06000E51 RID: 3665 RVA: 0x000551B3 File Offset: 0x000533B3
	protected override void OnDisposed()
	{
		this.m_BendyController = null;
		this.m_CH5BendyController = null;
		this.BendySpawnerList = null;
		base.OnDisposed();
	}

	// Token: 0x04000C49 RID: 3145
	[SerializeField]
	private List<WaypointNode> m_Waypoints;

	// Token: 0x04000C4A RID: 3146
	[SerializeField]
	private ParticleSystem m_Particles;

	// Token: 0x04000C4C RID: 3148
	private CH3BendyController m_BendyController;

	// Token: 0x04000C4D RID: 3149
	private CH5Administration m_CH5BendyController;
}
