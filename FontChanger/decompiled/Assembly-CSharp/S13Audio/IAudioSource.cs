using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000249 RID: 585
	public interface IAudioSource
	{
		// Token: 0x0600184D RID: 6221
		void Play();

		// Token: 0x0600184E RID: 6222
		void Play(float duration);

		// Token: 0x0600184F RID: 6223
		void PlayDelayed(float delayTime);

		// Token: 0x06001850 RID: 6224
		void Stop(bool ignoreFade = false);

		// Token: 0x06001851 RID: 6225
		void StopDelayed(float delayTime, bool ignoreFade = false);

		// Token: 0x06001852 RID: 6226
		void Pause(bool ignoreFade = false);

		// Token: 0x06001853 RID: 6227
		void Resume();

		// Token: 0x06001854 RID: 6228
		void SetMuting(bool muting);

		// Token: 0x06001855 RID: 6229
		void UpdateParameters();

		// Token: 0x06001856 RID: 6230
		AudioSource UnitySource(int index);

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06001857 RID: 6231
		float Length { get; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06001858 RID: 6232
		int AudioSourceCount { get; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06001859 RID: 6233
		bool IsPlaying { get; }
	}
}
