using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000032 RID: 50
public class PACustomBillboardGenerator : PABillboardParticle, PAICustomParticleGenerator
{
	// Token: 0x06000186 RID: 390 RVA: 0x0000864E File Offset: 0x0000684E
	protected override void UpdateCache(PAParticleField settings)
	{
	}

	// Token: 0x06000187 RID: 391 RVA: 0x00008650 File Offset: 0x00006850
	protected override int SetParticleCapacity(int count)
	{
		return this.particles.Count;
	}

	// Token: 0x06000188 RID: 392 RVA: 0x00008660 File Offset: 0x00006860
	private void Awake()
	{
		PAParticleField component = base.GetComponent<PAParticleField>();
		if (component && component.generatorType != PAParticleField.ParticleType.Custom)
		{
			component.generatorType = PAParticleField.ParticleType.Custom;
		}
	}

	// Token: 0x06000189 RID: 393 RVA: 0x0000868C File Offset: 0x0000688C
	private void OnValidate()
	{
		PAParticleField component = base.GetComponent<PAParticleField>();
		if (component && component.generatorType != PAParticleField.ParticleType.Custom)
		{
			component.generatorType = PAParticleField.ParticleType.Custom;
		}
		this.particles.ForEach(delegate(PACustomParticle obj)
		{
			obj.SetDefaultValuesIfUninitialized();
		});
	}

	// Token: 0x0600018A RID: 394 RVA: 0x000086E4 File Offset: 0x000068E4
	[ContextMenu("Apply Particles")]
	public void ApplyParticles()
	{
		if (this.particles != null && this.particles.Count > 0)
		{
			int num = 4;
			base.SetArraySizes(this.particles.Count * num, this.particles.Count * 3 * 2);
			for (int i = 0; i < this.particles.Count; i++)
			{
				PACustomParticle pacustomParticle = this.particles[i];
				this.SetOriginDirection(i, pacustomParticle.originDirection);
				this.SetSize(i, pacustomParticle.size);
				this.SetColor(i, pacustomParticle.color);
				this.SetSpeed(i, pacustomParticle.speed);
				this.SetSpinSpeed(i, pacustomParticle.spinSpeed);
				this.SetUV(i, pacustomParticle.uv);
				this.SetIndex(i, (float)i / (float)this.particles.Count);
			}
		}
		else
		{
			base.SetArraySizes(0, 0);
		}
		this.UpdateTriangles(0);
		if (this.particleMesh == null)
		{
			this.particleMesh = base.GetComponent<MeshFilter>().sharedMesh;
		}
		base.FillMesh(this.particleMesh);
	}

	// Token: 0x0600018B RID: 395 RVA: 0x000087F8 File Offset: 0x000069F8
	private void SetOriginDirection(int particleIndex, Vector3 direction)
	{
		for (int i = 0; i < 4; i++)
		{
			int num = particleIndex * 4 + i;
			this.verts[num] = direction;
		}
	}

	// Token: 0x0600018C RID: 396 RVA: 0x00008824 File Offset: 0x00006A24
	private void SetSpeed(int particleIndex, float speed)
	{
		for (int i = 0; i < 4; i++)
		{
			int num = particleIndex * 4 + i;
			this.normals[num].x = speed;
		}
	}

	// Token: 0x0600018D RID: 397 RVA: 0x00008858 File Offset: 0x00006A58
	private void SetSpinSpeed(int particleIndex, float spinSpeed)
	{
		for (int i = 0; i < 4; i++)
		{
			int num = particleIndex * 4 + i;
			this.normals[num].y = spinSpeed;
		}
	}

	// Token: 0x0600018E RID: 398 RVA: 0x0000888C File Offset: 0x00006A8C
	private void SetColor(int particleIndex, Color color)
	{
		for (int i = 0; i < 4; i++)
		{
			int num = particleIndex * 4 + i;
			this.colors[num] = color;
		}
	}

	// Token: 0x0600018F RID: 399 RVA: 0x000088B8 File Offset: 0x00006AB8
	private void SetUV(int particleIndex, Rect uv)
	{
		this.particleUVs[0] = new Vector2(uv.x + uv.width, uv.y);
		this.particleUVs[1] = new Vector2(uv.x + uv.width, uv.y + uv.height);
		this.particleUVs[2] = new Vector2(uv.x, uv.y + uv.height);
		this.particleUVs[3] = new Vector2(uv.x, uv.y);
		for (int i = 0; i < 4; i++)
		{
			int num = particleIndex * 4 + i;
			this.uv0[num] = this.particleUVs[i];
		}
	}

	// Token: 0x06000190 RID: 400 RVA: 0x0000898C File Offset: 0x00006B8C
	private void SetSize(int particleIndex, float size)
	{
		for (int i = 0; i < 4; i++)
		{
			int num = particleIndex * 4 + i;
			this.uv1[num] = PABillboardParticle.quadOffsets[i] * size;
		}
	}

	// Token: 0x06000191 RID: 401 RVA: 0x000089C8 File Offset: 0x00006BC8
	private void SetIndex(int particleIndex, float normalizedIndex)
	{
		for (int i = 0; i < 4; i++)
		{
			int num = particleIndex * 4 + i;
			this.normals[num].z = normalizedIndex;
		}
	}

	// Token: 0x04000112 RID: 274
	public List<PACustomParticle> particles;

	// Token: 0x04000113 RID: 275
	[HideInInspector]
	[SerializeField]
	private Mesh particleMesh;

	// Token: 0x04000114 RID: 276
	private Vector2[] particleUVs = new Vector2[4];
}
