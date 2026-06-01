using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000238 RID: 568
	public class S13BehaviorOnEnable : MonoBehaviour
	{
		// Token: 0x060017FE RID: 6142 RVA: 0x0007E5DF File Offset: 0x0007C7DF
		private void Awake()
		{
			this._audioManager = Object.FindObjectOfType<S13AudioManager>();
			if (this._audioManager == null)
			{
				Debug.LogError(base.name + ": No instance of AudioManager found in scene.");
			}
		}

		// Token: 0x060017FF RID: 6143 RVA: 0x0007E610 File Offset: 0x0007C810
		private void OnEnable()
		{
			if (!this._audioManager || this.onEnable == "")
			{
				return;
			}
			if (this.onEnable.StartsWith("evt_"))
			{
				this._audioManager.InvokeEvent(this.onEnable, this.delayEnable);
				return;
			}
			if (this.onEnable.StartsWith("mxs_"))
			{
				this._audioManager.ToSnapshot(this.mixerName, this.onEnable, this.delayEnable);
				return;
			}
			if (this.delayEnable > 0f)
			{
				this._audioManager.PlayAudioDelayed(this.onEnable, this.delayEnable);
				return;
			}
			this._audioManager.PlayAudio(this.onEnable);
		}

		// Token: 0x06001800 RID: 6144 RVA: 0x0007E6D0 File Offset: 0x0007C8D0
		private void OnDisable()
		{
			if (!this._audioManager || this.onDisable == "")
			{
				return;
			}
			if (this.onDisable.StartsWith("evt_"))
			{
				this._audioManager.InvokeEvent(this.onDisable, this.delayDisable);
				return;
			}
			if (this.onDisable.StartsWith("mxs_"))
			{
				this._audioManager.ToSnapshot(this.mixerName, this.onDisable, this.delayDisable);
				return;
			}
			if (this.delayDisable > 0f)
			{
				this._audioManager.StopAudioDelayed(this.onDisable, this.delayDisable, false);
				return;
			}
			this._audioManager.StopAudio(this.onDisable, false);
		}

		// Token: 0x040015AF RID: 5551
		[Tooltip("Sends message when this script, object or parent is Enabled or Added to the Scene")]
		public string onEnable;

		// Token: 0x040015B0 RID: 5552
		[Tooltip("Waits for 'X' seconds to send the message")]
		public float delayEnable;

		// Token: 0x040015B1 RID: 5553
		[Tooltip("Sends message when this script, object or parent is Disabled or Removed from the Scene")]
		public string onDisable;

		// Token: 0x040015B2 RID: 5554
		[Tooltip("Waits for 'X' seconds to send the message")]
		public float delayDisable;

		// Token: 0x040015B3 RID: 5555
		[Tooltip("Only one common mixer name possible")]
		public string mixerName;

		// Token: 0x040015B4 RID: 5556
		private S13AudioManager _audioManager;
	}
}
