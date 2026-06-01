using System;
using UnityEngine;

// Token: 0x02000037 RID: 55
public class PABillboardParticle : PAParticleMeshGenerator
{
	// Token: 0x060001A0 RID: 416 RVA: 0x000090D0 File Offset: 0x000072D0
	public override int GetMaximumParticleCount()
	{
		return 16250;
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x000090D8 File Offset: 0x000072D8
	protected override int SetParticleCapacity(int count)
	{
		count = base.GetClampedParticleCount(count);
		int num = count;
		if (count * 4 > this.verts.Length)
		{
			num = this.verts.Length / 4;
		}
		base.SetArraySizes(count * 4, count * 6);
		return num;
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x00009118 File Offset: 0x00007318
	protected override void UpdateDirection(PAParticleField settings, int startAt)
	{
		base.SkipRandomCalls(3, startAt);
		for (int i = startAt; i < settings.particleCount; i++)
		{
			Vector3 vector = new Vector3(base.GetRandomAndIncrement(-1f, 1f), base.GetRandomAndIncrement(-1f, 1f), base.GetRandomAndIncrement(-1f, 1f));
			for (int j = 0; j < 4; j++)
			{
				int num = i * 4 + j;
				this.verts[num] = vector;
			}
		}
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x00009194 File Offset: 0x00007394
	protected override void UpdateColor(PAParticleField settings, int startAt)
	{
		base.SkipRandomCalls(1, startAt);
		for (int i = startAt; i < settings.particleCount; i++)
		{
			Color color = settings.colorVariation.Evaluate(base.GetRandomAndIncrement(0f, 1f));
			for (int j = 0; j < 4; j++)
			{
				int num = i * 4 + j;
				this.colors[num] = color;
			}
		}
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x000091F8 File Offset: 0x000073F8
	protected override void UpdateSpeed(PAParticleField settings, int startAt)
	{
		base.SkipRandomCalls(2, startAt);
		for (int i = startAt; i < settings.particleCount; i++)
		{
			Vector2 vector = new Vector3(base.GetRandomAndIncrement(settings.minimumSpeed, 1f), base.GetRandomAndIncrement(settings.minSpinSpeed, 1f));
			for (int j = 0; j < 4; j++)
			{
				int num = i * 4 + j;
				this.normals[num].x = vector.x;
				this.normals[num].y = vector.y;
			}
		}
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x0000928C File Offset: 0x0000748C
	protected override void UpdateSurface(PAParticleField settings, int startAt)
	{
		base.SkipRandomCalls(3, startAt);
		float num = ((settings.textureType != PAParticleField.TextureType.Simple) ? ((float)settings.spriteColumns) : 1f);
		float num2 = ((settings.textureType != PAParticleField.TextureType.Simple) ? ((float)settings.spriteRows) : 1f);
		Vector2 vector = new Vector2(1f / num, 1f / num2);
		for (int i = startAt; i < settings.particleCount; i++)
		{
			Vector2 vector2 = new Vector2((float)((int)base.GetRandomAndIncrement(0f, num)), (float)((int)base.GetRandomAndIncrement(0f, num2)));
			float randomAndIncrement = base.GetRandomAndIncrement(settings.minimumSize, 1f);
			for (int j = 0; j < 4; j++)
			{
				int num3 = i * 4 + j;
				this.uv0[num3] = Vector2.Scale(PABillboardParticle.quadUVs[j] + vector2, vector);
				this.uv1[num3] = PABillboardParticle.quadOffsets[j] * randomAndIncrement + settings.pivotOffset * randomAndIncrement;
			}
		}
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x000093A4 File Offset: 0x000075A4
	protected override void UpdateTriangles(int startAt)
	{
		for (int i = startAt; i < this.triangles.Length / 6; i++)
		{
			this.triangles[i * 6] = i * 4 + 2;
			this.triangles[i * 6 + 1] = i * 4 + 1;
			this.triangles[i * 6 + 2] = i * 4;
			this.triangles[i * 6 + 3] = i * 4 + 2;
			this.triangles[i * 6 + 4] = i * 4;
			this.triangles[i * 6 + 5] = i * 4 + 3;
		}
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x00009428 File Offset: 0x00007628
	protected override void UpdateIndicies()
	{
		float num = (float)(this.normals.Length / 4);
		for (int i = 0; i < this.normals.Length; i += 4)
		{
			float num2 = (float)(i / 4) / num;
			this.normals[i].z = num2;
			this.normals[i + 1].z = num2;
			this.normals[i + 2].z = num2;
			this.normals[i + 3].z = num2;
		}
	}

	// Token: 0x0400011E RID: 286
	private const int MAX_PARTICLE_COUNT = 16250;

	// Token: 0x0400011F RID: 287
	protected static readonly Vector2[] quadUVs = new Vector2[]
	{
		new Vector2(1f, 0f),
		new Vector2(1f, 1f),
		new Vector2(0f, 1f),
		new Vector2(0f, 0f)
	};

	// Token: 0x04000120 RID: 288
	protected static readonly Vector2[] quadOffsets = new Vector2[]
	{
		new Vector2(-0.5f, -0.5f),
		new Vector2(-0.5f, 0.5f),
		new Vector2(0.5f, 0.5f),
		new Vector2(0.5f, -0.5f)
	};
}
