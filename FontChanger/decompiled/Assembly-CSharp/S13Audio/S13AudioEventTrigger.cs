using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x0200026A RID: 618
	public class S13AudioEventTrigger : MonoBehaviour
	{
		// Token: 0x06001AA1 RID: 6817 RVA: 0x0008896A File Offset: 0x00086B6A
		private void Awake()
		{
			this.am = S13AudioManager.Instance;
			if (this.am.Equals(null))
			{
				Debug.LogError("S13 Audio Event Trigger cannot find instance of S13AudioManager in scene", base.gameObject);
			}
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x00088995 File Offset: 0x00086B95
		private void OnTriggerEnter(Collider other)
		{
			if (!this.triggerOnEnter)
			{
				return;
			}
			this.am.InvokeEvent(this.onEnterEventName, this.onEnterDelayTime);
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x000889B7 File Offset: 0x00086BB7
		private void OnTriggerExit(Collider other)
		{
			if (!this.triggerOnExit)
			{
				return;
			}
			this.am.InvokeEvent(this.onExitEventName, this.onEnterDelayTime);
		}

		// Token: 0x040016BC RID: 5820
		public bool triggerOnEnter = true;

		// Token: 0x040016BD RID: 5821
		public bool triggerOnExit = true;

		// Token: 0x040016BE RID: 5822
		public string onEnterEventName = "";

		// Token: 0x040016BF RID: 5823
		public string onExitEventName = "";

		// Token: 0x040016C0 RID: 5824
		[Space]
		public float onEnterDelayTime;

		// Token: 0x040016C1 RID: 5825
		public float onExitDelayTime;

		// Token: 0x040016C2 RID: 5826
		public bool useDelayTimes;

		// Token: 0x040016C3 RID: 5827
		private S13AudioManager am;
	}
}
