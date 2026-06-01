using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000239 RID: 569
	public class S13BehaviorOnStart : MonoBehaviour
	{
		// Token: 0x06001802 RID: 6146 RVA: 0x0007E797 File Offset: 0x0007C997
		private void Awake()
		{
			this._audioManager = Object.FindObjectOfType<S13AudioManager>();
			if (this._audioManager == null)
			{
				Debug.LogError(base.name + ": No instance of AudioManager found in scene.");
			}
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x0007E7C8 File Offset: 0x0007C9C8
		private void Start()
		{
			if (!this._audioManager || this.onStart == "")
			{
				return;
			}
			if (this.onStart.StartsWith("evt_"))
			{
				this._audioManager.InvokeEvent(this.onStart, this.delayStart);
				return;
			}
			if (this.onStart.StartsWith("mxs_"))
			{
				this._audioManager.ToSnapshot(this.mixerName, this.onStart, this.delayStart);
				return;
			}
			if (this.delayStart > 0f)
			{
				this._audioManager.PlayAudioDelayed(this.onStart, this.delayStart);
				return;
			}
			this._audioManager.PlayAudio(this.onStart);
		}

		// Token: 0x040015B5 RID: 5557
		public string onStart;

		// Token: 0x040015B6 RID: 5558
		public float delayStart;

		// Token: 0x040015B7 RID: 5559
		public string mixerName;

		// Token: 0x040015B8 RID: 5560
		private S13AudioManager _audioManager;
	}
}
