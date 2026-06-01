using System;
using System.ComponentModel;
using System.Numerics.Hashing;

namespace System.Drawing
{
	// Token: 0x02000048 RID: 72
	[Serializable]
	public struct PointF : IEquatable<PointF>
	{
		// Token: 0x06000253 RID: 595 RVA: 0x00007295 File Offset: 0x00005495
		public PointF(float x, float y)
		{
			this.x = x;
			this.y = y;
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000254 RID: 596 RVA: 0x000072A5 File Offset: 0x000054A5
		[Browsable(false)]
		public bool IsEmpty
		{
			get
			{
				return this.x == 0f && this.y == 0f;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000255 RID: 597 RVA: 0x000072C3 File Offset: 0x000054C3
		// (set) Token: 0x06000256 RID: 598 RVA: 0x000072CB File Offset: 0x000054CB
		public float X
		{
			get
			{
				return this.x;
			}
			set
			{
				this.x = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000257 RID: 599 RVA: 0x000072D4 File Offset: 0x000054D4
		// (set) Token: 0x06000258 RID: 600 RVA: 0x000072DC File Offset: 0x000054DC
		public float Y
		{
			get
			{
				return this.y;
			}
			set
			{
				this.y = value;
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x000072E5 File Offset: 0x000054E5
		public static PointF operator +(PointF pt, Size sz)
		{
			return PointF.Add(pt, sz);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x000072EE File Offset: 0x000054EE
		public static PointF operator -(PointF pt, Size sz)
		{
			return PointF.Subtract(pt, sz);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x000072F7 File Offset: 0x000054F7
		public static PointF operator +(PointF pt, SizeF sz)
		{
			return PointF.Add(pt, sz);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00007300 File Offset: 0x00005500
		public static PointF operator -(PointF pt, SizeF sz)
		{
			return PointF.Subtract(pt, sz);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00007309 File Offset: 0x00005509
		public static bool operator ==(PointF left, PointF right)
		{
			return left.X == right.X && left.Y == right.Y;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000732D File Offset: 0x0000552D
		public static bool operator !=(PointF left, PointF right)
		{
			return !(left == right);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00007339 File Offset: 0x00005539
		public static PointF Add(PointF pt, Size sz)
		{
			return new PointF(pt.X + (float)sz.Width, pt.Y + (float)sz.Height);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00007360 File Offset: 0x00005560
		public static PointF Subtract(PointF pt, Size sz)
		{
			return new PointF(pt.X - (float)sz.Width, pt.Y - (float)sz.Height);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00007387 File Offset: 0x00005587
		public static PointF Add(PointF pt, SizeF sz)
		{
			return new PointF(pt.X + sz.Width, pt.Y + sz.Height);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x000073AC File Offset: 0x000055AC
		public static PointF Subtract(PointF pt, SizeF sz)
		{
			return new PointF(pt.X - sz.Width, pt.Y - sz.Height);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x000073D1 File Offset: 0x000055D1
		public override bool Equals(object obj)
		{
			return obj is PointF && this.Equals((PointF)obj);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x000073E9 File Offset: 0x000055E9
		public bool Equals(PointF other)
		{
			return this == other;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x000073F8 File Offset: 0x000055F8
		public override int GetHashCode()
		{
			return HashHelpers.Combine(this.X.GetHashCode(), this.Y.GetHashCode());
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00007428 File Offset: 0x00005628
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{X=",
				this.x.ToString(),
				", Y=",
				this.y.ToString(),
				"}"
			});
		}

		// Token: 0x0400038E RID: 910
		public static readonly PointF Empty;

		// Token: 0x0400038F RID: 911
		private float x;

		// Token: 0x04000390 RID: 912
		private float y;
	}
}
