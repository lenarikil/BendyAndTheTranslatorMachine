using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x0200023D RID: 573
	public abstract class AudioEffectBase : MonoBehaviour
	{
		// Token: 0x06001813 RID: 6163
		public abstract void Attach<T>(T unityFilter);

		// Token: 0x06001814 RID: 6164
		public abstract void UpdateParameters();

		// Token: 0x040015C9 RID: 5577
		[AudioSlider("Cutoff Frequency (Hz)", 10f, 22000f)]
		public float cutoffFrequency = 5000f;

		// Token: 0x040015CA RID: 5578
		[AudioSlider("Resonance", 1f, 10f)]
		public float resonance = 1f;
	}
}
