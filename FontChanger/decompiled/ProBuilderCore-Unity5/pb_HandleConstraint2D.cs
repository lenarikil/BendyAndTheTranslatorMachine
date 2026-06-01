using System;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x0200004E RID: 78
	public class pb_HandleConstraint2D
	{
		// Token: 0x06000251 RID: 593 RVA: 0x0001EE74 File Offset: 0x0001D274
		public pb_HandleConstraint2D(int x, int y)
		{
			this.x = x;
			this.y = y;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0001EE8A File Offset: 0x0001D28A
		public pb_HandleConstraint2D Inverse()
		{
			return new pb_HandleConstraint2D((this.x != 1) ? 1 : 0, (this.y != 1) ? 1 : 0);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0001EEB7 File Offset: 0x0001D2B7
		public Vector2 Mask(Vector2 v)
		{
			v.x *= (float)this.x;
			v.y *= (float)this.y;
			return v;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0001EEE4 File Offset: 0x0001D2E4
		public Vector2 InverseMask(Vector2 v)
		{
			v.x *= ((this.x != 1) ? 1f : 0f);
			v.y *= ((this.y != 1) ? 1f : 0f);
			return v;
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0001EF44 File Offset: 0x0001D344
		public static bool operator ==(pb_HandleConstraint2D a, pb_HandleConstraint2D b)
		{
			return a.x == b.x && a.y == b.y;
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0001EF68 File Offset: 0x0001D368
		public static bool operator !=(pb_HandleConstraint2D a, pb_HandleConstraint2D b)
		{
			return a.x != b.x || a.y != b.y;
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0001EF8F File Offset: 0x0001D38F
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0001EF97 File Offset: 0x0001D397
		public override bool Equals(object o)
		{
			return o is pb_HandleConstraint2D && ((pb_HandleConstraint2D)o).x == this.x && ((pb_HandleConstraint2D)o).y == this.y;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0001EFD0 File Offset: 0x0001D3D0
		public override string ToString()
		{
			return string.Concat(new object[] { "(", this.x, ", ", this.y, ")" });
		}

		// Token: 0x040001B1 RID: 433
		public int x;

		// Token: 0x040001B2 RID: 434
		public int y;

		// Token: 0x040001B3 RID: 435
		public static readonly pb_HandleConstraint2D None = new pb_HandleConstraint2D(1, 1);
	}
}
