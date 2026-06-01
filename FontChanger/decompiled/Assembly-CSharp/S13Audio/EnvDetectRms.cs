using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000244 RID: 580
	public class EnvDetectRms : IEnvelopeDetection
	{
		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06001832 RID: 6194 RVA: 0x0007F2AD File Offset: 0x0007D4AD
		// (set) Token: 0x06001831 RID: 6193 RVA: 0x0007F2A4 File Offset: 0x0007D4A4
		public float[] Buffer
		{
			get
			{
				return this._buffer;
			}
			set
			{
				this._buffer = value;
			}
		}

		// Token: 0x1700019C RID: 412
		public float this[int index]
		{
			get
			{
				float num = this._buffer[index] * this._buffer[index];
				float num2;
				float num3;
				if (this._iter < this._rmsWindow.Length - 1)
				{
					num2 = this._lastTotal + num;
					num3 = Mathf.Sqrt(1f / (float)(index + 1) * num2);
				}
				else
				{
					num2 = this._lastTotal + num - this._rmsWindow.Read();
					num3 = Mathf.Sqrt(1f / (float)this._rmsWindow.Length * num2);
				}
				this._rmsWindow.Write(num);
				this._lastTotal = num2;
				this._iter++;
				return num3;
			}
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x0007F360 File Offset: 0x0007D560
		public EnvDetectRms()
		{
			this._iter = 0;
			this._lastTotal = 0f;
			this._rmsWindow = new S13RingBuffer<float>(128);
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x0007F38A File Offset: 0x0007D58A
		public void Reset()
		{
			this._iter = 0;
			this._lastTotal = 0f;
			this._rmsWindow.Clear(0f);
		}

		// Token: 0x040015E6 RID: 5606
		private int _iter;

		// Token: 0x040015E7 RID: 5607
		private float _lastTotal;

		// Token: 0x040015E8 RID: 5608
		private float[] _buffer;

		// Token: 0x040015E9 RID: 5609
		private S13RingBuffer<float> _rmsWindow;
	}
}
