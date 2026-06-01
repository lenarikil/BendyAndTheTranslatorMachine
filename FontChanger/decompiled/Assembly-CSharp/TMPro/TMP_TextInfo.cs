using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x020002BD RID: 701
	[Serializable]
	public class TMP_TextInfo
	{
		// Token: 0x06001E84 RID: 7812 RVA: 0x000AE5C0 File Offset: 0x000AC7C0
		public TMP_TextInfo()
		{
			this.characterInfo = new TMP_CharacterInfo[8];
			this.wordInfo = new TMP_WordInfo[16];
			this.linkInfo = new TMP_LinkInfo[0];
			this.lineInfo = new TMP_LineInfo[2];
			this.pageInfo = new TMP_PageInfo[16];
			this.meshInfo = new TMP_MeshInfo[1];
		}

		// Token: 0x06001E85 RID: 7813 RVA: 0x000AE620 File Offset: 0x000AC820
		public TMP_TextInfo(TMP_Text textComponent)
		{
			this.textComponent = textComponent;
			this.characterInfo = new TMP_CharacterInfo[8];
			this.wordInfo = new TMP_WordInfo[4];
			this.linkInfo = new TMP_LinkInfo[0];
			this.lineInfo = new TMP_LineInfo[2];
			this.pageInfo = new TMP_PageInfo[16];
			this.meshInfo = new TMP_MeshInfo[1];
			this.meshInfo[0].mesh = textComponent.mesh;
			this.materialCount = 1;
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x000AE6A4 File Offset: 0x000AC8A4
		public void Clear()
		{
			this.characterCount = 0;
			this.spaceCount = 0;
			this.wordCount = 0;
			this.linkCount = 0;
			this.lineCount = 0;
			this.pageCount = 0;
			this.spriteCount = 0;
			for (int i = 0; i < this.meshInfo.Length; i++)
			{
				this.meshInfo[i].vertexCount = 0;
			}
		}

		// Token: 0x06001E87 RID: 7815 RVA: 0x000AE708 File Offset: 0x000AC908
		public void ClearMeshInfo(bool updateMesh)
		{
			for (int i = 0; i < this.meshInfo.Length; i++)
			{
				this.meshInfo[i].Clear(updateMesh);
			}
		}

		// Token: 0x06001E88 RID: 7816 RVA: 0x000AE73C File Offset: 0x000AC93C
		public void ClearAllMeshInfo()
		{
			for (int i = 0; i < this.meshInfo.Length; i++)
			{
				this.meshInfo[i].Clear(true);
			}
		}

		// Token: 0x06001E89 RID: 7817 RVA: 0x000AE770 File Offset: 0x000AC970
		public void ResetVertexLayout(bool isVolumetric)
		{
			for (int i = 0; i < this.meshInfo.Length; i++)
			{
				this.meshInfo[i].ResizeMeshInfo(0, isVolumetric);
			}
		}

		// Token: 0x06001E8A RID: 7818 RVA: 0x000AE7A4 File Offset: 0x000AC9A4
		public void ClearUnusedVertices(MaterialReference[] materials)
		{
			for (int i = 0; i < this.meshInfo.Length; i++)
			{
				int num = 0;
				this.meshInfo[i].ClearUnusedVertices(num);
			}
		}

		// Token: 0x06001E8B RID: 7819 RVA: 0x000AE7D8 File Offset: 0x000AC9D8
		public void ClearLineInfo()
		{
			if (this.lineInfo == null)
			{
				this.lineInfo = new TMP_LineInfo[2];
			}
			for (int i = 0; i < this.lineInfo.Length; i++)
			{
				this.lineInfo[i].characterCount = 0;
				this.lineInfo[i].spaceCount = 0;
				this.lineInfo[i].width = 0f;
				this.lineInfo[i].ascender = TMP_TextInfo.k_InfinityVectorNegative.x;
				this.lineInfo[i].descender = TMP_TextInfo.k_InfinityVectorPositive.x;
				this.lineInfo[i].lineExtents.min = TMP_TextInfo.k_InfinityVectorPositive;
				this.lineInfo[i].lineExtents.max = TMP_TextInfo.k_InfinityVectorNegative;
				this.lineInfo[i].maxAdvance = 0f;
			}
		}

		// Token: 0x06001E8C RID: 7820 RVA: 0x000AE8D0 File Offset: 0x000ACAD0
		public TMP_MeshInfo[] CopyMeshInfoVertexData()
		{
			if (this.m_CachedMeshInfo == null || this.m_CachedMeshInfo.Length != this.meshInfo.Length)
			{
				this.m_CachedMeshInfo = new TMP_MeshInfo[this.meshInfo.Length];
				for (int i = 0; i < this.m_CachedMeshInfo.Length; i++)
				{
					int num = this.meshInfo[i].vertices.Length;
					this.m_CachedMeshInfo[i].vertices = new Vector3[num];
					this.m_CachedMeshInfo[i].uvs0 = new Vector2[num];
					this.m_CachedMeshInfo[i].uvs2 = new Vector2[num];
					this.m_CachedMeshInfo[i].colors32 = new Color32[num];
				}
			}
			for (int j = 0; j < this.m_CachedMeshInfo.Length; j++)
			{
				int num2 = this.meshInfo[j].vertices.Length;
				if (this.m_CachedMeshInfo[j].vertices.Length != num2)
				{
					this.m_CachedMeshInfo[j].vertices = new Vector3[num2];
					this.m_CachedMeshInfo[j].uvs0 = new Vector2[num2];
					this.m_CachedMeshInfo[j].uvs2 = new Vector2[num2];
					this.m_CachedMeshInfo[j].colors32 = new Color32[num2];
				}
				Array.Copy(this.meshInfo[j].vertices, this.m_CachedMeshInfo[j].vertices, num2);
				Array.Copy(this.meshInfo[j].uvs0, this.m_CachedMeshInfo[j].uvs0, num2);
				Array.Copy(this.meshInfo[j].uvs2, this.m_CachedMeshInfo[j].uvs2, num2);
				Array.Copy(this.meshInfo[j].colors32, this.m_CachedMeshInfo[j].colors32, num2);
			}
			return this.m_CachedMeshInfo;
		}

		// Token: 0x06001E8D RID: 7821 RVA: 0x000AEAD8 File Offset: 0x000ACCD8
		public static void Resize<T>(ref T[] array, int size)
		{
			int num = ((size > 1024) ? (size + 256) : Mathf.NextPowerOfTwo(size));
			Array.Resize<T>(ref array, num);
		}

		// Token: 0x06001E8E RID: 7822 RVA: 0x000AEB04 File Offset: 0x000ACD04
		public static void Resize<T>(ref T[] array, int size, bool isBlockAllocated)
		{
			if (isBlockAllocated)
			{
				size = ((size > 1024) ? (size + 256) : Mathf.NextPowerOfTwo(size));
			}
			if (size == array.Length)
			{
				return;
			}
			Array.Resize<T>(ref array, size);
		}

		// Token: 0x04001A28 RID: 6696
		private static Vector2 k_InfinityVectorPositive = new Vector2(1000000f, 1000000f);

		// Token: 0x04001A29 RID: 6697
		private static Vector2 k_InfinityVectorNegative = new Vector2(-1000000f, -1000000f);

		// Token: 0x04001A2A RID: 6698
		public TMP_Text textComponent;

		// Token: 0x04001A2B RID: 6699
		public int characterCount;

		// Token: 0x04001A2C RID: 6700
		public int spriteCount;

		// Token: 0x04001A2D RID: 6701
		public int spaceCount;

		// Token: 0x04001A2E RID: 6702
		public int wordCount;

		// Token: 0x04001A2F RID: 6703
		public int linkCount;

		// Token: 0x04001A30 RID: 6704
		public int lineCount;

		// Token: 0x04001A31 RID: 6705
		public int pageCount;

		// Token: 0x04001A32 RID: 6706
		public int materialCount;

		// Token: 0x04001A33 RID: 6707
		public TMP_CharacterInfo[] characterInfo;

		// Token: 0x04001A34 RID: 6708
		public TMP_WordInfo[] wordInfo;

		// Token: 0x04001A35 RID: 6709
		public TMP_LinkInfo[] linkInfo;

		// Token: 0x04001A36 RID: 6710
		public TMP_LineInfo[] lineInfo;

		// Token: 0x04001A37 RID: 6711
		public TMP_PageInfo[] pageInfo;

		// Token: 0x04001A38 RID: 6712
		public TMP_MeshInfo[] meshInfo;

		// Token: 0x04001A39 RID: 6713
		private TMP_MeshInfo[] m_CachedMeshInfo;
	}
}
