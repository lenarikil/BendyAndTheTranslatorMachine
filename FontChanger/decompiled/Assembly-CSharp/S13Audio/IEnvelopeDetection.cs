using System;

namespace S13Audio
{
	// Token: 0x02000242 RID: 578
	public interface IEnvelopeDetection
	{
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06001829 RID: 6185
		// (set) Token: 0x06001828 RID: 6184
		float[] Buffer { get; set; }

		// Token: 0x17000198 RID: 408
		float this[int index] { get; }

		// Token: 0x0600182B RID: 6187
		void Reset();
	}
}
