using System;
using System.Collections;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x020001B2 RID: 434
public class PoolingManager : TMGMonoBehaviour
{
	// Token: 0x06001319 RID: 4889 RVA: 0x0006995C File Offset: 0x00067B5C
	public GameObject GetFromPool(string prefab)
	{
		int hashCode = prefab.GetHashCode();
		if (!this.m_PooledObjects.ContainsKey(hashCode))
		{
			this.m_PooledObjects.Add(hashCode, new List<GameObject>());
		}
		if (this.m_PooledObjects[hashCode].Count <= 0)
		{
			this.m_PooledObjects[hashCode].Add(Object.Instantiate<GameObject>(GameManager.Instance.AssetManager.GetAsset<GameObject>(prefab)));
		}
		GameObject gameObject = this.m_PooledObjects[hashCode][0];
		this.m_PooledObjects[hashCode].Remove(gameObject);
		gameObject.SetActive(true);
		base.StartCoroutine(this.DelayPooling(hashCode, gameObject));
		return gameObject;
	}

	// Token: 0x0600131A RID: 4890 RVA: 0x00069A06 File Offset: 0x00067C06
	private IEnumerator DelayPooling(int hashID, GameObject go)
	{
		yield return new WaitForSeconds(15f);
		while (GameManager.Instance.isPaused)
		{
			yield return null;
		}
		yield return new WaitForEndOfFrame();
		this.SendToPool(hashID, go);
		yield break;
	}

	// Token: 0x0600131B RID: 4891 RVA: 0x00069A24 File Offset: 0x00067C24
	private void SendToPool(int hashID, GameObject go)
	{
		if (!go)
		{
			return;
		}
		go.SetActive(false);
		if (!this.m_PooledObjects.ContainsKey(hashID))
		{
			this.m_PooledObjects.Add(hashID, new List<GameObject>());
		}
		this.m_PooledObjects[hashID].Add(go);
		go.transform.SetParent(base.transform);
	}

	// Token: 0x0600131C RID: 4892 RVA: 0x00069A83 File Offset: 0x00067C83
	protected override void OnDisposed()
	{
		base.StopAllCoroutines();
		if (this.m_PooledObjects != null)
		{
			this.m_PooledObjects.Clear();
			this.m_PooledObjects = null;
		}
		base.OnDisposed();
	}

	// Token: 0x04001211 RID: 4625
	private Dictionary<int, List<GameObject>> m_PooledObjects = new Dictionary<int, List<GameObject>>();
}
