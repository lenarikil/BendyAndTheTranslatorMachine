using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMG.Core;
using UnityEngine;

namespace TMG.AssetBundles
{
	// Token: 0x020002CB RID: 715
	public class AssetBundleManager : TMGAbstractDisposable
	{
		// Token: 0x140000C5 RID: 197
		// (add) Token: 0x06001EFF RID: 7935 RVA: 0x000B1430 File Offset: 0x000AF630
		// (remove) Token: 0x06001F00 RID: 7936 RVA: 0x000B1468 File Offset: 0x000AF668
		public event EventHandler OnLoaded;

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06001F01 RID: 7937 RVA: 0x000B149D File Offset: 0x000AF69D
		// (set) Token: 0x06001F02 RID: 7938 RVA: 0x000B14A5 File Offset: 0x000AF6A5
		public Dictionary<string, AssetBundle> AssetBundles { get; private set; }

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06001F03 RID: 7939 RVA: 0x000B14AE File Offset: 0x000AF6AE
		// (set) Token: 0x06001F04 RID: 7940 RVA: 0x000B14B6 File Offset: 0x000AF6B6
		public AssetBundle LoadedAssetBundle { get; private set; }

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06001F05 RID: 7941 RVA: 0x000B14BF File Offset: 0x000AF6BF
		// (set) Token: 0x06001F06 RID: 7942 RVA: 0x000B14C7 File Offset: 0x000AF6C7
		public bool HasAssetBundle { get; private set; }

		// Token: 0x06001F07 RID: 7943 RVA: 0x000B14D0 File Offset: 0x000AF6D0
		public AssetBundleManager()
		{
			Caching.ClearCache();
			this.AssetBundles = new Dictionary<string, AssetBundle>();
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x000B14E9 File Offset: 0x000AF6E9
		public IEnumerator GetAssetBundle(string assetBundleName)
		{
			this.HasAssetBundle = false;
			AssetBundleCreateRequest assetBundleRequest = AssetBundle.LoadFromFileAsync(Path.Combine(Application.streamingAssetsPath, assetBundleName));
			yield return assetBundleRequest;
			this.LoadedAssetBundle = assetBundleRequest.assetBundle;
			if (this.LoadedAssetBundle == null)
			{
				this.HasAssetBundle = false;
			}
			else if (!this.AssetBundles.ContainsKey(assetBundleName))
			{
				this.AssetBundles.Add(assetBundleName, this.LoadedAssetBundle);
				this.HasAssetBundle = true;
			}
			this.OnLoaded.Send(this);
			yield break;
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x000B14FF File Offset: 0x000AF6FF
		protected override void OnDisposed()
		{
			base.OnDisposed();
		}
	}
}
