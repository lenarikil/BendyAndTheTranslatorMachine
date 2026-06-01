using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000245 RID: 581
	public class S13EnvelopeDetector
	{
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06001836 RID: 6198 RVA: 0x0007F3AE File Offset: 0x0007D5AE
		// (set) Token: 0x06001837 RID: 6199 RVA: 0x0007F3B6 File Offset: 0x0007D5B6
		public float AttackTime
		{
			get
			{
				return this._attackTime;
			}
			set
			{
				this._attackTime = value;
				this._attackGain = this.CalculateTimeConstant(this._attackTime);
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06001838 RID: 6200 RVA: 0x0007F3D1 File Offset: 0x0007D5D1
		// (set) Token: 0x06001839 RID: 6201 RVA: 0x0007F3D9 File Offset: 0x0007D5D9
		public float ReleaseTime
		{
			get
			{
				return this._releaseTime;
			}
			set
			{
				this._releaseTime = value;
				this._releaseGain = this.CalculateTimeConstant(this._releaseTime);
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600183A RID: 6202 RVA: 0x0007F3F4 File Offset: 0x0007D5F4
		// (set) Token: 0x0600183B RID: 6203 RVA: 0x0007F3FC File Offset: 0x0007D5FC
		public EnvDetectMode DetectMode
		{
			get
			{
				return this._detectMode;
			}
			set
			{
				EnvDetectMode detectMode = this._detectMode;
				if (detectMode == EnvDetectMode.Peak)
				{
					this._detector = new EnvDetectPeak();
					return;
				}
				if (detectMode != EnvDetectMode.Rms)
				{
					return;
				}
				this._detector = new EnvDetectRms();
			}
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x0007F42F File Offset: 0x0007D62F
		public S13EnvelopeDetector(float attackTime, float releaseTime, EnvDetectMode detectMode, float sampleRate = 44100f)
		{
			this._sampleRate = sampleRate;
			this.AttackTime = attackTime;
			this.ReleaseTime = releaseTime;
			this.DetectMode = detectMode;
			this.Reset();
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x0007F45C File Offset: 0x0007D65C
		public void GetEnvelope(float[] audioData, out float[] envelope)
		{
			envelope = new float[audioData.Length];
			this._detector.Buffer = audioData;
			for (int i = 0; i < audioData.Length; i++)
			{
				float num = this._detector[i];
				if (this._envelopeSample < num)
				{
					this._envelopeSample = num + this._attackGain * (this._envelopeSample - num);
				}
				else
				{
					this._envelopeSample = num + this._releaseGain * (this._envelopeSample - num);
				}
				envelope[i] = this._envelopeSample;
			}
		}

		// Token: 0x0600183E RID: 6206 RVA: 0x0007F4DD File Offset: 0x0007D6DD
		public void Reset()
		{
			this._envelopeSample = 0f;
			this._detector.Reset();
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x0007F4F5 File Offset: 0x0007D6F5
		private float CalculateTimeConstant(float time)
		{
			return Mathf.Exp(-1f / (time * this._sampleRate));
		}

		// Token: 0x040015EA RID: 5610
		protected float _attackTime;

		// Token: 0x040015EB RID: 5611
		protected float _releaseTime;

		// Token: 0x040015EC RID: 5612
		protected float _attackGain;

		// Token: 0x040015ED RID: 5613
		protected float _releaseGain;

		// Token: 0x040015EE RID: 5614
		protected float _sampleRate;

		// Token: 0x040015EF RID: 5615
		protected float _envelopeSample;

		// Token: 0x040015F0 RID: 5616
		protected EnvDetectMode _detectMode;

		// Token: 0x040015F1 RID: 5617
		protected IEnvelopeDetection _detector;
	}
}
