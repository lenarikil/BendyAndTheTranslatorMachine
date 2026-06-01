using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x02000035 RID: 53
	public static class pb_Object_Utility
	{
		// Token: 0x0600019E RID: 414 RVA: 0x00016790 File Offset: 0x00014B90
		public static Vector3[] VerticesInWorldSpace(this pb_Object pb)
		{
			Vector3[] array = new Vector3[pb.vertices.Length];
			Array.Copy(pb.vertices, array, array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = pb.transform.TransformPoint(array[i]);
			}
			return array;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x000167F4 File Offset: 0x00014BF4
		public static Vector3[] VerticesInWorldSpace(this pb_Object pb, int[] indices)
		{
			if (indices == null)
			{
				Debug.LogWarning("indices == null -> VerticesInWorldSpace");
			}
			Vector3[] array = pb.vertices.ValuesWithIndices<Vector3>(indices);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = pb.transform.TransformPoint(array[i]);
			}
			return array;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00016856 File Offset: 0x00014C56
		public static void TranslateVertices_World(this pb_Object pb, int[] selectedTriangles, Vector3 offset)
		{
			pb.TranslateVertices_World(selectedTriangles, offset, 0f, false, null);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00016868 File Offset: 0x00014C68
		public static void TranslateVertices_World(this pb_Object pb, int[] selectedTriangles, Vector3 offset, float snapValue, bool snapAxisOnly, Dictionary<int, int> lookup)
		{
			int[] array = ((lookup == null) ? pb.sharedIndices.AllIndicesWithValues(selectedTriangles).ToArray<int>() : pb.sharedIndices.AllIndicesWithValues(lookup, selectedTriangles).ToArray<int>());
			Matrix4x4 worldToLocalMatrix = pb.transform.worldToLocalMatrix;
			Vector3 vector = worldToLocalMatrix * offset;
			Vector3[] vertices = pb.vertices;
			if (Mathf.Abs(snapValue) > Mathf.Epsilon)
			{
				Matrix4x4 localToWorldMatrix = pb.transform.localToWorldMatrix;
				Vector3 vector2 = Vector3.zero;
				Vector3 vector3 = ((!snapAxisOnly) ? Vector3.one : offset.ToMask(0.0001f));
				for (int i = 0; i < array.Length; i++)
				{
					vector2 = localToWorldMatrix.MultiplyPoint3x4(vertices[array[i]] + vector);
					vertices[array[i]] = worldToLocalMatrix.MultiplyPoint3x4(pb_Snap.SnapValue(vector2, snapValue * vector3));
				}
			}
			else
			{
				for (int i = 0; i < array.Length; i++)
				{
					vertices[array[i]] += vector;
				}
			}
			pb.SetVertices(vertices);
			pb.msh.vertices = vertices;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x000169B0 File Offset: 0x00014DB0
		public static void TranslateVertices(this pb_Object pb, int[] selectedTriangles, Vector3 offset)
		{
			int[] array = pb.sharedIndices.AllIndicesWithValues(selectedTriangles).ToArray<int>();
			Vector3[] vertices = pb.vertices;
			for (int i = 0; i < array.Length; i++)
			{
				vertices[array[i]] += offset;
			}
			pb.SetVertices(vertices);
			pb.msh.vertices = vertices;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00016A1C File Offset: 0x00014E1C
		public static void SetSharedVertexPosition(this pb_Object pb, int sharedIndex, Vector3 position)
		{
			Vector3[] vertices = pb.vertices;
			int[] array = pb.sharedIndices[sharedIndex].array;
			for (int i = 0; i < array.Length; i++)
			{
				vertices[array[i]] = position;
			}
			pb.SetVertices(vertices);
			pb.msh.vertices = vertices;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00016A74 File Offset: 0x00014E74
		public static void SetSharedVertexValues(this pb_Object pb, int sharedIndex, pb_Vertex vertex)
		{
			pb_Vertex[] vertices = pb_Vertex.GetVertices(pb, null);
			int[] array = pb.sharedIndices[sharedIndex].array;
			for (int i = 0; i < array.Length; i++)
			{
				vertices[array[i]] = vertex;
			}
			pb.SetVertices(vertices, false);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00016ABC File Offset: 0x00014EBC
		public static bool FaceWithTriangle(this pb_Object pb, int[] tri, out pb_Face face)
		{
			for (int i = 0; i < pb.faces.Length; i++)
			{
				if (pb.faces[i].Contains(tri))
				{
					face = pb.faces[i];
					return true;
				}
			}
			face = null;
			return false;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00016B08 File Offset: 0x00014F08
		public static bool FaceWithTriangle(this pb_Object pb, int[] tri, out int face)
		{
			for (int i = 0; i < pb.faces.Length; i++)
			{
				if (pb.faces[i].Contains(tri))
				{
					face = i;
					return true;
				}
			}
			face = -1;
			return false;
		}
	}
}
