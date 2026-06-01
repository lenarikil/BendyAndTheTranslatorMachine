using System;
using System.Collections.Generic;
using UnityEngine;

namespace TMG.Core
{
	// Token: 0x020002D3 RID: 723
	public class AssetManager : TMGAbstractDisposable
	{
		// Token: 0x06001F80 RID: 8064 RVA: 0x000B27FC File Offset: 0x000B09FC
		public T GetSprite<T>(string lookupKey, string assetKey) where T : Object
		{
			int hashCode = assetKey.GetHashCode();
			if (!this.m_SpriteAssets.ContainsKey(hashCode))
			{
				this.m_SpriteAssets.Add(hashCode, Resources.LoadAll(lookupKey));
			}
			for (int i = 0; i < this.m_SpriteAssets[hashCode].Length; i++)
			{
				if (this.m_SpriteAssets[hashCode][i].name == assetKey)
				{
					return (T)((object)this.m_SpriteAssets[hashCode][i]);
				}
			}
			return default(T);
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x000B2884 File Offset: 0x000B0A84
		public T GetAsset<T>(string assetKey) where T : Object
		{
			int hashCode = assetKey.GetHashCode();
			if (!this.m_Assets.ContainsKey(hashCode))
			{
				this.m_Assets.Add(hashCode, Resources.Load<T>(assetKey));
			}
			return (T)((object)this.m_Assets[hashCode]);
		}

		// Token: 0x06001F82 RID: 8066 RVA: 0x000B28CE File Offset: 0x000B0ACE
		public T CreateAsset<T>(string assetKey) where T : Component
		{
			return Object.Instantiate<T>(this.GetAsset<T>(assetKey));
		}

		// Token: 0x06001F83 RID: 8067 RVA: 0x000B28DC File Offset: 0x000B0ADC
		public T[] GetAssets<T>(string assetKey) where T : Object
		{
			int hashCode = assetKey.GetHashCode();
			if (!this.m_AssetsLists.ContainsKey(hashCode))
			{
				Dictionary<int, Object[]> assetsLists = this.m_AssetsLists;
				int num = hashCode;
				Object[] array = Resources.LoadAll<T>(assetKey);
				assetsLists.Add(num, array);
			}
			return (T[])this.m_AssetsLists[hashCode];
		}

		// Token: 0x06001F84 RID: 8068 RVA: 0x000B2924 File Offset: 0x000B0B24
		protected override void OnDisposed()
		{
			if (this.m_Assets != null)
			{
				this.m_Assets.Clear();
				this.m_Assets = null;
			}
			if (this.m_AssetsLists != null)
			{
				this.m_AssetsLists.Clear();
				this.m_AssetsLists = null;
			}
			if (this.m_SpriteAssets != null)
			{
				this.m_SpriteAssets.Clear();
				this.m_SpriteAssets = null;
			}
			base.OnDisposed();
		}

		// Token: 0x04001AB5 RID: 6837
		private Dictionary<int, Object> m_Assets = new Dictionary<int, Object>();

		// Token: 0x04001AB6 RID: 6838
		private Dictionary<int, Object[]> m_AssetsLists = new Dictionary<int, Object[]>();

		// Token: 0x04001AB7 RID: 6839
		private Dictionary<int, Object[]> m_SpriteAssets = new Dictionary<int, Object[]>();
	}
}
