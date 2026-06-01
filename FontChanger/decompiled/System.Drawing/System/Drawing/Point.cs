using System;
using System.ComponentModel;
using System.Numerics.Hashing;

namespace System.Drawing
{
	// Token: 0x02000047 RID: 71
	[TypeConverter(typeof(PointConverter))]
	[Serializable]
	public struct Point : IEquatable<Point>
	{
		// Token: 0x06000237 RID: 567 RVA: 0x0000702D File Offset: 0x0000522D
		public Point(int x, int y)
		{
			this.x = x;
			this.y = y;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000703D File Offset: 0x0000523D
		public Point(Size sz)
		{
			this.x = sz.Width;
			this.y = sz.Height;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00007059 File Offset: 0x00005259
		public Point(int dw)
		{
			this.x = (int)Point.LowInt16(dw);
			this.y = (int)Point.HighInt16(dw);
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600023A RID: 570 RVA: 0x00007073 File Offset: 0x00005273
		[Browsable(false)]
		public bool IsEmpty
		{
			get
			{
				return this.x == 0 && this.y == 0;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600023B RID: 571 RVA: 0x00007088 File Offset: 0x00005288
		// (set) Token: 0x0600023C RID: 572 RVA: 0x00007090 File Offset: 0x00005290
		public int X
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

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600023D RID: 573 RVA: 0x00007099 File Offset: 0x00005299
		// (set) Token: 0x0600023E RID: 574 RVA: 0x000070A1 File Offset: 0x000052A1
		public int Y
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

		// Token: 0x0600023F RID: 575 RVA: 0x000070AA File Offset: 0x000052AA
		public static implicit operator PointF(Point p)
		{
			return new PointF((float)p.X, (float)p.Y);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x000070C1 File Offset: 0x000052C1
		public static explicit operator Size(Point p)
		{
			return new Size(p.X, p.Y);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x000070D6 File Offset: 0x000052D6
		public static Point operator +(Point pt, Size sz)
		{
			return Point.Add(pt, sz);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x000070DF File Offset: 0x000052DF
		public static Point operator -(Point pt, Size sz)
		{
			return Point.Subtract(pt, sz);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x000070E8 File Offset: 0x000052E8
		public static bool operator ==(Point left, Point right)
		{
			return left.X == right.X && left.Y == right.Y;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000710C File Offset: 0x0000530C
		public static bool operator !=(Point left, Point right)
		{
			return !(left == right);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00007118 File Offset: 0x00005318
		public static Point Add(Point pt, Size sz)
		{
			return new Point(pt.X + sz.Width, pt.Y + sz.Height);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000713D File Offset: 0x0000533D
		public static Point Subtract(Point pt, Size sz)
		{
			return new Point(pt.X - sz.Width, pt.Y - sz.Height);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00007162 File Offset: 0x00005362
		public static Point Ceiling(PointF value)
		{
			return new Point((int)Math.Ceiling((double)value.X), (int)Math.Ceiling((double)value.Y));
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00007185 File Offset: 0x00005385
		public static Point Truncate(PointF value)
		{
			return new Point((int)value.X, (int)value.Y);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000719C File Offset: 0x0000539C
		public static Point Round(PointF value)
		{
			return new Point((int)Math.Round((double)value.X), (int)Math.Round((double)value.Y));
		}

		// Token: 0x0600024A RID: 586 RVA: 0x000071BF File Offset: 0x000053BF
		public override bool Equals(object obj)
		{
			return obj is Point && this.Equals((Point)obj);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x000071D7 File Offset: 0x000053D7
		public bool Equals(Point other)
		{
			return this == other;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x000071E5 File Offset: 0x000053E5
		public override int GetHashCode()
		{
			return HashHelpers.Combine(this.X, this.Y);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x000071F8 File Offset: 0x000053F8
		public void Offset(int dx, int dy)
		{
			this.X += dx;
			this.Y += dy;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00007216 File Offset: 0x00005416
		public void Offset(Point p)
		{
			this.Offset(p.X, p.Y);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000722C File Offset: 0x0000542C
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{X=",
				this.X.ToString(),
				",Y=",
				this.Y.ToString(),
				"}"
			});
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000727E File Offset: 0x0000547E
		private static short HighInt16(int n)
		{
			return (short)((n >> 16) & 65535);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000728B File Offset: 0x0000548B
		private static short LowInt16(int n)
		{
			return (short)(n & 65535);
		}

		// Token: 0x0400038B RID: 907
		public static readonly Point Empty;

		// Token: 0x0400038C RID: 908
		private int x;

		// Token: 0x0400038D RID: 909
		private int y;
	}
}
