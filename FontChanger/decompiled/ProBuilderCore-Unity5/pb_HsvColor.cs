using System;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x02000008 RID: 8
	public class pb_HsvColor
	{
		// Token: 0x0600003B RID: 59 RVA: 0x00002F6F File Offset: 0x0000136F
		public pb_HsvColor(float h, float s, float v)
		{
			this.h = h;
			this.s = s;
			this.v = v;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002F8C File Offset: 0x0000138C
		public pb_HsvColor(float h, float s, float v, float sv_modifier)
		{
			this.h = h;
			this.s = s * sv_modifier;
			this.v = v * sv_modifier;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002FAF File Offset: 0x000013AF
		public static pb_HsvColor FromRGB(Color col)
		{
			return pb_ColorUtil.RGBtoHSV(col);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002FB7 File Offset: 0x000013B7
		public override string ToString()
		{
			return string.Format("( {0}, {1}, {2} )", this.h, this.s, this.v);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002FE4 File Offset: 0x000013E4
		public float SqrDistance(pb_HsvColor InColor)
		{
			return InColor.h / 360f - this.h / 360f + (InColor.s - this.s) + (InColor.v - this.v);
		}

		// Token: 0x04000013 RID: 19
		public float h;

		// Token: 0x04000014 RID: 20
		public float s;

		// Token: 0x04000015 RID: 21
		public float v;
	}
}
