using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000237 RID: 567
	[RequireComponent(typeof(Collider), typeof(S13AudioSource))]
	public class S13AudioTrigger : MonoBehaviour
	{
		// Token: 0x060017F5 RID: 6133 RVA: 0x0007E3FC File Offset: 0x0007C5FC
		private void Awake()
		{
			this.audioSources = base.GetComponents<S13AudioSource>();
			if (this.audioSources.Equals(null))
			{
				Debug.LogError("The S13AudioTrigger Can't find any S13AudioSources.", base.gameObject);
			}
			Collider component = base.GetComponent<Collider>();
			if (component.Equals(null))
			{
				Debug.LogError("The S13AudioTrigger Can't find any S13AudioSources.", base.gameObject);
			}
			component.isTrigger = true;
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x0007E458 File Offset: 0x0007C658
		private void OnTriggerEnter(Collider other)
		{
			if (!this.MatchConditions(other.gameObject))
			{
				return;
			}
			this.PlayAudio();
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x0007E46F File Offset: 0x0007C66F
		private void OnTriggerEnter2D(Collider2D other)
		{
			if (!this.MatchConditions(other.gameObject))
			{
				return;
			}
			this.PlayAudio();
		}

		// Token: 0x060017F8 RID: 6136 RVA: 0x0007E486 File Offset: 0x0007C686
		private void OnTriggerExit(Collider other)
		{
			if (!this.MatchConditions(other.gameObject))
			{
				return;
			}
			this.StopAudio();
		}

		// Token: 0x060017F9 RID: 6137 RVA: 0x0007E49D File Offset: 0x0007C69D
		private void OnTriggerExit2D(Collider2D other)
		{
			if (!this.MatchConditions(other.gameObject))
			{
				return;
			}
			this.StopAudio();
		}

		// Token: 0x060017FA RID: 6138 RVA: 0x0007E4B4 File Offset: 0x0007C6B4
		private bool MatchConditions(GameObject obj)
		{
			return (this.triggerObjectTag != "" && obj.CompareTag(this.triggerObjectTag)) || (this.triggerObjectName != "" && this.triggerObjectName == obj.name) || obj.layer == LayerMask.NameToLayer(this.triggerObjectLayerName);
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x0007E520 File Offset: 0x0007C720
		private void PlayAudio()
		{
			if (this.triggered && this.triggerOnce)
			{
				return;
			}
			foreach (S13AudioSource s13AudioSource in this.audioSources)
			{
				if (s13AudioSource != null)
				{
					s13AudioSource.Play();
				}
			}
			this.triggered = true;
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x0007E570 File Offset: 0x0007C770
		private void StopAudio()
		{
			if (!this.triggered)
			{
				return;
			}
			foreach (S13AudioSource s13AudioSource in this.audioSources)
			{
				if (s13AudioSource != null)
				{
					s13AudioSource.Stop(false);
				}
			}
			this.triggered = false;
		}

		// Token: 0x040015A9 RID: 5545
		public string triggerObjectTag = "";

		// Token: 0x040015AA RID: 5546
		public string triggerObjectName = "";

		// Token: 0x040015AB RID: 5547
		public string triggerObjectLayerName = "Audio";

		// Token: 0x040015AC RID: 5548
		public bool triggerOnce;

		// Token: 0x040015AD RID: 5549
		private S13AudioSource[] audioSources;

		// Token: 0x040015AE RID: 5550
		private bool triggered;
	}
}
