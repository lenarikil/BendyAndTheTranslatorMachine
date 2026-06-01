using System;
using System.Collections.Generic;
using System.Linq;

namespace ProBuilder2.Common
{
	// Token: 0x0200005A RID: 90
	public class pb_VertexConnection : IEquatable<pb_VertexConnection>
	{
		// Token: 0x0600029B RID: 667 RVA: 0x00020983 File Offset: 0x0001ED83
		public pb_VertexConnection(pb_Face face, List<int> indices)
		{
			this.face = face;
			this.indices = indices;
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600029C RID: 668 RVA: 0x00020999 File Offset: 0x0001ED99
		public bool isValid
		{
			get
			{
				return this.indices != null && this.indices.Count > 1;
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x000209B7 File Offset: 0x0001EDB7
		public pb_VertexConnection Distinct(pb_IntArray[] sharedIndices)
		{
			return new pb_VertexConnection(this.face, sharedIndices.UniqueIndicesWithValues(this.indices).ToList<int>());
		}

		// Token: 0x0600029E RID: 670 RVA: 0x000209D5 File Offset: 0x0001EDD5
		public override bool Equals(object b)
		{
			return b is pb_VertexConnection && this.face == ((pb_VertexConnection)b).face;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x000209FB File Offset: 0x0001EDFB
		public bool Equals(pb_VertexConnection vc)
		{
			return this.face == vc.face;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00020A0B File Offset: 0x0001EE0B
		public static implicit operator pb_Face(pb_VertexConnection vc)
		{
			return vc.face;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00020A13 File Offset: 0x0001EE13
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00020A1B File Offset: 0x0001EE1B
		public override string ToString()
		{
			return this.face.ToString() + " : " + this.indices.ToString<int>(", ");
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00020A44 File Offset: 0x0001EE44
		public static List<int> AllTriangles(List<pb_VertexConnection> vcs)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < vcs.Count; i++)
			{
				list.AddRange(vcs[i].indices);
			}
			return list;
		}

		// Token: 0x040001E0 RID: 480
		public pb_Face face;

		// Token: 0x040001E1 RID: 481
		public List<int> indices;
	}
}
