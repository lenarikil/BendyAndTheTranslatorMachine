using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000027 RID: 39
public class ItemIDManager : MonoBehaviour
{
	// Token: 0x0600014C RID: 332 RVA: 0x00007760 File Offset: 0x00005960
	public int GetItemId(GameObject go)
	{
		int num = -1;
		foreach (ItemIDManager.ItemIdData itemIdData in this.itemIds)
		{
			num = Mathf.Max(num, itemIdData.GetIndex(go));
		}
		return num;
	}

	// Token: 0x040000FB RID: 251
	[SerializeField]
	private List<ItemIDManager.ItemIdData> itemIds = new List<ItemIDManager.ItemIdData>();

	// Token: 0x020004EA RID: 1258
	[Serializable]
	public class ItemIdData
	{
		// Token: 0x06002935 RID: 10549 RVA: 0x00101F7B File Offset: 0x0010017B
		public int GetIndex(GameObject go)
		{
			return this.sceneObjects.IndexOf(go);
		}

		// Token: 0x04002051 RID: 8273
		[Tooltip("Just a helper to remember what this set of items is all about.")]
		public string name;

		// Token: 0x04002052 RID: 8274
		[Tooltip("Leave empty if you want to manually add items to the Scene Objects list. Note that that is some black magic you are working with...")]
		public List<GameObject> prefabsToStore = new List<GameObject>();

		// Token: 0x04002053 RID: 8275
		[Header("Do Not Touch Under Pain Of Death. I'm Not Joking.")]
		public List<GameObject> sceneObjects = new List<GameObject>();
	}
}
