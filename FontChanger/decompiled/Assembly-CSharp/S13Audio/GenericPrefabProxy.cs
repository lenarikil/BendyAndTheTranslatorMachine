using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000264 RID: 612
	public class GenericPrefabProxy : MonoBehaviour
	{
		// Token: 0x06001A8A RID: 6794 RVA: 0x000883D3 File Offset: 0x000865D3
		private void Awake()
		{
			if (this.prefab == null)
			{
				return;
			}
			Object.Instantiate<GameObject>(this.prefab, base.transform).gameObject.name = this.prefab.name;
			Object.Destroy(this);
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x00088410 File Offset: 0x00086610
		private void OnDestroy()
		{
			this.prefab = null;
		}

		// Token: 0x040016A9 RID: 5801
		public GameObject prefab;
	}
}
