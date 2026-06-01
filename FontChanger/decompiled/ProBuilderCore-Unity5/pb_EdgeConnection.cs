using System;
using System.Collections.Generic;

namespace ProBuilder2.Common
{
	// Token: 0x0200004B RID: 75
	[Obsolete("Use pb_ConnectEdges class directly.")]
	public class pb_EdgeConnection : IEquatable<pb_EdgeConnection>
	{
		// Token: 0x0600023B RID: 571 RVA: 0x0001E979 File Offset: 0x0001CD79
		public pb_EdgeConnection(pb_Face face, List<pb_Edge> edges)
		{
			this.face = face;
			this.edges = edges;
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600023C RID: 572 RVA: 0x0001E98F File Offset: 0x0001CD8F
		public bool isValid
		{
			get
			{
				return this.edges != null && this.edges.Count > 1;
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0001E9AD File Offset: 0x0001CDAD
		public override bool Equals(object b)
		{
			return b is pb_EdgeConnection && this.face == ((pb_EdgeConnection)b).face;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0001E9D3 File Offset: 0x0001CDD3
		public bool Equals(pb_EdgeConnection fc)
		{
			return this.face == fc.face;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0001E9E3 File Offset: 0x0001CDE3
		public static explicit operator pb_Face(pb_EdgeConnection fc)
		{
			return fc.face;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0001E9EB File Offset: 0x0001CDEB
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0001E9F3 File Offset: 0x0001CDF3
		public override string ToString()
		{
			return this.face.ToString() + " : " + this.edges.ToString<pb_Edge>(", ");
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0001EA1C File Offset: 0x0001CE1C
		public static List<int> AllTriangles(List<pb_EdgeConnection> ec)
		{
			List<pb_Edge> list = new List<pb_Edge>();
			foreach (pb_EdgeConnection pb_EdgeConnection in ec)
			{
				list.AddRange(pb_EdgeConnection.edges);
			}
			return list.AllTriangles();
		}

		// Token: 0x040001A8 RID: 424
		public pb_Face face;

		// Token: 0x040001A9 RID: 425
		public List<pb_Edge> edges;
	}
}
