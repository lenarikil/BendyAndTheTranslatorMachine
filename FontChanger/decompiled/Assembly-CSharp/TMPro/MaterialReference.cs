using System;
using System.Collections.Generic;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000276 RID: 630
	public struct MaterialReference
	{
		// Token: 0x06001B08 RID: 6920 RVA: 0x0008A2C0 File Offset: 0x000884C0
		public MaterialReference(int index, TMP_FontAsset fontAsset, TMP_SpriteAsset spriteAsset, Material material, float padding)
		{
			this.index = index;
			this.fontAsset = fontAsset;
			this.spriteAsset = spriteAsset;
			this.material = material;
			this.isDefaultMaterial = material.GetInstanceID() == fontAsset.material.GetInstanceID();
			this.isFallbackMaterial = false;
			this.fallbackMaterial = null;
			this.padding = padding;
			this.referenceCount = 0;
		}

		// Token: 0x06001B09 RID: 6921 RVA: 0x0008A328 File Offset: 0x00088528
		public static bool Contains(MaterialReference[] materialReferences, TMP_FontAsset fontAsset)
		{
			int instanceID = fontAsset.GetInstanceID();
			int num = 0;
			while (num < materialReferences.Length && materialReferences[num].fontAsset != null)
			{
				if (materialReferences[num].fontAsset.GetInstanceID() == instanceID)
				{
					return true;
				}
				num++;
			}
			return false;
		}

		// Token: 0x06001B0A RID: 6922 RVA: 0x0008A378 File Offset: 0x00088578
		public static int AddMaterialReference(Material material, TMP_FontAsset fontAsset, MaterialReference[] materialReferences, Dictionary<int, int> materialReferenceIndexLookup)
		{
			int instanceID = material.GetInstanceID();
			int num = 0;
			if (materialReferenceIndexLookup.TryGetValue(instanceID, out num))
			{
				return num;
			}
			num = materialReferenceIndexLookup.Count;
			materialReferenceIndexLookup[instanceID] = num;
			materialReferences[num].index = num;
			materialReferences[num].fontAsset = fontAsset;
			materialReferences[num].spriteAsset = null;
			materialReferences[num].material = material;
			materialReferences[num].isDefaultMaterial = instanceID == fontAsset.material.GetInstanceID();
			materialReferences[num].referenceCount = 0;
			return num;
		}

		// Token: 0x06001B0B RID: 6923 RVA: 0x0008A40C File Offset: 0x0008860C
		public static int AddMaterialReference(Material material, TMP_SpriteAsset spriteAsset, MaterialReference[] materialReferences, Dictionary<int, int> materialReferenceIndexLookup)
		{
			int instanceID = material.GetInstanceID();
			int num = 0;
			if (materialReferenceIndexLookup.TryGetValue(instanceID, out num))
			{
				return num;
			}
			num = materialReferenceIndexLookup.Count;
			materialReferenceIndexLookup[instanceID] = num;
			materialReferences[num].index = num;
			materialReferences[num].fontAsset = materialReferences[0].fontAsset;
			materialReferences[num].spriteAsset = spriteAsset;
			materialReferences[num].material = material;
			materialReferences[num].isDefaultMaterial = true;
			materialReferences[num].referenceCount = 0;
			return num;
		}

		// Token: 0x040016F0 RID: 5872
		public int index;

		// Token: 0x040016F1 RID: 5873
		public TMP_FontAsset fontAsset;

		// Token: 0x040016F2 RID: 5874
		public TMP_SpriteAsset spriteAsset;

		// Token: 0x040016F3 RID: 5875
		public Material material;

		// Token: 0x040016F4 RID: 5876
		public bool isDefaultMaterial;

		// Token: 0x040016F5 RID: 5877
		public bool isFallbackMaterial;

		// Token: 0x040016F6 RID: 5878
		public Material fallbackMaterial;

		// Token: 0x040016F7 RID: 5879
		public float padding;

		// Token: 0x040016F8 RID: 5880
		public int referenceCount;
	}
}
