using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000035 RID: 53
public class PACustomMeshParticleGenerator : PAMeshParticle, PAICustomParticleGenerator
{
	// Token: 0x06000199 RID: 409 RVA: 0x00008D38 File Offset: 0x00006F38
	private void Awake()
	{
		PAParticleField component = base.GetComponent<PAParticleField>();
		if (component && component.generatorType != PAParticleField.ParticleType.Custom)
		{
			component.generatorType = PAParticleField.ParticleType.Custom;
		}
	}

	// Token: 0x0600019A RID: 410 RVA: 0x00008D64 File Offset: 0x00006F64
	private void OnValidate()
	{
		PAParticleField component = base.GetComponent<PAParticleField>();
		if (component && component.generatorType != PAParticleField.ParticleType.Custom)
		{
			component.generatorType = PAParticleField.ParticleType.Custom;
		}
		this.particles.ForEach(delegate(PACustomMeshParticle obj)
		{
			obj.SetDefaultValuesIfUninitialized();
		});
	}

	// Token: 0x0600019B RID: 411 RVA: 0x00008DBA File Offset: 0x00006FBA
	protected override void UpdateCache(PAParticleField settings)
	{
	}

	// Token: 0x0600019C RID: 412 RVA: 0x00008DBC File Offset: 0x00006FBC
	protected override int SetParticleCapacity(int count)
	{
		return this.particles.Count;
	}

	// Token: 0x0600019D RID: 413 RVA: 0x00008DCC File Offset: 0x00006FCC
	[ContextMenu("Apply Particles")]
	public void ApplyParticles()
	{
		Mesh sharedMesh = base.GetComponent<MeshFilter>().sharedMesh;
		if (sharedMesh != null && this.particles != null && this.particles.Count > 0)
		{
			List<Vector3> list = new List<Vector3>();
			List<Vector3> list2 = new List<Vector3>();
			List<Vector4> list3 = new List<Vector4>();
			List<Vector2> list4 = new List<Vector2>();
			List<Vector2> list5 = new List<Vector2>();
			List<Color> list6 = new List<Color>();
			List<int> list7 = new List<int>();
			for (int i = 0; i < this.particles.Count; i++)
			{
				PACustomMeshParticle pacustomMeshParticle = this.particles[i];
				if (!(pacustomMeshParticle.mesh == null))
				{
					for (int j = 0; j < pacustomMeshParticle.mesh.triangles.Length; j++)
					{
						list7.Add(pacustomMeshParticle.mesh.triangles[j] + list.Count);
					}
					for (int k = 0; k < pacustomMeshParticle.mesh.vertexCount; k++)
					{
						list.Add(pacustomMeshParticle.mesh.vertices[k] * pacustomMeshParticle.size);
						if (pacustomMeshParticle.mesh.tangents != null && pacustomMeshParticle.mesh.tangents.Length != 0)
						{
							list3.Add(pacustomMeshParticle.mesh.tangents[k]);
						}
						else
						{
							list3.Add(new Vector4(0f, 1f, 0f, 1f));
						}
						Vector2 vector = Vector2.Scale(pacustomMeshParticle.mesh.uv[k], pacustomMeshParticle.uv.size) + pacustomMeshParticle.uv.position;
						list4.Add(vector);
						Vector2 zero = Vector2.zero;
						zero.x = PAMeshParticle.Vector3ToFloat(pacustomMeshParticle.mesh.normals[k]);
						zero.y = PAMeshParticle.Vector3ToFloat(pacustomMeshParticle.originDirection);
						list5.Add(zero);
						Color color = Color.white;
						if (pacustomMeshParticle.mesh.colors != null && pacustomMeshParticle.mesh.colors.Length != 0)
						{
							color = pacustomMeshParticle.mesh.colors[k];
						}
						list6.Add(color * pacustomMeshParticle.color);
						Vector3 zero2 = Vector3.zero;
						zero2.x = pacustomMeshParticle.speed;
						zero2.y = pacustomMeshParticle.spinSpeed;
						zero2.z = PAMeshParticle.Vector3ToFloat(pacustomMeshParticle.spinAxis);
						list2.Add(zero2);
					}
				}
			}
			this.verts = list.ToArray();
			this.normals = list2.ToArray();
			this.tangents = list3.ToArray();
			this.uv0 = list4.ToArray();
			this.uv1 = list5.ToArray();
			this.colors = list6.ToArray();
			this.triangles = list7.ToArray();
			base.FillMesh(sharedMesh);
		}
	}

	// Token: 0x0400011B RID: 283
	public List<PACustomMeshParticle> particles;
}
