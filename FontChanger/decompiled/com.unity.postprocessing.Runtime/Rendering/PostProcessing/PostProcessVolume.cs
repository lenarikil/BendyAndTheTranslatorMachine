using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000087 RID: 135
	[ExecuteInEditMode]
	[AddComponentMenu("Rendering/Post-process Volume", 1001)]
	public sealed class PostProcessVolume : MonoBehaviour
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0001207C File Offset: 0x0001027C
		// (set) Token: 0x06000295 RID: 661 RVA: 0x00012110 File Offset: 0x00010310
		public PostProcessProfile profile
		{
			get
			{
				if (this.m_InternalProfile == null)
				{
					this.m_InternalProfile = ScriptableObject.CreateInstance<PostProcessProfile>();
					if (this.sharedProfile != null)
					{
						foreach (PostProcessEffectSettings postProcessEffectSettings in this.sharedProfile.settings)
						{
							PostProcessEffectSettings postProcessEffectSettings2 = Object.Instantiate<PostProcessEffectSettings>(postProcessEffectSettings);
							this.m_InternalProfile.settings.Add(postProcessEffectSettings2);
						}
					}
				}
				return this.m_InternalProfile;
			}
			set
			{
				this.m_InternalProfile = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000296 RID: 662 RVA: 0x00012119 File Offset: 0x00010319
		internal PostProcessProfile profileRef
		{
			get
			{
				if (!(this.m_InternalProfile == null))
				{
					return this.m_InternalProfile;
				}
				return this.sharedProfile;
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00012136 File Offset: 0x00010336
		public bool HasInstantiatedProfile()
		{
			return this.m_InternalProfile != null;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00012144 File Offset: 0x00010344
		private void OnEnable()
		{
			PostProcessManager.instance.Register(this);
			this.m_PreviousLayer = base.gameObject.layer;
			this.m_TempColliders = new List<Collider>();
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0001216D File Offset: 0x0001036D
		private void OnDisable()
		{
			PostProcessManager.instance.Unregister(this);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0001217C File Offset: 0x0001037C
		private void Update()
		{
			int layer = base.gameObject.layer;
			if (layer != this.m_PreviousLayer)
			{
				PostProcessManager.instance.UpdateVolumeLayer(this, this.m_PreviousLayer, layer);
				this.m_PreviousLayer = layer;
			}
			if (this.priority != this.m_PreviousPriority)
			{
				PostProcessManager.instance.SetLayerDirty(layer);
				this.m_PreviousPriority = this.priority;
			}
		}

		// Token: 0x0600029B RID: 667 RVA: 0x000121DC File Offset: 0x000103DC
		private void OnDrawGizmos()
		{
			List<Collider> tempColliders = this.m_TempColliders;
			base.GetComponents<Collider>(tempColliders);
			if (this.isGlobal || tempColliders == null)
			{
				return;
			}
			Vector3 localScale = base.transform.localScale;
			Vector3 vector = new Vector3(1f / localScale.x, 1f / localScale.y, 1f / localScale.z);
			Gizmos.matrix = Matrix4x4.TRS(base.transform.position, base.transform.rotation, localScale);
			foreach (Collider collider in tempColliders)
			{
				if (collider.enabled)
				{
					Type type = collider.GetType();
					if (type == typeof(BoxCollider))
					{
						BoxCollider boxCollider = (BoxCollider)collider;
						Gizmos.DrawCube(boxCollider.center, boxCollider.size);
						Gizmos.DrawWireCube(boxCollider.center, boxCollider.size + vector * this.blendDistance * 4f);
					}
					else if (type == typeof(SphereCollider))
					{
						SphereCollider sphereCollider = (SphereCollider)collider;
						Gizmos.DrawSphere(sphereCollider.center, sphereCollider.radius);
						Gizmos.DrawWireSphere(sphereCollider.center, sphereCollider.radius + vector.x * this.blendDistance * 2f);
					}
					else if (type == typeof(MeshCollider))
					{
						MeshCollider meshCollider = (MeshCollider)collider;
						if (!meshCollider.convex)
						{
							meshCollider.convex = true;
						}
						Gizmos.DrawMesh(meshCollider.sharedMesh);
						Gizmos.DrawWireMesh(meshCollider.sharedMesh, Vector3.zero, Quaternion.identity, Vector3.one + vector * this.blendDistance * 4f);
					}
				}
			}
			tempColliders.Clear();
		}

		// Token: 0x040001FB RID: 507
		public PostProcessProfile sharedProfile;

		// Token: 0x040001FC RID: 508
		[Tooltip("A global volume is applied to the whole scene.")]
		public bool isGlobal;

		// Token: 0x040001FD RID: 509
		[Min(0f)]
		[Tooltip("Outer distance to start blending from. A value of 0 means no blending and the volume overrides will be applied immediatly upon entry.")]
		public float blendDistance;

		// Token: 0x040001FE RID: 510
		[Range(0f, 1f)]
		[Tooltip("Total weight of this volume in the scene. 0 means it won't do anything, 1 means full effect.")]
		public float weight = 1f;

		// Token: 0x040001FF RID: 511
		[Tooltip("Volume priority in the stack. Higher number means higher priority. Negative values are supported.")]
		public float priority;

		// Token: 0x04000200 RID: 512
		private int m_PreviousLayer;

		// Token: 0x04000201 RID: 513
		private float m_PreviousPriority;

		// Token: 0x04000202 RID: 514
		private List<Collider> m_TempColliders;

		// Token: 0x04000203 RID: 515
		private PostProcessProfile m_InternalProfile;
	}
}
