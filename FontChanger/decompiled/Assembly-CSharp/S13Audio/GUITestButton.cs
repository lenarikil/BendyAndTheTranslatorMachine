using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000262 RID: 610
	public class GUITestButton : MonoBehaviour
	{
		// Token: 0x06001A7F RID: 6783 RVA: 0x00088138 File Offset: 0x00086338
		private void Start()
		{
			this._audioManager = Object.FindObjectOfType<S13AudioManager>();
			if (this._audioManager == null)
			{
				Debug.LogError(base.name + ": AudioManager not found.");
			}
			this._audioSource = this.audioSourceOrEvent.GetComponent<S13AudioSource>();
		}

		// Token: 0x06001A80 RID: 6784 RVA: 0x00088184 File Offset: 0x00086384
		private void OnGUI()
		{
			if (GUI.Button(this.buttonRect, this.audioSourceOrEvent.name))
			{
				if (this._audioSource != null)
				{
					this._audioManager.PlayAudio(this._audioSource.name);
					return;
				}
				this._audioManager.InvokeEvent(this.audioSourceOrEvent.name, 0f);
			}
		}

		// Token: 0x06001A81 RID: 6785 RVA: 0x000881E9 File Offset: 0x000863E9
		private void OnDrawGizmosSelected()
		{
		}

		// Token: 0x0400169D RID: 5789
		public GameObject audioSourceOrEvent;

		// Token: 0x0400169E RID: 5790
		public Rect buttonRect = new Rect(40f, 40f, 200f, 40f);

		// Token: 0x0400169F RID: 5791
		private S13AudioManager _audioManager;

		// Token: 0x040016A0 RID: 5792
		private S13AudioSource _audioSource;
	}
}
