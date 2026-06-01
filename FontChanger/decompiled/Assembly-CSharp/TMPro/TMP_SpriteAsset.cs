using System;
using System.Collections.Generic;
using UnityEngine;

namespace TMPro
{
	// Token: 0x020002AA RID: 682
	public class TMP_SpriteAsset : TMP_Asset
	{
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06001D44 RID: 7492 RVA: 0x000A4749 File Offset: 0x000A2949
		public static TMP_SpriteAsset defaultSpriteAsset
		{
			get
			{
				if (TMP_SpriteAsset.m_defaultSpriteAsset == null)
				{
					TMP_SpriteAsset.m_defaultSpriteAsset = Resources.Load<TMP_SpriteAsset>("Sprite Assets/Default Sprite Asset");
				}
				return TMP_SpriteAsset.m_defaultSpriteAsset;
			}
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x000A476C File Offset: 0x000A296C
		private void OnEnable()
		{
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x000A476E File Offset: 0x000A296E
		private Material GetDefaultSpriteMaterial()
		{
			ShaderUtilities.GetShaderPropertyIDs();
			Material material = new Material(Shader.Find("TextMeshPro/Sprite"));
			material.SetTexture(ShaderUtilities.ID_MainTex, this.spriteSheet);
			material.hideFlags = HideFlags.HideInHierarchy;
			return material;
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x000A479C File Offset: 0x000A299C
		public int GetSpriteIndex(int hashCode)
		{
			for (int i = 0; i < this.spriteInfoList.Count; i++)
			{
				if (this.spriteInfoList[i].hashCode == hashCode)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x040018F6 RID: 6390
		public static TMP_SpriteAsset m_defaultSpriteAsset;

		// Token: 0x040018F7 RID: 6391
		public Texture spriteSheet;

		// Token: 0x040018F8 RID: 6392
		public List<TMP_Sprite> spriteInfoList;

		// Token: 0x040018F9 RID: 6393
		private List<Sprite> m_sprites;
	}
}
