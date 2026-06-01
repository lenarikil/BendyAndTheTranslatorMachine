using System;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x0200004F RID: 79
	public struct pb_IntVec3 : IEquatable<pb_IntVec3>
	{
		// Token: 0x0600025B RID: 603 RVA: 0x0001F02A File Offset: 0x0001D42A
		public pb_IntVec3(Vector3 vector)
		{
			this.vec = vector;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0001F033 File Offset: 0x0001D433
		public float x
		{
			get
			{
				return this.vec.x;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0001F040 File Offset: 0x0001D440
		public float y
		{
			get
			{
				return this.vec.y;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600025E RID: 606 RVA: 0x0001F04D File Offset: 0x0001D44D
		public float z
		{
			get
			{
				return this.vec.z;
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0001F05A File Offset: 0x0001D45A
		public override string ToString()
		{
			return string.Format("({0:F2}, {1:F2}, {2:F2})", this.x, this.y, this.z);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0001F087 File Offset: 0x0001D487
		public static bool operator ==(pb_IntVec3 a, pb_IntVec3 b)
		{
			return a.Equals(b);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0001F091 File Offset: 0x0001D491
		public static bool operator !=(pb_IntVec3 a, pb_IntVec3 b)
		{
			return !(a == b);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0001F0A0 File Offset: 0x0001D4A0
		public bool Equals(pb_IntVec3 p)
		{
			return pb_IntVec3.round(this.x) == pb_IntVec3.round(p.x) && pb_IntVec3.round(this.y) == pb_IntVec3.round(p.y) && pb_IntVec3.round(this.z) == pb_IntVec3.round(p.z);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0001F104 File Offset: 0x0001D504
		public bool Equals(Vector3 p)
		{
			return pb_IntVec3.round(this.x) == pb_IntVec3.round(p.x) && pb_IntVec3.round(this.y) == pb_IntVec3.round(p.y) && pb_IntVec3.round(this.z) == pb_IntVec3.round(p.z);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0001F165 File Offset: 0x0001D565
		public override bool Equals(object b)
		{
			return (b is pb_IntVec3 && this.Equals((pb_IntVec3)b)) || (b is Vector3 && this.Equals((Vector3)b));
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0001F1A0 File Offset: 0x0001D5A0
		public override int GetHashCode()
		{
			return pb_Vector.GetHashCode(this.vec);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0001F1AD File Offset: 0x0001D5AD
		private static int round(float v)
		{
			return Convert.ToInt32(v * 1000f);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0001F1BB File Offset: 0x0001D5BB
		public static implicit operator Vector3(pb_IntVec3 p)
		{
			return p.vec;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0001F1C4 File Offset: 0x0001D5C4
		public static implicit operator pb_IntVec3(Vector3 p)
		{
			return new pb_IntVec3(p);
		}

		// Token: 0x040001B4 RID: 436
		public Vector3 vec;

		// Token: 0x040001B5 RID: 437
		public const float RESOLUTION = 1000f;
	}
}
