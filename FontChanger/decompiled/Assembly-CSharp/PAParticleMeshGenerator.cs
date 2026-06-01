using System;
using UnityEngine;

// Token: 0x0200003A RID: 58
public class PAParticleMeshGenerator : MonoBehaviour, ISerializationCallbackReceiver
{
	// Token: 0x060001B7 RID: 439 RVA: 0x00009ED8 File Offset: 0x000080D8
	public void OnBeforeSerialize()
	{
		PAParticleField component = base.GetComponent<PAParticleField>();
		if (component && component.clearCacheInBuilds)
		{
			this.ClearCache();
		}
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x00009F02 File Offset: 0x00008102
	public void OnAfterDeserialize()
	{
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x00009F04 File Offset: 0x00008104
	protected void CacheSeed()
	{
		PAParticleMeshGenerator.RandomWrapper.CacheState();
	}

	// Token: 0x060001BA RID: 442 RVA: 0x00009F0B File Offset: 0x0000810B
	private void SetSeed(int seed)
	{
		PAParticleMeshGenerator.RandomWrapper.SetState(seed);
	}

	// Token: 0x060001BB RID: 443 RVA: 0x00009F13 File Offset: 0x00008113
	protected float GetRandomAndIncrement(float min, float max)
	{
		float num = Random.Range(min, max);
		PAParticleMeshGenerator.RandomWrapper.SetState(PAParticleMeshGenerator.RandomWrapper.seed + 1);
		return num;
	}

	// Token: 0x060001BC RID: 444 RVA: 0x00009F28 File Offset: 0x00008128
	protected void ResetSeed()
	{
		PAParticleMeshGenerator.RandomWrapper.RestoreState();
	}

	// Token: 0x060001BD RID: 445 RVA: 0x00009F2F File Offset: 0x0000812F
	public virtual int GetMaximumParticleCount()
	{
		return 16250;
	}

	// Token: 0x060001BE RID: 446 RVA: 0x00009F36 File Offset: 0x00008136
	public virtual float GetParticleBaseSize()
	{
		return 1f;
	}

	// Token: 0x060001BF RID: 447 RVA: 0x00009F40 File Offset: 0x00008140
	protected void SkipRandomCalls(int callsPerParticle, int count)
	{
		for (int i = 0; i < callsPerParticle * count; i++)
		{
			this.GetRandomAndIncrement(0f, 0f);
		}
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x00009F6C File Offset: 0x0000816C
	public virtual void UpdateMesh(Mesh mesh, PAParticleField settings)
	{
		this.UpdateCache(settings);
		this.FillMesh(mesh);
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x00009F7C File Offset: 0x0000817C
	protected virtual void UpdateCache(PAParticleField settings)
	{
		this.CacheSeed();
		int clampedParticleCount = this.GetClampedParticleCount(settings.particleCount);
		int num = -1;
		if (this.verts == null || this.verts.Length == 0 || this.dataStructureVersion != 2)
		{
			this.verts = new Vector3[0];
			this.normals = new Vector3[0];
			this.tangents = new Vector4[0];
			this.uv0 = new Vector2[0];
			this.uv1 = new Vector2[0];
			this.colors = new Color[0];
			this.triangles = new int[0];
			num = 0;
		}
		if ((settings.meshIsDirtyMask & MeshFlags.Count) != MeshFlags.None || num == 0)
		{
			num = this.SetParticleCapacity(clampedParticleCount);
			if (num == clampedParticleCount)
			{
				return;
			}
			this.UpdateIndicies();
			this.UpdateTriangles(num);
		}
		if ((settings.meshIsDirtyMask & MeshFlags.Seed) != MeshFlags.None || num != -1)
		{
			this.SetSeed(settings.seed);
			this.UpdateDirection(settings, Mathf.Max(0, num));
		}
		if ((settings.meshIsDirtyMask & MeshFlags.Surface) != MeshFlags.None || num != -1)
		{
			this.SetSeed(settings.seed);
			this.UpdateSurface(settings, Mathf.Max(0, num));
		}
		if ((settings.meshIsDirtyMask & MeshFlags.Speed) != MeshFlags.None || num != -1)
		{
			this.SetSeed(settings.seed);
			this.UpdateSpeed(settings, Mathf.Max(0, num));
		}
		if ((settings.meshIsDirtyMask & MeshFlags.Color) != MeshFlags.None || num != -1)
		{
			this.SetSeed(settings.seed);
			this.UpdateColor(settings, Mathf.Max(0, num));
		}
		this.ResetSeed();
		this.dataStructureVersion = 2;
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x0000A0E4 File Offset: 0x000082E4
	protected void FillMesh(Mesh mesh)
	{
		mesh.Clear();
		mesh.vertices = this.verts;
		mesh.normals = this.normals;
		mesh.tangents = this.tangents;
		mesh.uv = this.uv0;
		mesh.uv2 = this.uv1;
		mesh.colors = this.colors;
		mesh.triangles = this.triangles;
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x0000A14C File Offset: 0x0000834C
	public int GetClampedParticleCount(int count)
	{
		int maximumParticleCount = this.GetMaximumParticleCount();
		if (count > maximumParticleCount)
		{
			return maximumParticleCount;
		}
		return count;
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x0000A167 File Offset: 0x00008367
	protected virtual int SetParticleCapacity(int count)
	{
		return -1;
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x0000A16C File Offset: 0x0000836C
	protected void SetArraySizes(int vertCount, int triCount)
	{
		Vector3[] array = new Vector3[vertCount];
		Vector3[] array2 = new Vector3[vertCount];
		Vector4[] array3 = new Vector4[vertCount];
		Vector2[] array4 = new Vector2[vertCount];
		Vector2[] array5 = new Vector2[vertCount];
		Color[] array6 = new Color[vertCount];
		int[] array7 = new int[triCount];
		int num = Mathf.Min(this.verts.Length, vertCount);
		for (int i = 0; i < num; i++)
		{
			array[i] = this.verts[i];
			array2[i] = this.normals[i];
			array3[i] = this.tangents[i];
			array4[i] = this.uv0[i];
			array5[i] = this.uv1[i];
			array6[i] = this.colors[i];
		}
		num = Mathf.Min(this.triangles.Length, triCount);
		for (int j = 0; j < num; j++)
		{
			array7[j] = this.triangles[j];
		}
		this.verts = array;
		this.normals = array2;
		this.tangents = array3;
		this.uv0 = array4;
		this.uv1 = array5;
		this.colors = array6;
		this.triangles = array7;
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x0000A2B7 File Offset: 0x000084B7
	protected virtual void UpdateDirection(PAParticleField settings, int startAt)
	{
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x0000A2B9 File Offset: 0x000084B9
	protected virtual void UpdateSurface(PAParticleField settings, int startAt)
	{
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x0000A2BB File Offset: 0x000084BB
	protected virtual void UpdateSpeed(PAParticleField settings, int startAt)
	{
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x0000A2BD File Offset: 0x000084BD
	protected virtual void UpdateColor(PAParticleField settings, int startAt)
	{
	}

	// Token: 0x060001CA RID: 458 RVA: 0x0000A2BF File Offset: 0x000084BF
	protected virtual void UpdateIndicies()
	{
	}

	// Token: 0x060001CB RID: 459 RVA: 0x0000A2C1 File Offset: 0x000084C1
	protected virtual void UpdateTriangles(int startAt)
	{
	}

	// Token: 0x060001CC RID: 460 RVA: 0x0000A2C4 File Offset: 0x000084C4
	public void ClearCache()
	{
		this.verts = new Vector3[0];
		this.normals = new Vector3[0];
		this.tangents = new Vector4[0];
		this.uv0 = new Vector2[0];
		this.uv1 = new Vector2[0];
		this.colors = new Color[0];
		this.triangles = new int[0];
	}

	// Token: 0x060001CD RID: 461 RVA: 0x0000A325 File Offset: 0x00008525
	public void CheckDataStructureVersion()
	{
		if (this.dataStructureVersion != 2)
		{
			this.UpdateCache(base.GetComponent<PAParticleField>());
		}
	}

	// Token: 0x04000147 RID: 327
	private const int DATA_STRUCTURE_VERSION = 2;

	// Token: 0x04000148 RID: 328
	[HideInInspector]
	[SerializeField]
	protected Vector3[] verts;

	// Token: 0x04000149 RID: 329
	[HideInInspector]
	[SerializeField]
	protected Vector3[] normals;

	// Token: 0x0400014A RID: 330
	[HideInInspector]
	[SerializeField]
	protected Vector4[] tangents;

	// Token: 0x0400014B RID: 331
	[HideInInspector]
	[SerializeField]
	protected Vector2[] uv0;

	// Token: 0x0400014C RID: 332
	[HideInInspector]
	[SerializeField]
	protected Vector2[] uv1;

	// Token: 0x0400014D RID: 333
	[HideInInspector]
	[SerializeField]
	protected Color[] colors;

	// Token: 0x0400014E RID: 334
	[HideInInspector]
	[SerializeField]
	protected int[] triangles;

	// Token: 0x0400014F RID: 335
	[SerializeField]
	[HideInInspector]
	private int dataStructureVersion;

	// Token: 0x020004F2 RID: 1266
	public static class RandomWrapper
	{
		// Token: 0x06002952 RID: 10578 RVA: 0x001022D5 File Offset: 0x001004D5
		public static void CacheState()
		{
			PAParticleMeshGenerator.RandomWrapper.cachedState = Random.state;
		}

		// Token: 0x06002953 RID: 10579 RVA: 0x001022E1 File Offset: 0x001004E1
		public static void RestoreState()
		{
			Random.state = PAParticleMeshGenerator.RandomWrapper.cachedState;
		}

		// Token: 0x06002954 RID: 10580 RVA: 0x001022ED File Offset: 0x001004ED
		public static void SetState(int seed)
		{
			Random.InitState(seed);
			PAParticleMeshGenerator.RandomWrapper.m_Seed = seed;
			Random.Range(0f, 0f);
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06002955 RID: 10581 RVA: 0x0010230B File Offset: 0x0010050B
		public static int seed
		{
			get
			{
				return PAParticleMeshGenerator.RandomWrapper.m_Seed;
			}
		}

		// Token: 0x04002067 RID: 8295
		private static int m_Seed;

		// Token: 0x04002068 RID: 8296
		public static Random.State cachedState;
	}
}
