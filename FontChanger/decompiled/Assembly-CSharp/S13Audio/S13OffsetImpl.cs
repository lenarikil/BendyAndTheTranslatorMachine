using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x0200024C RID: 588
	public class S13OffsetImpl
	{
		// Token: 0x0600186C RID: 6252 RVA: 0x0007F9A7 File Offset: 0x0007DBA7
		public S13OffsetImpl(int sampleOffset)
		{
			sampleOffset = ((sampleOffset < 0) ? 0 : sampleOffset);
			this._offsetSamples = sampleOffset;
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x0007F9CC File Offset: 0x0007DBCC
		public void SetPlayPosition(AudioSource audioSource, bool randomOffset = false)
		{
			int i = this._offsetSamples;
			if (randomOffset)
			{
				float num = Random.value;
				if (Mathf.Abs(num - this._lastRandom) < 0.1f)
				{
					num += this._lastRandom + Random.Range(-0.5f, 0.5f);
				}
				i += (int)((float)audioSource.clip.samples * num);
				this._lastRandom = num;
			}
			while (i < 0)
			{
				i += audioSource.clip.samples;
			}
			while (i > audioSource.clip.samples)
			{
				i -= audioSource.clip.samples;
			}
			audioSource.timeSamples = i;
		}

		// Token: 0x04001600 RID: 5632
		private int _offsetSamples;

		// Token: 0x04001601 RID: 5633
		private float _lastRandom = -1f;
	}
}
