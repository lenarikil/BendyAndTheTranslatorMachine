using System;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x02000050 RID: 80
	public class pb_RaycastHit
	{
		// Token: 0x06000269 RID: 617 RVA: 0x0001F1CC File Offset: 0x0001D5CC
		public pb_RaycastHit(float InDistance, Vector3 InPoint, Vector3 InNormal, int InFaceIndex)
		{
			this.distance = InDistance;
			this.point = InPoint;
			this.normal = InNormal;
			this.face = InFaceIndex;
		}

		// Token: 0x040001B6 RID: 438
		public float distance;

		// Token: 0x040001B7 RID: 439
		public Vector3 point;

		// Token: 0x040001B8 RID: 440
		public Vector3 normal;

		// Token: 0x040001B9 RID: 441
		public int face;
	}
}
