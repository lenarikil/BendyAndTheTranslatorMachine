using System;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x02000052 RID: 82
	public class pb_Transform2D
	{
		// Token: 0x06000270 RID: 624 RVA: 0x0001F2CD File Offset: 0x0001D6CD
		public pb_Transform2D(Vector2 position, float rotation, Vector2 scale)
		{
			this.position = position;
			this.rotation = rotation;
			this.scale = scale;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0001F2EA File Offset: 0x0001D6EA
		public Vector2 TransformPoint(Vector2 p)
		{
			p += this.position;
			p.RotateAroundPoint(p, this.rotation);
			p.ScaleAroundPoint(p, this.scale);
			return p;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0001F318 File Offset: 0x0001D718
		public override string ToString()
		{
			return string.Concat(new object[] { "T: ", this.position, "\nR: ", this.rotation, '°', "\nS: ", this.scale });
		}

		// Token: 0x040001BD RID: 445
		public Vector2 position;

		// Token: 0x040001BE RID: 446
		public float rotation;

		// Token: 0x040001BF RID: 447
		public Vector2 scale;
	}
}
