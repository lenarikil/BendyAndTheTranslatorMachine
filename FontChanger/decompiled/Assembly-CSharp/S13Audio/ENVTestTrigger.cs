using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000260 RID: 608
	[RequireComponent(typeof(Collider))]
	public class ENVTestTrigger : MonoBehaviour
	{
		// Token: 0x06001A79 RID: 6777 RVA: 0x00087EC0 File Offset: 0x000860C0
		private void Start()
		{
			this._audioManager = Object.FindObjectOfType<S13AudioManager>();
			if (this._audioManager == null)
			{
				Debug.LogError(base.name + ": AudioManager not found.");
			}
			this._audioSource = this.audioSourceOrEvent.GetComponent<S13AudioSource>();
		}

		// Token: 0x06001A7A RID: 6778 RVA: 0x00087F0C File Offset: 0x0008610C
		private void OnTriggerEnter(Collider other)
		{
			if (this._audioSource != null)
			{
				this._audioManager.PlayAudio(this._audioSource.name);
				return;
			}
			this._audioManager.InvokeEvent(this.audioSourceOrEvent.name, 0f);
		}

		// Token: 0x04001693 RID: 5779
		public GameObject audioSourceOrEvent;

		// Token: 0x04001694 RID: 5780
		private S13AudioManager _audioManager;

		// Token: 0x04001695 RID: 5781
		private S13AudioSource _audioSource;
	}
}
