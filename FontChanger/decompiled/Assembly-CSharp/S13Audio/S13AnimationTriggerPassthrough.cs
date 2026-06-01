using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000268 RID: 616
	public class S13AnimationTriggerPassthrough : MonoBehaviour
	{
		// Token: 0x06001A9A RID: 6810 RVA: 0x000888AB File Offset: 0x00086AAB
		private void Start()
		{
			this.animationSwitch = base.GetComponentInChildren<S13AnimationSwitch>();
			if (this.animationSwitch == null)
			{
				Debug.LogError("S13AnimationTriggerPassthrough cannot find an S13AnimationSwitch in child objects.");
			}
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x000888D1 File Offset: 0x00086AD1
		public void PlaySwitch(string id)
		{
			if (this.animationSwitch == null)
			{
				return;
			}
			this.animationSwitch.PlaySwitch(id);
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x000888EE File Offset: 0x00086AEE
		public void StopSwitch(string id)
		{
			if (this.animationSwitch == null)
			{
				return;
			}
			this.animationSwitch.StopSwitch(id);
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x0008890B File Offset: 0x00086B0B
		public void PlayLoadedSound(string id)
		{
			if (this.animationSwitch == null)
			{
				return;
			}
			this.animationSwitch.PlayLoadedSound(id);
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x00088928 File Offset: 0x00086B28
		public void StopLoadedSound(string id)
		{
			if (this.animationSwitch == null)
			{
				return;
			}
			this.animationSwitch.StopLoadedSound(id);
		}

		// Token: 0x06001A9F RID: 6815 RVA: 0x00088945 File Offset: 0x00086B45
		public void TriggerAudioEvent(string id)
		{
			if (this.animationSwitch == null)
			{
				return;
			}
			this.animationSwitch.TriggerAudioEvent(id);
		}

		// Token: 0x040016B9 RID: 5817
		private S13AnimationSwitch animationSwitch;
	}
}
