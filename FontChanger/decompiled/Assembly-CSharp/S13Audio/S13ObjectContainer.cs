using System;
using System.Collections.Generic;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x0200026B RID: 619
	public class S13ObjectContainer : MonoBehaviour
	{
		// Token: 0x06001AA5 RID: 6821 RVA: 0x00088A08 File Offset: 0x00086C08
		private void Awake()
		{
			foreach (GameObject gameObject in this.objectList)
			{
				if (!gameObject.Equals(null))
				{
					this.objectDictionary.Add(gameObject.name, gameObject);
				}
			}
			S13AudioManager.Instance.audioEvents.oc = this;
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x00088A80 File Offset: 0x00086C80
		public void Play(string objectName)
		{
			GameObject @object = this.GetObject(objectName);
			if (@object == null)
			{
				return;
			}
			S13AudioSource[] componentsInChildren = @object.GetComponentsInChildren<S13AudioSource>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].Play();
			}
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x00088ABC File Offset: 0x00086CBC
		public void Stop(string objectName)
		{
			GameObject @object = this.GetObject(objectName);
			if (@object == null)
			{
				return;
			}
			S13AudioSource[] componentsInChildren = @object.GetComponentsInChildren<S13AudioSource>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].Stop(false);
			}
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x00088AFC File Offset: 0x00086CFC
		public void Enable(string objectName)
		{
			GameObject @object = this.GetObject(objectName);
			if (@object == null)
			{
				return;
			}
			if (@object.activeInHierarchy)
			{
				return;
			}
			@object.SetActive(true);
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x00088B2C File Offset: 0x00086D2C
		public void Disable(string objectName)
		{
			GameObject @object = this.GetObject(objectName);
			if (@object == null)
			{
				return;
			}
			if (!@object.activeInHierarchy)
			{
				return;
			}
			@object.SetActive(false);
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x00088B5C File Offset: 0x00086D5C
		public void Destroy(string objectName, bool ignoreFades = true)
		{
			GameObject @object = this.GetObject(objectName);
			if (@object == null)
			{
				return;
			}
			foreach (S13AudioSource s13AudioSource in @object.GetComponentsInChildren<S13AudioSource>())
			{
				s13AudioSource.Stop(ignoreFades);
				S13AudioManager.Instance.PruneIDFromSoundBank(s13AudioSource.name);
			}
			this.objectDictionary.Remove(objectName);
			this.objectList.Remove(@object);
			Object.Destroy(@object);
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x00088BCC File Offset: 0x00086DCC
		private GameObject GetObject(string objectName)
		{
			if (this.objectDictionary.ContainsKey(objectName))
			{
				return this.objectDictionary[objectName];
			}
			return null;
		}

		// Token: 0x040016C4 RID: 5828
		public List<GameObject> objectList = new List<GameObject>();

		// Token: 0x040016C5 RID: 5829
		private Dictionary<string, GameObject> objectDictionary = new Dictionary<string, GameObject>();
	}
}
