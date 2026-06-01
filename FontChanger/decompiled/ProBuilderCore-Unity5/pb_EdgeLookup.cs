using System;
using System.Collections.Generic;
using System.Linq;

namespace ProBuilder2.Common
{
	// Token: 0x0200004C RID: 76
	public class pb_EdgeLookup : IEquatable<pb_EdgeLookup>
	{
		// Token: 0x06000243 RID: 579 RVA: 0x0001EA84 File Offset: 0x0001CE84
		public pb_EdgeLookup(pb_Edge common, pb_Edge local)
		{
			this.common = common;
			this.local = local;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0001EA9A File Offset: 0x0001CE9A
		public pb_EdgeLookup(int cx, int cy, int x, int y)
		{
			this.common = new pb_Edge(cx, cy);
			this.local = new pb_Edge(x, y);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0001EABD File Offset: 0x0001CEBD
		public bool Equals(pb_EdgeLookup b)
		{
			return this.common.Equals(b.common);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0001EAD0 File Offset: 0x0001CED0
		public override bool Equals(object b)
		{
			pb_EdgeLookup pb_EdgeLookup = b as pb_EdgeLookup;
			return pb_EdgeLookup != null && this.common.Equals(pb_EdgeLookup.common);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0001EB04 File Offset: 0x0001CF04
		public static bool operator ==(pb_EdgeLookup a, pb_EdgeLookup b)
		{
			return a.Equals(b);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0001EB0D File Offset: 0x0001CF0D
		public static bool operator !=(pb_EdgeLookup a, pb_EdgeLookup b)
		{
			return !a.Equals(b);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0001EB19 File Offset: 0x0001CF19
		public override int GetHashCode()
		{
			return this.common.GetHashCode();
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0001EB28 File Offset: 0x0001CF28
		public override string ToString()
		{
			return string.Format("c({0}, {1})  l({2}, {3})  > {4}", new object[]
			{
				this.common.x,
				this.common.y,
				this.local.x,
				this.local.y,
				this.GetHashCode()
			});
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0001EBA0 File Offset: 0x0001CFA0
		public static IEnumerable<pb_EdgeLookup> GetEdgeLookup(IEnumerable<pb_Edge> edges, Dictionary<int, int> lookup)
		{
			return edges.Select<pb_Edge, pb_EdgeLookup>((pb_Edge x) => new pb_EdgeLookup(new pb_Edge(lookup[x.x], lookup[x.y]), x));
		}

		// Token: 0x040001AA RID: 426
		public pb_Edge local;

		// Token: 0x040001AB RID: 427
		public pb_Edge common;
	}
}
