using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000486 RID: 1158
	public class RegisterBundlesManager : MonoBehaviour, IResourceManager_Bundles
	{
		// Token: 0x06002608 RID: 9736 RVA: 0x000EE9E6 File Offset: 0x000ECBE6
		public void OnEnable()
		{
			if (!ResourceManager.pInstance.mBundleManagers.Contains(this))
			{
				ResourceManager.pInstance.mBundleManagers.Add(this);
			}
		}

		// Token: 0x06002609 RID: 9737 RVA: 0x000EEA0A File Offset: 0x000ECC0A
		public void OnDisable()
		{
			ResourceManager.pInstance.mBundleManagers.Remove(this);
		}

		// Token: 0x0600260A RID: 9738 RVA: 0x000EEA20 File Offset: 0x000ECC20
		public T LoadFromBundle<T>(string path) where T : Object
		{
			return default(T);
		}

		// Token: 0x0600260B RID: 9739 RVA: 0x000EEA36 File Offset: 0x000ECC36
		public Object LoadFromBundle(string path, Type assetType)
		{
			return null;
		}
	}
}
