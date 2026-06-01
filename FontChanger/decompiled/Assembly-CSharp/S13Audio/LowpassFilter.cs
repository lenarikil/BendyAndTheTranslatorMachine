using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000248 RID: 584
	public class LowpassFilter : AudioEffectBase
	{
		// Token: 0x0600184A RID: 6218 RVA: 0x0007F6A4 File Offset: 0x0007D8A4
		public override void Attach<T>(T unityFilter)
		{
			object obj = unityFilter;
			if (obj is AudioLowPassFilter)
			{
				this._unityFilter = (AudioLowPassFilter)obj;
				this.UpdateParameters();
			}
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x0007F6D2 File Offset: 0x0007D8D2
		public override void UpdateParameters()
		{
			this._unityFilter.cutoffFrequency = this.cutoffFrequency;
			this._unityFilter.lowpassResonanceQ = this.resonance;
		}

		// Token: 0x040015F8 RID: 5624
		private AudioLowPassFilter _unityFilter;
	}
}
