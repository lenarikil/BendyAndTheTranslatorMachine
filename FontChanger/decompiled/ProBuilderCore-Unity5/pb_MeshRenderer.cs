using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x02000030 RID: 48
	[ExecuteInEditMode]
	[AddComponentMenu("")]
	public class pb_MeshRenderer : pb_MonoBehaviourSingleton<pb_MeshRenderer>
	{
		// Token: 0x06000136 RID: 310 RVA: 0x00013997 File Offset: 0x00011D97
		private int clamp(int val, int min, int max)
		{
			return (val >= min) ? ((val <= max) ? val : max) : min;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000139B4 File Offset: 0x00011DB4
		public static void Add(pb_Renderable renderable)
		{
			pb_MonoBehaviourSingleton<pb_MeshRenderer>.instance.m_Renderables.Add(renderable);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000139C7 File Offset: 0x00011DC7
		public static void Remove(pb_Renderable renderable)
		{
			if (pb_MonoBehaviourSingleton<pb_MeshRenderer>.instance.m_Renderables.Contains(renderable))
			{
				pb_MonoBehaviourSingleton<pb_MeshRenderer>.instance.m_Renderables.Remove(renderable);
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000139F0 File Offset: 0x00011DF0
		private void OnRenderObject()
		{
			if ((Camera.current.gameObject.hideFlags & this.SceneCameraHideFlags) != this.SceneCameraHideFlags || Camera.current.name != "SceneCamera")
			{
				return;
			}
			foreach (pb_Renderable pb_Renderable in this.m_Renderables)
			{
				if (pb_Renderable.materials == null)
				{
					Debug.Log("renderable.materials == null -> " + base.name);
				}
				Material[] materials = pb_Renderable.materials;
				if (pb_Renderable.mesh == null)
				{
					Debug.Log("renderable mesh is null");
				}
				else
				{
					for (int i = 0; i < pb_Renderable.mesh.subMeshCount; i++)
					{
						int num = this.clamp(i, 0, materials.Length - 1);
						if (materials[num] == null || !materials[num].SetPass(0))
						{
							Debug.Log("material is null");
						}
						else
						{
							Graphics.DrawMeshNow(pb_Renderable.mesh, (!(pb_Renderable.transform != null)) ? Matrix4x4.identity : pb_Renderable.transform.localToWorldMatrix, i);
						}
					}
				}
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00013B58 File Offset: 0x00011F58
		private void OnDestroy()
		{
			foreach (pb_Renderable pb_Renderable in this.m_Renderables)
			{
				Object.DestroyImmediate(pb_Renderable);
			}
		}

		// Token: 0x04000128 RID: 296
		[SerializeField]
		private HashSet<pb_Renderable> m_Renderables = new HashSet<pb_Renderable>();

		// Token: 0x04000129 RID: 297
		private readonly HideFlags SceneCameraHideFlags = HideFlags.HideInHierarchy | HideFlags.DontSaveInEditor | HideFlags.NotEditable;
	}
}
