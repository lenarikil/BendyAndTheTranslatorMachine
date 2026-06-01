using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x0200023C RID: 572
	public class CrossFade : MonoBehaviour
	{
		// Token: 0x06001811 RID: 6161 RVA: 0x0007EBB0 File Offset: 0x0007CDB0
		public void DoCrossFade(float t)
		{
			float num = this.curve.Evaluate(t);
			Debug.Log(num);
			this.zoomIn.volume = S13AudioUtil.Lin2dB(1f - num);
			this.zoomOut.volume = S13AudioUtil.Lin2dB(num);
			this.zoomIn.UpdateParameters();
			this.zoomOut.UpdateParameters();
		}

		// Token: 0x040015C6 RID: 5574
		public AnimationCurve curve;

		// Token: 0x040015C7 RID: 5575
		public S13AudioSource zoomIn;

		// Token: 0x040015C8 RID: 5576
		public S13AudioSource zoomOut;
	}
}
