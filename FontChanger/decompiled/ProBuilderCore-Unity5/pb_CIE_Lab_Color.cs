using System;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x0200000A RID: 10
	public class pb_CIE_Lab_Color
	{
		// Token: 0x06000044 RID: 68 RVA: 0x00003077 File Offset: 0x00001477
		public pb_CIE_Lab_Color(float L, float a, float b)
		{
			this.L = L;
			this.a = a;
			this.b = b;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003094 File Offset: 0x00001494
		public static pb_CIE_Lab_Color FromXYZ(pb_XYZ_Color xyz)
		{
			return pb_ColorUtil.XYZToCIE_Lab(xyz);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000309C File Offset: 0x0000149C
		public static pb_CIE_Lab_Color FromRGB(Color col)
		{
			pb_XYZ_Color pb_XYZ_Color = pb_XYZ_Color.FromRGB(col);
			return pb_ColorUtil.XYZToCIE_Lab(pb_XYZ_Color);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000030B6 File Offset: 0x000014B6
		public override string ToString()
		{
			return string.Format("( {0}, {1}, {2} )", this.L, this.a, this.b);
		}

		// Token: 0x04000019 RID: 25
		public float L;

		// Token: 0x0400001A RID: 26
		public float a;

		// Token: 0x0400001B RID: 27
		public float b;
	}
}
