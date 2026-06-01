using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x02000025 RID: 37
	[Serializable]
	public class pb_Face
	{
		// Token: 0x06000093 RID: 147 RVA: 0x0000F3DD File Offset: 0x0000D7DD
		public pb_Face()
		{
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000F3EC File Offset: 0x0000D7EC
		public pb_Face(int[] i)
		{
			this.SetIndices(i);
			this._uv = new pb_UV();
			this._mat = pb_Constant.DefaultMaterial;
			this._smoothingGroup = 0;
			this.elementGroup = 0;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000F428 File Offset: 0x0000D828
		public pb_Face(int[] i, Material m, pb_UV u, int smoothingGroup, int textureGroup, int elementGroup, bool manualUV)
		{
			this.SetIndices(i);
			this._uv = new pb_UV(u);
			this._mat = m;
			this._smoothingGroup = smoothingGroup;
			this.textureGroup = textureGroup;
			this.elementGroup = elementGroup;
			this.manualUV = manualUV;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000F47C File Offset: 0x0000D87C
		public pb_Face(pb_Face face)
		{
			this._indices = new int[face.indices.Length];
			Array.Copy(face.indices, this._indices, face.indices.Length);
			this._uv = new pb_UV(face.uv);
			this._mat = face.material;
			this._smoothingGroup = face.smoothingGroup;
			this.textureGroup = face.textureGroup;
			this.elementGroup = face.elementGroup;
			this.manualUV = face.manualUV;
			this.RebuildCaches();
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000F518 File Offset: 0x0000D918
		public void CopyFrom(pb_Face other)
		{
			int num = ((other.indices != null) ? other.indices.Length : 0);
			this._indices = new int[num];
			Array.Copy(other.indices, this._indices, num);
			this._smoothingGroup = other.smoothingGroup;
			this._uv = new pb_UV(other.uv);
			this._mat = other.material;
			this.manualUV = other.manualUV;
			this.elementGroup = other.elementGroup;
			this.RebuildCaches();
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000098 RID: 152 RVA: 0x0000F5A4 File Offset: 0x0000D9A4
		public int[] indices
		{
			get
			{
				return this._indices;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000099 RID: 153 RVA: 0x0000F5AC File Offset: 0x0000D9AC
		public int[] distinctIndices
		{
			get
			{
				return (this._distinctIndices != null) ? this._distinctIndices : this.CacheDistinctIndices();
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600009A RID: 154 RVA: 0x0000F5CA File Offset: 0x0000D9CA
		public pb_Edge[] edges
		{
			get
			{
				return (this._edges != null) ? this._edges : this.CacheEdges();
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600009B RID: 155 RVA: 0x0000F5E8 File Offset: 0x0000D9E8
		// (set) Token: 0x0600009C RID: 156 RVA: 0x0000F5F0 File Offset: 0x0000D9F0
		public int smoothingGroup
		{
			get
			{
				return this._smoothingGroup;
			}
			set
			{
				this._smoothingGroup = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600009D RID: 157 RVA: 0x0000F5F9 File Offset: 0x0000D9F9
		// (set) Token: 0x0600009E RID: 158 RVA: 0x0000F601 File Offset: 0x0000DA01
		public Material material
		{
			get
			{
				return this._mat;
			}
			set
			{
				this._mat = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600009F RID: 159 RVA: 0x0000F60A File Offset: 0x0000DA0A
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x0000F612 File Offset: 0x0000DA12
		public pb_UV uv
		{
			get
			{
				return this._uv;
			}
			set
			{
				this._uv = value;
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000F61B File Offset: 0x0000DA1B
		[Obsolete("Use face.material property.")]
		public void SetMaterial(Material material)
		{
			this._mat = material;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000F624 File Offset: 0x0000DA24
		[Obsolete("Use face.uv property.")]
		public void SetUV(pb_UV uvs)
		{
			this._uv = uvs;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000F62D File Offset: 0x0000DA2D
		[Obsolete("Use face.smoothingGroup property.")]
		public void SetSmoothingGroup(int smoothing)
		{
			this._smoothingGroup = smoothing;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000F636 File Offset: 0x0000DA36
		public bool IsValid()
		{
			return this.indices.Length > 2;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000F644 File Offset: 0x0000DA44
		public Vector3[] GetDistinctVertices(Vector3[] verts)
		{
			int[] distinctIndices = this.distinctIndices;
			Vector3[] array = new Vector3[distinctIndices.Length];
			for (int i = 0; i < distinctIndices.Length; i++)
			{
				array[i] = verts[distinctIndices[i]];
			}
			return array;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000F690 File Offset: 0x0000DA90
		public int[] GetTriangle(int index)
		{
			if (index * 3 + 3 > this.indices.Length)
			{
				return null;
			}
			return new int[]
			{
				this.indices[index * 3],
				this.indices[index * 3 + 1],
				this.indices[index * 3 + 2]
			};
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000F6E4 File Offset: 0x0000DAE4
		public pb_Edge[] GetAllEdges()
		{
			pb_Edge[] array = new pb_Edge[this.indices.Length];
			for (int i = 0; i < this.indices.Length; i += 3)
			{
				array[i] = new pb_Edge(this.indices[i], this.indices[i + 1]);
				array[i + 1] = new pb_Edge(this.indices[i + 1], this.indices[i + 2]);
				array[i + 2] = new pb_Edge(this.indices[i + 2], this.indices[i]);
			}
			return array;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000F76D File Offset: 0x0000DB6D
		public void SetIndices(int[] i)
		{
			this._indices = i;
			this.RebuildCaches();
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000F77C File Offset: 0x0000DB7C
		public void ShiftIndices(int offset)
		{
			for (int i = 0; i < this._indices.Length; i++)
			{
				this._indices[i] += offset;
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000F7B4 File Offset: 0x0000DBB4
		public int SmallestIndexValue()
		{
			int num = this._indices[0];
			for (int i = 0; i < this._indices.Length; i++)
			{
				if (this._indices[i] < num)
				{
					num = this._indices[i];
				}
			}
			return num;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000F7FC File Offset: 0x0000DBFC
		public void ShiftIndicesToZero()
		{
			int num = this.SmallestIndexValue();
			for (int i = 0; i < this.indices.Length; i++)
			{
				this._indices[i] -= num;
			}
			for (int j = 0; j < this._distinctIndices.Length; j++)
			{
				this._distinctIndices[j] -= num;
			}
			for (int k = 0; k < this._edges.Length; k++)
			{
				this._edges[k].x -= num;
				this._edges[k].y -= num;
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000F8A7 File Offset: 0x0000DCA7
		public void ReverseIndices()
		{
			Array.Reverse(this._indices);
			this.RebuildCaches();
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000F8BA File Offset: 0x0000DCBA
		public void RebuildCaches()
		{
			this.CacheDistinctIndices();
			this.CacheEdges();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000F8CC File Offset: 0x0000DCCC
		private pb_Edge[] CacheEdges()
		{
			if (this._indices == null)
			{
				return null;
			}
			HashSet<pb_Edge> hashSet = new HashSet<pb_Edge>();
			List<pb_Edge> list = new List<pb_Edge>();
			for (int i = 0; i < this.indices.Length; i += 3)
			{
				pb_Edge pb_Edge = new pb_Edge(this.indices[i], this.indices[i + 1]);
				pb_Edge pb_Edge2 = new pb_Edge(this.indices[i + 1], this.indices[i + 2]);
				pb_Edge pb_Edge3 = new pb_Edge(this.indices[i + 2], this.indices[i]);
				if (!hashSet.Add(pb_Edge))
				{
					list.Add(pb_Edge);
				}
				if (!hashSet.Add(pb_Edge2))
				{
					list.Add(pb_Edge2);
				}
				if (!hashSet.Add(pb_Edge3))
				{
					list.Add(pb_Edge3);
				}
			}
			hashSet.ExceptWith(list);
			this._edges = hashSet.ToArray<pb_Edge>();
			return this._edges;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000F9AD File Offset: 0x0000DDAD
		private int[] CacheDistinctIndices()
		{
			if (this._indices == null)
			{
				return null;
			}
			this._distinctIndices = new HashSet<int>(this._indices).ToArray<int>();
			return this.distinctIndices;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000F9D8 File Offset: 0x0000DDD8
		public bool Contains(int[] triangle)
		{
			for (int i = 0; i < this.indices.Length; i += 3)
			{
				if (triangle.Contains(this.indices[i]) && triangle.Contains(this.indices[i + 1]) && triangle.Contains(this.indices[i + 2]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000FA40 File Offset: 0x0000DE40
		public static int[] AllTriangles(pb_Face[] q)
		{
			List<int> list = new List<int>(q.Length * 6);
			foreach (pb_Face pb_Face in q)
			{
				list.AddRange(pb_Face.indices);
			}
			return list.ToArray();
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000FA84 File Offset: 0x0000DE84
		public static int[] AllTriangles(List<pb_Face> q)
		{
			List<int> list = new List<int>(q.Count * 6);
			foreach (pb_Face pb_Face in q)
			{
				list.AddRange(pb_Face.indices);
			}
			return list.ToArray();
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000FAF4 File Offset: 0x0000DEF4
		public static int[] AllTrianglesDistinct(pb_Face[] q)
		{
			List<int> list = new List<int>();
			foreach (pb_Face pb_Face in q)
			{
				list.AddRange(pb_Face.distinctIndices);
			}
			return list.ToArray();
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000FB34 File Offset: 0x0000DF34
		public static List<int> AllTrianglesDistinct(List<pb_Face> f)
		{
			List<int> list = new List<int>();
			foreach (pb_Face pb_Face in f)
			{
				list.AddRange(pb_Face.distinctIndices);
			}
			return list;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000FB98 File Offset: 0x0000DF98
		public int[] ToQuad()
		{
			if (this.indices.Length != 6)
			{
				return null;
			}
			int[] array = new int[]
			{
				this.edges[0].x,
				this.edges[0].y,
				-1,
				-1
			};
			if (this.edges[1].x == array[1])
			{
				array[2] = this.edges[1].y;
			}
			else if (this.edges[2].x == array[1])
			{
				array[2] = this.edges[2].y;
			}
			else if (this.edges[3].x == array[1])
			{
				array[2] = this.edges[3].y;
			}
			if (this.edges[1].x == array[2])
			{
				array[3] = this.edges[1].y;
			}
			else if (this.edges[2].x == array[2])
			{
				array[3] = this.edges[2].y;
			}
			else if (this.edges[3].x == array[2])
			{
				array[3] = this.edges[3].y;
			}
			return array;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000FCD8 File Offset: 0x0000E0D8
		public static int MeshTriangles(pb_Face[] faces, out int[][] submeshes, out Material[] materials)
		{
			Dictionary<Material, List<pb_Face>> dictionary = new Dictionary<Material, List<pb_Face>>();
			int i;
			for (i = 0; i < faces.Length; i++)
			{
				if (faces[i] == null)
				{
					Debug.LogWarning("Null face found!  Skipping these triangles.");
				}
				else
				{
					Material material = faces[i].material ?? pb_Constant.UnityDefaultDiffuse;
					if (dictionary.ContainsKey(material))
					{
						dictionary[material].Add(faces[i]);
					}
					else
					{
						dictionary.Add(material, new List<pb_Face>(1) { faces[i] });
					}
				}
			}
			materials = new Material[dictionary.Count];
			submeshes = new int[materials.Length][];
			i = 0;
			foreach (KeyValuePair<Material, List<pb_Face>> keyValuePair in dictionary)
			{
				submeshes[i] = pb_Face.AllTriangles(keyValuePair.Value);
				materials[i] = keyValuePair.Key;
				i++;
			}
			return submeshes.Length;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000FDE8 File Offset: 0x0000E1E8
		public override string ToString()
		{
			if (this.indices.Length % 3 != 0)
			{
				return "Index count is not a multiple of 3.";
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.indices.Length; i += 3)
			{
				stringBuilder.Append("[");
				stringBuilder.Append(this.indices[i]);
				stringBuilder.Append(", ");
				stringBuilder.Append(this.indices[i + 1]);
				stringBuilder.Append(", ");
				stringBuilder.Append(this.indices[i + 2]);
				stringBuilder.Append("]");
				if (i < this.indices.Length - 3)
				{
					stringBuilder.Append(", ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000FEAC File Offset: 0x0000E2AC
		public string ToStringDetailed()
		{
			string text = string.Concat(new object[]
			{
				"index count: ",
				this._indices.Length,
				"\nmat name : ",
				this.material.name,
				"\nisManual : ",
				this.manualUV,
				"\nsmoothing group: ",
				this.smoothingGroup,
				"\n"
			});
			for (int i = 0; i < this.indices.Length; i += 3)
			{
				string text2 = text;
				text = string.Concat(new object[]
				{
					text2,
					"Tri ",
					i,
					": ",
					this._indices[i],
					", ",
					this._indices[i + 1],
					", ",
					this._indices[i + 2],
					"\n"
				});
			}
			text += "Distinct Indices:\n";
			for (int j = 0; j < this.distinctIndices.Length; j++)
			{
				text = text + this.distinctIndices[j] + ", ";
			}
			return text;
		}

		// Token: 0x04000104 RID: 260
		public const int MAX_SMOOTH_GROUPS = 24;

		// Token: 0x04000105 RID: 261
		[SerializeField]
		private int[] _indices;

		// Token: 0x04000106 RID: 262
		[SerializeField]
		private int[] _distinctIndices;

		// Token: 0x04000107 RID: 263
		[SerializeField]
		private pb_Edge[] _edges;

		// Token: 0x04000108 RID: 264
		[SerializeField]
		private int _smoothingGroup;

		// Token: 0x04000109 RID: 265
		[SerializeField]
		private pb_UV _uv;

		// Token: 0x0400010A RID: 266
		[SerializeField]
		private Material _mat;

		// Token: 0x0400010B RID: 267
		public bool manualUV;

		// Token: 0x0400010C RID: 268
		public int elementGroup;

		// Token: 0x0400010D RID: 269
		public int textureGroup = -1;
	}
}
