using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200027D RID: 637
	public class Compute_DT_EventArgs
	{
		// Token: 0x06001BCF RID: 7119 RVA: 0x0009BA7D File Offset: 0x00099C7D
		public Compute_DT_EventArgs(Compute_DistanceTransform_EventTypes type, float progress)
		{
			this.EventType = type;
			this.ProgressPercentage = progress;
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x0009BA93 File Offset: 0x00099C93
		public Compute_DT_EventArgs(Compute_DistanceTransform_EventTypes type, Color[] colors)
		{
			this.EventType = type;
			this.Colors = colors;
		}

		// Token: 0x04001750 RID: 5968
		public Compute_DistanceTransform_EventTypes EventType;

		// Token: 0x04001751 RID: 5969
		public float ProgressPercentage;

		// Token: 0x04001752 RID: 5970
		public Color[] Colors;
	}
}
