using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x0200002D RID: 45
[CreateAssetMenu]
public class SetGameObjectStaticAsset : ScriptableObject
{
	// Token: 0x0600015C RID: 348 RVA: 0x000079FB File Offset: 0x00005BFB
	private void OnValidate()
	{
	}

	// Token: 0x0600015D RID: 349 RVA: 0x000079FD File Offset: 0x00005BFD
	public void SetStatic()
	{
		this.SetStaticValue(true);
	}

	// Token: 0x0600015E RID: 350 RVA: 0x00007A06 File Offset: 0x00005C06
	public void SetNonStatic()
	{
		this.SetStaticValue(false);
	}

	// Token: 0x0600015F RID: 351 RVA: 0x00007A10 File Offset: 0x00005C10
	protected void SetStaticValue(bool val)
	{
		this.isStatic = val;
		for (int i = this.prefabsToMakeStatic.Count - 1; i >= 0; i--)
		{
			if (this.prefabsToMakeStatic[i] == null)
			{
				this.prefabsToMakeStatic.RemoveAt(i);
			}
		}
		this.individualItemsToMakeStatic.Clear();
		foreach (GameObject gameObject in this.prefabsToMakeStatic)
		{
			this.CheckForStaticValiditiy(gameObject);
		}
		for (int j = 0; j < this.individualItemsToMakeStatic.Count; j++)
		{
			GameObject gameObject2 = this.individualItemsToMakeStatic[j];
			if (gameObject2)
			{
				if (val)
				{
					if (gameObject2.isStatic)
					{
						goto IL_010D;
					}
					MeshCollider component = gameObject2.GetComponent<MeshCollider>();
					if (component && !component.sharedMesh)
					{
						MeshFilter component2 = gameObject2.GetComponent<MeshFilter>();
						if (!component2.sharedMesh)
						{
							Debug.LogWarning("Missing mesh from Mesh Filter on prefab " + gameObject2.name);
						}
						else
						{
							component.sharedMesh = component2.sharedMesh;
						}
					}
				}
				gameObject2.isStatic = val;
			}
			IL_010D:;
		}
	}

	// Token: 0x06000160 RID: 352 RVA: 0x00007B54 File Offset: 0x00005D54
	public void ClearAllTags()
	{
		foreach (GameObject gameObject in this.prefabsToMakeStatic)
		{
			this.ClearTags(gameObject, true);
		}
	}

	// Token: 0x06000161 RID: 353 RVA: 0x00007BA8 File Offset: 0x00005DA8
	public void AssignAllTags()
	{
		foreach (GameObject gameObject in this.prefabsToMakeStatic)
		{
			this.AssignTags(gameObject, true);
		}
	}

	// Token: 0x06000162 RID: 354 RVA: 0x00007BFC File Offset: 0x00005DFC
	private void ClearTags(GameObject go, bool recurse = false)
	{
		if (recurse)
		{
			Transform[] componentsInChildren = go.GetComponentsInChildren<Transform>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.tag = "";
			}
			return;
		}
		go.tag = "";
	}

	// Token: 0x06000163 RID: 355 RVA: 0x00007C40 File Offset: 0x00005E40
	private void AssignTags(GameObject go, bool recurse = false)
	{
		foreach (SetGameObjectStaticAsset.NameToTag nameToTag in this.tagsToSet)
		{
			if (go.name.ToLower().Contains(nameToTag.name.ToLower()) && go.GetComponentInChildren<Collider>())
			{
				if (recurse)
				{
					Transform[] componentsInChildren = go.GetComponentsInChildren<Transform>(true);
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						componentsInChildren[i].gameObject.tag = nameToTag.tagName;
					}
				}
				else
				{
					go.tag = nameToTag.tagName;
				}
			}
		}
	}

	// Token: 0x06000164 RID: 356 RVA: 0x00007CF0 File Offset: 0x00005EF0
	private void CheckForStaticValiditiy(GameObject go)
	{
		if (go.GetComponent<Animator>())
		{
			return;
		}
		if (go.GetComponent<SwayProp>())
		{
			return;
		}
		if (go.GetComponent<CustomRotator>())
		{
			return;
		}
		if (go.GetComponent<Light>())
		{
			return;
		}
		if (go.GetComponent<LightController>())
		{
			return;
		}
		if (go.GetComponent<InteractableTrunk>())
		{
			return;
		}
		if (go.GetComponent<NotStaticMarker>())
		{
			return;
		}
		if (go.GetComponent<CH4SafeDoors>())
		{
			return;
		}
		if (go.GetComponent<Interactable>())
		{
			return;
		}
		if (go.GetComponent<Renderer>() && !this.individualItemsToMakeStatic.Contains(go))
		{
			this.individualItemsToMakeStatic.Add(go);
		}
		for (int i = 0; i < go.transform.childCount; i++)
		{
			this.CheckForStaticValiditiy(go.transform.GetChild(i).gameObject);
		}
	}

	// Token: 0x040000FD RID: 253
	[HideInInspector]
	public bool isStatic;

	// Token: 0x040000FE RID: 254
	public List<SetGameObjectStaticAsset.NameToTag> tagsToSet = new List<SetGameObjectStaticAsset.NameToTag>();

	// Token: 0x040000FF RID: 255
	[FormerlySerializedAs("itemsToMakeStatic")]
	public List<GameObject> prefabsToMakeStatic;

	// Token: 0x04000100 RID: 256
	[Header("Debugging")]
	[Tooltip("This list is auto-generated, please do not manually edit.")]
	public List<GameObject> individualItemsToMakeStatic = new List<GameObject>();

	// Token: 0x04000101 RID: 257
	public List<GameObject> oldInvididualItemsToMakeStatic = new List<GameObject>();

	// Token: 0x020004ED RID: 1261
	[Serializable]
	public class NameToTag
	{
		// Token: 0x0400205A RID: 8282
		[Tooltip("String that must exist in the prefab's name")]
		public string name;

		// Token: 0x0400205B RID: 8283
		[Tooltip("Tag that will be used if the above exists in the prefab's name")]
		public string tagName;
	}
}
