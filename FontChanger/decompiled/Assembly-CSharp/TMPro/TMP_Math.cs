using System;

namespace TMPro
{
	// Token: 0x0200027F RID: 639
	public static class TMP_Math
	{
		// Token: 0x06001BDC RID: 7132 RVA: 0x0009BEB2 File Offset: 0x0009A0B2
		public static bool Approximately(float a, float b)
		{
			return b - 0.0001f < a && a < b + 0.0001f;
		}

		// Token: 0x04001753 RID: 5971
		public const float FLOAT_MAX = 32768f;

		// Token: 0x04001754 RID: 5972
		public const float FLOAT_MIN = -32768f;

		// Token: 0x04001755 RID: 5973
		public const int INT_MAX = 2147483647;

		// Token: 0x04001756 RID: 5974
		public const int INT_MIN = -2147483647;
	}
}
