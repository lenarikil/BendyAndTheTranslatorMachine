using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000247 RID: 583
	public class HighpassFilter : AudioEffectBase
	{
		// Token: 0x06001847 RID: 6215 RVA: 0x0007F648 File Offset: 0x0007D848
		public override void Attach<T>(T unityFilter)
		{
			object obj = unityFilter;
			if (obj is AudioHighPassFilter)
			{
				this._unityFilter = (AudioHighPassFilter)obj;
				this.UpdateParameters();
			}
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x0007F676 File Offset: 0x0007D876
		public override void UpdateParameters()
		{
			this._unityFilter.cutoffFrequency = this.cutoffFrequency;
			this._unityFilter.highpassResonanceQ = this.resonance;
		}

		// Token: 0x040015F7 RID: 5623
		private AudioHighPassFilter _unityFilter;
	}
}
