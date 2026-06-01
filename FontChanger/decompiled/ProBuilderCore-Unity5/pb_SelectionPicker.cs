using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x0200003B RID: 59
	public static class pb_SelectionPicker
	{
		// Token: 0x060001DD RID: 477 RVA: 0x00018164 File Offset: 0x00016564
		public static Dictionary<pb_Object, HashSet<pb_Face>> PickFacesInRect(Camera camera, Rect pickerRect, IEnumerable<pb_Object> selection, int renderTextureWidth = -1, int renderTextureHeight = -1)
		{
			Dictionary<uint, pb_Tuple<pb_Object, pb_Face>> dictionary;
			Texture2D texture2D = pb_SelectionPicker.RenderSelectionPickerTexture(camera, selection, out dictionary, renderTextureWidth, renderTextureHeight);
			Color32[] pixels = texture2D.GetPixels32();
			int num = Math.Max(0, Mathf.FloorToInt(pickerRect.x));
			int num2 = Math.Max(0, Mathf.FloorToInt((float)texture2D.height - pickerRect.y - pickerRect.height));
			int width = texture2D.width;
			int height = texture2D.height;
			int num3 = Mathf.FloorToInt(pickerRect.width);
			int num4 = Mathf.FloorToInt(pickerRect.height);
			Object.DestroyImmediate(texture2D);
			Dictionary<pb_Object, HashSet<pb_Face>> dictionary2 = new Dictionary<pb_Object, HashSet<pb_Face>>();
			HashSet<pb_Face> hashSet = null;
			HashSet<uint> hashSet2 = new HashSet<uint>();
			for (int i = num2; i < Math.Min(num2 + num4, height); i++)
			{
				for (int j = num; j < Math.Min(num + num3, width); j++)
				{
					uint num5 = pb_SelectionPicker.DecodeRGBA(pixels[i * width + j]);
					pb_Tuple<pb_Object, pb_Face> pb_Tuple;
					if (hashSet2.Add(num5) && dictionary.TryGetValue(num5, out pb_Tuple))
					{
						if (dictionary2.TryGetValue(pb_Tuple.Item1, out hashSet))
						{
							hashSet.Add(pb_Tuple.Item2);
						}
						else
						{
							dictionary2.Add(pb_Tuple.Item1, new HashSet<pb_Face> { pb_Tuple.Item2 });
						}
					}
				}
			}
			return dictionary2;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x000182CC File Offset: 0x000166CC
		public static Dictionary<pb_Object, HashSet<int>> PickVerticesInRect(Camera camera, Rect pickerRect, IEnumerable<pb_Object> selection, int renderTextureWidth = -1, int renderTextureHeight = -1)
		{
			Dictionary<uint, pb_Tuple<pb_Object, int>> dictionary;
			Texture2D texture2D = pb_SelectionPicker.RenderSelectionPickerTexture(camera, selection, out dictionary, renderTextureWidth, renderTextureHeight);
			Color32[] pixels = texture2D.GetPixels32();
			int num = Math.Max(0, Mathf.FloorToInt(pickerRect.x));
			int num2 = Math.Max(0, Mathf.FloorToInt((float)texture2D.height - pickerRect.y - pickerRect.height));
			int width = texture2D.width;
			int height = texture2D.height;
			int num3 = Mathf.FloorToInt(pickerRect.width);
			int num4 = Mathf.FloorToInt(pickerRect.height);
			Object.DestroyImmediate(texture2D);
			Dictionary<pb_Object, HashSet<int>> dictionary2 = new Dictionary<pb_Object, HashSet<int>>();
			HashSet<int> hashSet = null;
			HashSet<uint> hashSet2 = new HashSet<uint>();
			for (int i = num2; i < Math.Min(num2 + num4, height); i++)
			{
				for (int j = num; j < Math.Min(num + num3, width); j++)
				{
					uint num5 = pb_SelectionPicker.DecodeRGBA(pixels[i * width + j]);
					pb_Tuple<pb_Object, int> pb_Tuple;
					if (hashSet2.Add(num5) && dictionary.TryGetValue(num5, out pb_Tuple))
					{
						if (dictionary2.TryGetValue(pb_Tuple.Item1, out hashSet))
						{
							hashSet.Add(pb_Tuple.Item2);
						}
						else
						{
							dictionary2.Add(pb_Tuple.Item1, new HashSet<int> { pb_Tuple.Item2 });
						}
					}
				}
			}
			return dictionary2;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00018434 File Offset: 0x00016834
		public static Texture2D RenderSelectionPickerTexture(Camera camera, IEnumerable<pb_Object> selection, out Dictionary<uint, pb_Tuple<pb_Object, pb_Face>> map, int width = -1, int height = -1)
		{
			List<GameObject> list = pb_SelectionPicker.GenerateFaceDepthTestMeshes(selection, out map);
			Texture2D texture2D = pb_SelectionPicker.RenderWithReplacementShader(camera, pb_Constant.SelectionPickerShader, "ProBuilderPicker", width, height);
			foreach (GameObject gameObject in list)
			{
				Object.DestroyImmediate(gameObject.GetComponent<MeshFilter>().sharedMesh);
				Object.DestroyImmediate(gameObject);
			}
			return texture2D;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x000184B8 File Offset: 0x000168B8
		public static Texture2D RenderSelectionPickerTexture(Camera camera, IEnumerable<pb_Object> selection, out Dictionary<uint, pb_Tuple<pb_Object, int>> map, int width = -1, int height = -1)
		{
			List<GameObject> list = pb_SelectionPicker.GenerateVertexDepthTestMeshes(selection, out map);
			Texture2D texture2D = pb_SelectionPicker.RenderWithReplacementShader(camera, pb_Constant.SelectionPickerShader, "ProBuilderPicker", width, height);
			foreach (GameObject gameObject in list)
			{
				Object.DestroyImmediate(gameObject.GetComponent<MeshFilter>().sharedMesh);
				Object.DestroyImmediate(gameObject);
			}
			return texture2D;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0001853C File Offset: 0x0001693C
		public static List<GameObject> GenerateFaceDepthTestMeshes(IEnumerable<pb_Object> selection, out Dictionary<uint, pb_Tuple<pb_Object, pb_Face>> map)
		{
			List<GameObject> list = new List<GameObject>();
			map = new Dictionary<uint, pb_Tuple<pb_Object, pb_Face>>();
			uint num = 0U;
			foreach (pb_Object pb_Object in selection)
			{
				GameObject gameObject = new GameObject();
				gameObject.name = pb_Object.name + " (Face Depth Test)";
				gameObject.transform.position = pb_Object.transform.position;
				gameObject.transform.localRotation = pb_Object.transform.localRotation;
				gameObject.transform.localScale = pb_Object.transform.localScale;
				Mesh mesh = new Mesh();
				mesh.vertices = pb_Object.vertices;
				mesh.triangles = pb_Object.faces.SelectMany<pb_Face, int>((pb_Face x) => x.indices).ToArray<int>();
				Color32[] array = new Color32[mesh.vertexCount];
				foreach (pb_Face pb_Face in pb_Object.faces)
				{
					Color32 color = pb_SelectionPicker.EncodeRGBA(num++);
					map.Add(pb_SelectionPicker.DecodeRGBA(color), new pb_Tuple<pb_Object, pb_Face>(pb_Object, pb_Face));
					for (int j = 0; j < pb_Face.distinctIndices.Length; j++)
					{
						array[pb_Face.distinctIndices[j]] = color;
					}
				}
				mesh.colors32 = array;
				try
				{
					gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
					gameObject.AddComponent<MeshRenderer>().sharedMaterial = pb_Constant.FacePickerMaterial;
				}
				catch
				{
					Debug.LogWarning("Could not find shader `pb_FacePicker.shader`.  Please re-import ProBuilder to fix!");
				}
				list.Add(gameObject);
			}
			return list;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0001873C File Offset: 0x00016B3C
		private static List<GameObject> GenerateVertexDepthTestMeshes(IEnumerable<pb_Object> selection, out Dictionary<uint, pb_Tuple<pb_Object, int>> map)
		{
			List<GameObject> list = new List<GameObject>();
			map = new Dictionary<uint, pb_Tuple<pb_Object, int>>();
			Color32 color = new Color32(0, 0, 0, byte.MaxValue);
			uint num = 2U;
			foreach (pb_Object pb_Object in selection)
			{
				GameObject gameObject = pbUtil.EmptyGameObjectWithTransform(pb_Object.transform);
				gameObject.name = pb_Object.name + "  (Depth Mask)";
				Mesh mesh = new Mesh();
				mesh.vertices = pb_Object.vertices;
				mesh.triangles = pb_Object.faces.SelectMany<pb_Face, int>((pb_Face x) => x.indices).ToArray<int>();
				mesh.colors32 = pbUtil.Fill<Color32>(color, pb_Object.vertexCount);
				gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
				gameObject.AddComponent<MeshRenderer>().sharedMaterial = pb_Constant.FacePickerMaterial;
				list.Add(gameObject);
				GameObject gameObject2 = pbUtil.EmptyGameObjectWithTransform(pb_Object.transform);
				gameObject2.name = pb_Object.name + "  (Vertex Billboards)";
				gameObject2.AddComponent<MeshFilter>().sharedMesh = pb_SelectionPicker.BuildVertexMesh(pb_Object, map, ref num);
				gameObject2.AddComponent<MeshRenderer>().sharedMaterial = pb_Constant.VertexPickerMaterial;
				list.Add(gameObject2);
			}
			return list;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x000188B4 File Offset: 0x00016CB4
		private static Mesh BuildVertexMesh(pb_Object pb, Dictionary<uint, pb_Tuple<pb_Object, int>> map, ref uint index)
		{
			int num = Math.Min(pb.sharedIndices.Length, 16382);
			Vector3[] array = new Vector3[num * 4];
			Vector2[] array2 = new Vector2[num * 4];
			Vector2[] array3 = new Vector2[num * 4];
			Color[] array4 = new Color[num * 4];
			int[] array5 = new int[num * 6];
			int num2 = 0;
			int num3 = 0;
			Vector3 up = Vector3.up;
			Vector3 right = Vector3.right;
			for (int i = 0; i < num; i++)
			{
				Vector3 vector = pb.vertices[pb.sharedIndices[i][0]];
				array[num3] = vector;
				array[num3 + 1] = vector;
				array[num3 + 2] = vector;
				array[num3 + 3] = vector;
				array2[num3] = Vector3.zero;
				array2[num3 + 1] = Vector3.right;
				array2[num3 + 2] = Vector3.up;
				array2[num3 + 3] = Vector3.one;
				array3[num3] = -up - right;
				array3[num3 + 1] = -up + right;
				array3[num3 + 2] = up - right;
				array3[num3 + 3] = up + right;
				array5[num2] = num3;
				array5[num2 + 1] = num3 + 1;
				array5[num2 + 2] = num3 + 2;
				array5[num2 + 3] = num3 + 1;
				array5[num2 + 4] = num3 + 3;
				array5[num2 + 5] = num3 + 2;
				Color32 color = pb_SelectionPicker.EncodeRGBA(index);
				uint num4;
				index = (num4 = index) + 1U;
				map.Add(num4, new pb_Tuple<pb_Object, int>(pb, i));
				array4[num3] = color;
				array4[num3 + 1] = color;
				array4[num3 + 2] = color;
				array4[num3 + 3] = color;
				num3 += 4;
				num2 += 6;
			}
			return new Mesh
			{
				name = "Vertex Billboard",
				vertices = array,
				uv = array2,
				uv2 = array3,
				colors = array4,
				triangles = array5
			};
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00018B74 File Offset: 0x00016F74
		public static uint DecodeRGBA(Color32 color)
		{
			uint r = (uint)color.r;
			uint g = (uint)color.g;
			uint b = (uint)color.b;
			if (BitConverter.IsLittleEndian)
			{
				return (r << 16) | (g << 8) | b;
			}
			return (r << 24) | (g << 16) | (b << 8);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00018BBC File Offset: 0x00016FBC
		public static Color32 EncodeRGBA(uint hash)
		{
			if (BitConverter.IsLittleEndian)
			{
				return new Color32((byte)((hash >> 16) & 255U), (byte)((hash >> 8) & 255U), (byte)(hash & 255U), byte.MaxValue);
			}
			return new Color32((byte)((hash >> 24) & 255U), (byte)((hash >> 16) & 255U), (byte)((hash >> 8) & 255U), byte.MaxValue);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00018C28 File Offset: 0x00017028
		public static Texture2D RenderWithReplacementShader(Camera camera, Shader shader, string tag, int width = -1, int height = -1)
		{
			bool flag = width < 0 || height < 0;
			int num = ((!flag) ? width : ((int)camera.pixelRect.width));
			int num2 = ((!flag) ? height : ((int)camera.pixelRect.height));
			GameObject gameObject = new GameObject();
			Camera camera2 = gameObject.AddComponent<Camera>();
			camera2.CopyFrom(camera);
			camera2.renderingPath = RenderingPath.Forward;
			camera2.enabled = false;
			camera2.clearFlags = CameraClearFlags.Color;
			camera2.backgroundColor = Color.white;
			RenderTexture temporary = RenderTexture.GetTemporary(num, num2, 16, RenderTextureFormat.Default, RenderTextureReadWrite.Linear, 1);
			camera2.targetTexture = temporary;
			camera2.RenderWithShader(shader, tag);
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = temporary;
			Texture2D texture2D = new Texture2D(num, num2);
			texture2D.ReadPixels(new Rect(0f, 0f, (float)num, (float)num2), 0, 0);
			texture2D.Apply();
			RenderTexture.active = active;
			RenderTexture.ReleaseTemporary(temporary);
			Object.DestroyImmediate(gameObject);
			return texture2D;
		}
	}
}
