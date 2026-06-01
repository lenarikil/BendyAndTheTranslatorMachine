using System;
using System.Collections.Generic;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x0200026C RID: 620
	public class S13Switch : MonoBehaviour
	{
		// Token: 0x06001AAD RID: 6829 RVA: 0x00088C18 File Offset: 0x00086E18
		private void Awake()
		{
			foreach (S13AudioContainer s13AudioContainer in this.audioContainers)
			{
				S13AudioSource component = s13AudioContainer.obj.GetComponent<S13AudioSource>();
				if (component == null)
				{
					Debug.LogError("object assigned to S13Switch does not contain a S13AudioSource", s13AudioContainer.obj);
				}
				else
				{
					this.sources.Add(s13AudioContainer.id, component);
				}
			}
			this.defaultID = this.audioContainers[0].id;
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x00088C94 File Offset: 0x00086E94
		public void Play(string id)
		{
			if (this.sources.ContainsKey(id))
			{
				this.sources[id].Play();
				return;
			}
			Debug.Log("Audio Source with ID: " + id + ", not Found on " + base.gameObject.name, base.gameObject);
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x00088CE7 File Offset: 0x00086EE7
		public void Play()
		{
			this.Play(this.defaultID);
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x00088CF5 File Offset: 0x00086EF5
		public void Stop(string id)
		{
			if (this.sources.ContainsKey(id))
			{
				this.sources[id].Stop(false);
			}
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x00088D17 File Offset: 0x00086F17
		public void Stop()
		{
			this.Stop(this.defaultID);
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x00088D25 File Offset: 0x00086F25
		public bool Contains(string id)
		{
			return this.sources.ContainsKey(id);
		}

		// Token: 0x040016C6 RID: 5830
		[Tooltip("Assign Default Sound Source to 1st slot")]
		public S13AudioContainer[] audioContainers;

		// Token: 0x040016C7 RID: 5831
		private string defaultID = "";

		// Token: 0x040016C8 RID: 5832
		private Dictionary<string, S13AudioSource> sources = new Dictionary<string, S13AudioSource>();
	}
}
