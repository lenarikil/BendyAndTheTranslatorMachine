using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace I2.Loc
{
	// Token: 0x020004C4 RID: 1220
	public class ResourceManager : MonoBehaviour
	{
		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x060027FD RID: 10237 RVA: 0x000FB9E0 File Offset: 0x000F9BE0
		public static ResourceManager pInstance
		{
			get
			{
				bool flag = ResourceManager.mInstance == null;
				if (ResourceManager.mInstance == null)
				{
					ResourceManager.mInstance = (ResourceManager)Object.FindObjectOfType(typeof(ResourceManager));
				}
				if (ResourceManager.mInstance == null)
				{
					GameObject gameObject = new GameObject("I2ResourceManager", new Type[] { typeof(ResourceManager) });
					gameObject.hideFlags |= HideFlags.HideAndDontSave;
					ResourceManager.mInstance = gameObject.GetComponent<ResourceManager>();
					SceneManager.sceneLoaded += ResourceManager.MyOnLevelWasLoaded;
				}
				if (flag && Application.isPlaying)
				{
					Object.DontDestroyOnLoad(ResourceManager.mInstance.gameObject);
				}
				return ResourceManager.mInstance;
			}
		}

		// Token: 0x060027FE RID: 10238 RVA: 0x000FBA91 File Offset: 0x000F9C91
		public static void MyOnLevelWasLoaded(Scene scene, LoadSceneMode mode)
		{
			ResourceManager.pInstance.CleanResourceCache();
			LocalizationManager.UpdateSources();
		}

		// Token: 0x060027FF RID: 10239 RVA: 0x000FBAA4 File Offset: 0x000F9CA4
		public T GetAsset<T>(string Name) where T : Object
		{
			T t = this.FindAsset(Name) as T;
			if (t != null)
			{
				return t;
			}
			return this.LoadFromResources<T>(Name);
		}

		// Token: 0x06002800 RID: 10240 RVA: 0x000FBADC File Offset: 0x000F9CDC
		private Object FindAsset(string Name)
		{
			if (this.Assets != null)
			{
				int i = 0;
				int num = this.Assets.Length;
				while (i < num)
				{
					if (this.Assets[i] != null && this.Assets[i].name == Name)
					{
						return this.Assets[i];
					}
					i++;
				}
			}
			return null;
		}

		// Token: 0x06002801 RID: 10241 RVA: 0x000FBB35 File Offset: 0x000F9D35
		public bool HasAsset(Object Obj)
		{
			return this.Assets != null && Array.IndexOf<Object>(this.Assets, Obj) >= 0;
		}

		// Token: 0x06002802 RID: 10242 RVA: 0x000FBB54 File Offset: 0x000F9D54
		public T LoadFromResources<T>(string Path) where T : Object
		{
			T t;
			try
			{
				Object @object;
				if (string.IsNullOrEmpty(Path))
				{
					t = default(T);
					t = t;
				}
				else if (this.mResourcesCache.TryGetValue(Path, out @object) && @object != null)
				{
					t = @object as T;
				}
				else
				{
					T t2 = default(T);
					if (Path.EndsWith("]", StringComparison.OrdinalIgnoreCase))
					{
						int num = Path.LastIndexOf("[", StringComparison.OrdinalIgnoreCase);
						int num2 = Path.Length - num - 2;
						string text = Path.Substring(num + 1, num2);
						Path = Path.Substring(0, num);
						T[] array = Resources.LoadAll<T>(Path);
						int i = 0;
						int num3 = array.Length;
						while (i < num3)
						{
							if (array[i].name.Equals(text))
							{
								t2 = array[i];
								break;
							}
							i++;
						}
					}
					else
					{
						t2 = Resources.Load(Path, typeof(T)) as T;
					}
					if (t2 == null)
					{
						t2 = this.LoadFromBundle<T>(Path);
					}
					if (t2 != null)
					{
						this.mResourcesCache[Path] = t2;
					}
					t = t2;
				}
			}
			catch (Exception ex)
			{
				Debug.LogErrorFormat("Unable to load {0} '{1}'\nERROR: {2}", new object[]
				{
					typeof(T),
					Path,
					ex.ToString()
				});
				t = default(T);
			}
			return t;
		}

		// Token: 0x06002803 RID: 10243 RVA: 0x000FBCE0 File Offset: 0x000F9EE0
		public T LoadFromBundle<T>(string path) where T : Object
		{
			int i = 0;
			int count = this.mBundleManagers.Count;
			while (i < count)
			{
				if (this.mBundleManagers[i] != null)
				{
					T t = this.mBundleManagers[i].LoadFromBundle(path, typeof(T)) as T;
					if (t != null)
					{
						return t;
					}
				}
				i++;
			}
			return default(T);
		}

		// Token: 0x06002804 RID: 10244 RVA: 0x000FBD53 File Offset: 0x000F9F53
		public void CleanResourceCache()
		{
			this.mResourcesCache.Clear();
			Resources.UnloadUnusedAssets();
			base.CancelInvoke();
		}

		// Token: 0x04001F8E RID: 8078
		private static ResourceManager mInstance;

		// Token: 0x04001F8F RID: 8079
		public List<IResourceManager_Bundles> mBundleManagers = new List<IResourceManager_Bundles>();

		// Token: 0x04001F90 RID: 8080
		public Object[] Assets;

		// Token: 0x04001F91 RID: 8081
		private readonly Dictionary<string, Object> mResourcesCache = new Dictionary<string, Object>(StringComparer.Ordinal);
	}
}
