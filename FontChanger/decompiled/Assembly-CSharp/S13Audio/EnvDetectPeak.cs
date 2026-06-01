using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000243 RID: 579
	public class EnvDetectPeak : IEnvelopeDetection
	{
		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600182D RID: 6189 RVA: 0x0007F283 File Offset: 0x0007D483
		// (set) Token: 0x0600182C RID: 6188 RVA: 0x0007F27A File Offset: 0x0007D47A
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

		// Token: 0x1700019A RID: 410
		public float this[int index]
		{
			get
			{
				return Mathf.Abs(this._buffer[index]);
			}
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x0007F2A2 File Offset: 0x0007D4A2
		public void Reset()
		{
		}

		// Token: 0x040015E5 RID: 5605
		private float[] _buffer;
	}
}
