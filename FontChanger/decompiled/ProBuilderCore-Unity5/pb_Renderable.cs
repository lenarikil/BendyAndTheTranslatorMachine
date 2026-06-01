using System;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x02000051 RID: 81
	[Serializable]
	public class pb_Renderable : ScriptableObject
	{
		// Token: 0x0600026B RID: 619 RVA: 0x0001F1FC File Offset: 0x0001D5FC
		public static pb_Renderable CreateInstance(Mesh InMesh, Material[] InMaterials, Transform transform = null)
		{
			pb_Renderable pb_Renderable = ScriptableObject.CreateInstance<pb_Renderable>();
			pb_Renderable.mesh = InMesh;
			pb_Renderable.materials = InMaterials;
			pb_Renderable.transform = transform;
			return pb_Renderable;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0001F228 File Offset: 0x0001D628
		public static pb_Renderable CreateInstance(Mesh InMesh, Material InMaterial, Transform transform = null)
		{
			pb_Renderable pb_Renderable = ScriptableObject.CreateInstance<pb_Renderable>();
			pb_Renderable.mesh = InMesh;
			pb_Renderable.materials = new Material[] { InMaterial };
			pb_Renderable.transform = transform;
			return pb_Renderable;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0001F25C File Offset: 0x0001D65C
		public static pb_Renderable CreateInstance()
		{
			pb_Renderable pb_Renderable = pb_Renderable.CreateInstance(new Mesh(), null, null);
			pb_Renderable.mesh.name = "pb_Renderable::Mesh";
			pb_Renderable.mesh.hideFlags = HideFlags.DontSave;
			pb_Renderable.mesh.MarkDynamic();
			pb_Renderable.hideFlags = HideFlags.DontSave;
			return pb_Renderable;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0001F2A7 File Offset: 0x0001D6A7
		public static void DestroyInstance(Object ren)
		{
			Object.DestroyImmediate(ren);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0001F2AF File Offset: 0x0001D6AF
		private void OnDestroy()
		{
			if (this.mesh != null)
			{
				Object.DestroyImmediate(this.mesh);
			}
		}

		// Token: 0x040001BA RID: 442
		public Mesh mesh;

		// Token: 0x040001BB RID: 443
		public Material[] materials;

		// Token: 0x040001BC RID: 444
		public Transform transform;
	}
}
