using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001DA RID: 474
[RequireComponent(typeof(BoxCollider))]
public class ChildDisablerTrigger : MonoBehaviour
{
	// Token: 0x06001422 RID: 5154 RVA: 0x0006DBAA File Offset: 0x0006BDAA
	private void Start()
	{
		this.GetChild(base.gameObject);
	}

	// Token: 0x06001423 RID: 5155 RVA: 0x0006DBB8 File Offset: 0x0006BDB8
	private void GetChild(GameObject go)
	{
		foreach (object obj in go.transform)
		{
			Transform transform = (Transform)obj;
			this.m_ChildObjects.Add(transform.gameObject);
			this.GetChild(transform.gameObject);
		}
	}

	// Token: 0x06001424 RID: 5156 RVA: 0x0006DC28 File Offset: 0x0006BE28
	private void OnTriggerEnter(Collider col)
	{
		foreach (GameObject gameObject in this.m_ChildObjects)
		{
			gameObject.SetActive(false);
		}
	}

	// Token: 0x06001425 RID: 5157 RVA: 0x0006DC7C File Offset: 0x0006BE7C
	private void OnTriggerExit(Collider col)
	{
		foreach (GameObject gameObject in this.m_ChildObjects)
		{
			gameObject.SetActive(true);
		}
	}

	// Token: 0x040012DC RID: 4828
	private List<GameObject> m_ChildObjects = new List<GameObject>();
}
