using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200008A RID: 138
	public static class HaltonSeq
	{
		// Token: 0x060002B6 RID: 694 RVA: 0x00012D90 File Offset: 0x00010F90
		public static float Get(int index, int radix)
		{
			float num = 0f;
			float num2 = 1f / (float)radix;
			while (index > 0)
			{
				num += (float)(index % radix) * num2;
				index /= radix;
				num2 /= (float)radix;
			}
			return num;
		}
	}
}
