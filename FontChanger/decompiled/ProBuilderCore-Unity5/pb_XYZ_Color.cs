using System;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x02000009 RID: 9
	public class pb_XYZ_Color
	{
		// Token: 0x06000040 RID: 64 RVA: 0x0000301B File Offset: 0x0000141B
		public pb_XYZ_Color(float x, float y, float z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003038 File Offset: 0x00001438
		public static pb_XYZ_Color FromRGB(Color col)
		{
			return pb_ColorUtil.RGBToXYZ(col);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003040 File Offset: 0x00001440
		public static pb_XYZ_Color FromRGB(float R, float G, float B)
		{
			return pb_ColorUtil.RGBToXYZ(R, G, B);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000304A File Offset: 0x0000144A
		public override string ToString()
		{
			return string.Format("( {0}, {1}, {2} )", this.x, this.y, this.z);
		}

		// Token: 0x04000016 RID: 22
		public float x;

		// Token: 0x04000017 RID: 23
		public float y;

		// Token: 0x04000018 RID: 24
		public float z;
	}
}
