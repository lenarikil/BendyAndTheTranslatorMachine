using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000266 RID: 614
	[Serializable]
	public struct S13AnimationAudioContainer
	{
		// Token: 0x040016AE RID: 5806
		public string id;

		// Token: 0x040016AF RID: 5807
		[Tooltip("Name of the animation clip")]
		public string animationClipName;

		// Token: 0x040016B0 RID: 5808
		public ContainerFunction functionType;

		// Token: 0x040016B1 RID: 5809
		[Tooltip("The Game Object which contains the audiosource to play")]
		public GameObject audioSourceObject;

		// Token: 0x040016B2 RID: 5810
		[Tooltip("Which frame(s) of the animation clip to trigger the event on.")]
		[AudioSlider("Frame", 0, 10000)]
		public int[] frame;
	}
}
