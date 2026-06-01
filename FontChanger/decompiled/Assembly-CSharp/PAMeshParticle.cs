using System;
using UnityEngine;

// Token: 0x02000038 RID: 56
public class PAMeshParticle : PAParticleMeshGenerator
{
	// Token: 0x060001AA RID: 426 RVA: 0x00009587 File Offset: 0x00007787
	public override int GetMaximumParticleCount()
	{
		if (this.inputMesh)
		{
			return (int)(65536f / (float)this.inputMesh.vertexCount);
		}
		return 16250;
	}

	// Token: 0x060001AB RID: 427 RVA: 0x000095B0 File Offset: 0x000077B0
	public override float GetParticleBaseSize()
	{
		if (this.inputMesh)
		{
			return Mathf.Max(this.inputMesh.bounds.size.x, Mathf.Max(this.inputMesh.bounds.size.y, this.inputMesh.bounds.size.z));
		}
		return base.GetParticleBaseSize();
	}

	// Token: 0x060001AC RID: 428 RVA: 0x00009623 File Offset: 0x00007823
	public override void UpdateMesh(Mesh mesh, PAParticleField settings)
	{
		this.inputMesh = settings.inputMesh;
		if (this.inputMesh)
		{
			base.UpdateMesh(mesh, settings);
		}
	}

	// Token: 0x060001AD RID: 429 RVA: 0x00009648 File Offset: 0x00007848
	protected override int SetParticleCapacity(int count)
	{
		count = base.GetClampedParticleCount(count);
		int num = count;
		if (count * this.inputMesh.vertexCount > this.verts.Length)
		{
			num = this.verts.Length / this.inputMesh.vertexCount;
		}
		int num2 = count * this.inputMesh.vertexCount;
		int num3 = count * this.inputMesh.triangles.Length;
		base.SetArraySizes(num2, num3);
		return num;
	}

	// Token: 0x060001AE RID: 430 RVA: 0x000096B4 File Offset: 0x000078B4
	protected override void UpdateDirection(PAParticleField settings, int startAt)
	{
		int clampedParticleCount = base.GetClampedParticleCount(settings.particleCount);
		base.SkipRandomCalls(6, startAt);
		for (int i = startAt; i < clampedParticleCount; i++)
		{
			float num = PAMeshParticle.Vector3ToFloat(new Vector3(base.GetRandomAndIncrement(-1f, 1f), base.GetRandomAndIncrement(-1f, 1f), base.GetRandomAndIncrement(-1f, 1f)));
			for (int j = 0; j < this.inputMesh.vertexCount; j++)
			{
				int num2 = i * this.inputMesh.vertexCount + j;
				if (num2 >= this.normals.Length)
				{
					Debug.Log("An error has occurred in PAMeshParticle", base.gameObject);
				}
				this.uv1[num2].y = num;
			}
		}
	}

	// Token: 0x060001AF RID: 431 RVA: 0x0000977C File Offset: 0x0000797C
	protected override void UpdateColor(PAParticleField settings, int startAt)
	{
		int clampedParticleCount = base.GetClampedParticleCount(settings.particleCount);
		base.SkipRandomCalls(1, startAt);
		for (int i = startAt; i < clampedParticleCount; i++)
		{
			Color color = settings.colorVariation.Evaluate(base.GetRandomAndIncrement(0f, 1f));
			for (int j = 0; j < this.inputMesh.vertexCount; j++)
			{
				int num = i * this.inputMesh.vertexCount + j;
				if (this.inputMesh.colors.Length != 0)
				{
					this.colors[num] = this.inputMesh.colors[j] * color;
				}
				else
				{
					this.colors[num] = color;
				}
			}
		}
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x00009838 File Offset: 0x00007A38
	protected override void UpdateSurface(PAParticleField settings, int startAt = 0)
	{
		int clampedParticleCount = base.GetClampedParticleCount(settings.particleCount);
		float num = ((settings.textureType != PAParticleField.TextureType.Simple) ? ((float)settings.spriteColumns) : 1f);
		float num2 = ((settings.textureType != PAParticleField.TextureType.Simple) ? ((float)settings.spriteRows) : 1f);
		Vector2 vector = new Vector2(1f / num, 1f / num2);
		base.SkipRandomCalls(3, startAt);
		for (int i = startAt; i < clampedParticleCount; i++)
		{
			float randomAndIncrement = base.GetRandomAndIncrement(settings.minimumSize, 1f);
			Vector2 vector2 = new Vector2((float)((int)base.GetRandomAndIncrement(0f, num)), (float)((int)base.GetRandomAndIncrement(0f, num2)));
			for (int j = 0; j < this.inputMesh.vertexCount; j++)
			{
				int num3 = i * this.inputMesh.vertexCount + j;
				this.verts[num3] = this.inputMesh.vertices[j] * randomAndIncrement;
				if (this.inputMesh.normals.Length != 0)
				{
					this.uv1[num3].x = PAMeshParticle.Vector3ToFloat(this.inputMesh.normals[j].normalized * 0.9f);
				}
				if (this.inputMesh.tangents.Length != 0)
				{
					this.tangents[num3] = this.inputMesh.tangents[j];
				}
				if (this.inputMesh.uv.Length != 0)
				{
					this.uv0[num3] = Vector2.Scale(this.inputMesh.uv[j] + vector2, vector);
				}
			}
		}
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x000099F0 File Offset: 0x00007BF0
	protected override void UpdateTriangles(int startAt)
	{
		int num = this.triangles.Length / this.inputMesh.triangles.Length;
		for (int i = startAt; i < num; i++)
		{
			for (int j = 0; j < this.inputMesh.triangles.Length; j++)
			{
				int num2 = i * this.inputMesh.triangles.Length + j;
				this.triangles[num2] = this.inputMesh.triangles[j] + this.inputMesh.vertexCount * i;
			}
		}
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x00009A70 File Offset: 0x00007C70
	protected override void UpdateSpeed(PAParticleField settings, int startAt)
	{
		int clampedParticleCount = base.GetClampedParticleCount(settings.particleCount);
		base.SkipRandomCalls(2, startAt);
		for (int i = startAt; i < clampedParticleCount; i++)
		{
			Vector2 vector = new Vector3(base.GetRandomAndIncrement(settings.minimumSpeed, 1f), base.GetRandomAndIncrement(settings.minSpinSpeed, 1f));
			Vector3 vector2 = settings.rotationAxis;
			if (!settings.customRotationAxis)
			{
				vector2 = new Vector3(base.GetRandomAndIncrement(-1f, 1f), base.GetRandomAndIncrement(-1f, 1f), base.GetRandomAndIncrement(-1f, 1f)).normalized;
			}
			float num = PAMeshParticle.Vector3ToFloat(vector2);
			for (int j = 0; j < this.inputMesh.vertexCount; j++)
			{
				int num2 = i * this.inputMesh.vertexCount + j;
				this.normals[num2].x = vector.x;
				this.normals[num2].y = vector.y;
				this.normals[num2].z = num;
			}
		}
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x00009B98 File Offset: 0x00007D98
	public static float Vector3ToFloat(Vector3 c)
	{
		c = (c + Vector3.one) * 0.5f;
		return Vector3.Dot(new Vector3(Mathf.Round(c.x * 255f), Mathf.Round(c.y * 255f), Mathf.Round(c.z * 255f)), new Vector3(65536f, 256f, 1f));
	}

	// Token: 0x04000121 RID: 289
	private const int MAX_VERT_COUNT = 65536;

	// Token: 0x04000122 RID: 290
	[HideInInspector]
	public Mesh inputMesh;
}
