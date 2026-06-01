using System;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x02000057 RID: 87
	[Serializable]
	public class pb_UnwrapParameters
	{
		// Token: 0x06000282 RID: 642 RVA: 0x0001F542 File Offset: 0x0001D942
		public void Reset()
		{
			this.hardAngle = 88f;
			this.packMargin = 4f;
			this.angleError = 8f;
			this.areaError = 15f;
		}

		// Token: 0x040001CB RID: 459
		[Tooltip("Angle between neighbor triangles that will generate seam.")]
		[Range(1f, 180f)]
		public float hardAngle = 88f;

		// Token: 0x040001CC RID: 460
		[Tooltip("Measured in pixels, assuming mesh will cover an entire 1024x1024 lightmap.")]
		[Range(1f, 64f)]
		public float packMargin = 4f;

		// Token: 0x040001CD RID: 461
		[Tooltip("Measured in percents. Angle error measures deviation of UV angles from geometry angles. Area error measures deviation of UV triangles area from geometry triangles if they were uniformly scaled.")]
		[Range(1f, 75f)]
		public float angleError = 8f;

		// Token: 0x040001CE RID: 462
		[Tooltip("Does... something.")]
		[Range(1f, 75f)]
		public float areaError = 15f;
	}
}
