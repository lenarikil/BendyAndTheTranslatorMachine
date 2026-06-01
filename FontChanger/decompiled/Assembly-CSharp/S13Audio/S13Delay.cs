using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000240 RID: 576
	public class S13Delay
	{
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600181D RID: 6173 RVA: 0x0007F0D7 File Offset: 0x0007D2D7
		// (set) Token: 0x0600181E RID: 6174 RVA: 0x0007F0DF File Offset: 0x0007D2DF
		public float Feedback
		{
			get
			{
				return this._delayFeedback;
			}
			set
			{
				this._delayFeedback = value;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600181F RID: 6175 RVA: 0x0007F0E8 File Offset: 0x0007D2E8
		// (set) Token: 0x06001820 RID: 6176 RVA: 0x0007F0F0 File Offset: 0x0007D2F0
		public float DryMix
		{
			get
			{
				return this._dryMix;
			}
			set
			{
				this._dryMix = value;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06001821 RID: 6177 RVA: 0x0007F0F9 File Offset: 0x0007D2F9
		// (set) Token: 0x06001822 RID: 6178 RVA: 0x0007F101 File Offset: 0x0007D301
		public float WetMix
		{
			get
			{
				return this._wetMix;
			}
			set
			{
				this._wetMix = value;
			}
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x0007F10C File Offset: 0x0007D30C
		public S13Delay(float delayTime, float delayFeedback, float sampleRate, int numChannels)
		{
			this._delayFeedback = delayFeedback;
			this._numChannels = numChannels;
			this._delaySampleLength = Mathf.RoundToInt(delayTime * sampleRate);
			this._delayBuffer = new S13RingBuffer<float>(this._delaySampleLength * this._numChannels);
			this.DryMix = (this.WetMix = 1f);
			this.Reset();
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x0007F170 File Offset: 0x0007D370
		public S13Delay(int delaySamples, float delayFeedback, int numChannels)
		{
			this._delayFeedback = delayFeedback;
			this._numChannels = numChannels;
			this._delaySampleLength = delaySamples;
			this._delayBuffer = new S13RingBuffer<float>(this._delaySampleLength * this._numChannels);
			this.DryMix = (this.WetMix = 1f);
			this.Reset();
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x0007F1CA File Offset: 0x0007D3CA
		public void SetDelayTime(float delayTime, float sampleRate)
		{
			this._delaySampleLength = Mathf.RoundToInt(delayTime * sampleRate);
			this._delayBuffer.Length = this._delaySampleLength * this._numChannels;
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x0007F1F4 File Offset: 0x0007D3F4
		public void Process(float[] audioData, int numChannels)
		{
			if (this._delayBuffer.Length == 0)
			{
				return;
			}
			for (int i = 0; i < audioData.Length; i += numChannels)
			{
				for (int j = 0; j < numChannels; j++)
				{
					float num = this._delayBuffer.Read();
					this._delayBuffer.Write(audioData[i + j] + num * this._delayFeedback);
					audioData[i + j] = audioData[i + j] * this.DryMix + num * this.WetMix;
				}
			}
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x0007F268 File Offset: 0x0007D468
		public void Reset()
		{
			this._delayBuffer.Clear(0f);
		}

		// Token: 0x040015DC RID: 5596
		private float _delayFeedback;

		// Token: 0x040015DD RID: 5597
		private float _dryMix;

		// Token: 0x040015DE RID: 5598
		private float _wetMix;

		// Token: 0x040015DF RID: 5599
		private int _delaySampleLength;

		// Token: 0x040015E0 RID: 5600
		private int _numChannels;

		// Token: 0x040015E1 RID: 5601
		private S13RingBuffer<float> _delayBuffer;
	}
}
