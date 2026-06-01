using System;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x02000058 RID: 88
	public static class pb_Vector
	{
		// Token: 0x06000283 RID: 643 RVA: 0x0001F570 File Offset: 0x0001D970
		public static int GetHashCode(Vector2 v)
		{
			int num = 27;
			num = num * 29 + Convert.ToInt32(v.x * 1000f);
			return num * 29 + Convert.ToInt32(v.y * 1000f);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0001F5B4 File Offset: 0x0001D9B4
		public static int GetHashCode(Vector3 v)
		{
			int num = 27;
			num = num * 29 + Convert.ToInt32(v.x * 1000f);
			num = num * 29 + Convert.ToInt32(v.y * 1000f);
			return num * 29 + Convert.ToInt32(v.z * 1000f);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0001F610 File Offset: 0x0001DA10
		public static int GetHashCode(Vector4 v)
		{
			int num = 27;
			num = num * 29 + Convert.ToInt32(v.x * 1000f);
			num = num * 29 + Convert.ToInt32(v.y * 1000f);
			num = num * 29 + Convert.ToInt32(v.z * 1000f);
			return num * 29 + Convert.ToInt32(v.w * 1000f);
		}

		// Token: 0x040001CF RID: 463
		public const float FLT_COMPARE_RESOLUTION = 1000f;
	}
}
