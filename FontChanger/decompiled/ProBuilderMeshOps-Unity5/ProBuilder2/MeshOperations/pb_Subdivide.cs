using System;
using System.Collections.Generic;
using ProBuilder2.Common;

namespace ProBuilder2.MeshOperations
{
	// Token: 0x02000012 RID: 18
	public static class pb_Subdivide
	{
		// Token: 0x06000095 RID: 149 RVA: 0x0000CAF0 File Offset: 0x0000AEF0
		public static pb_ActionResult Subdivide(this pb_Object pb)
		{
			pb_Face[] array;
			return pb.Subdivide(pb.faces, out array);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000CB0C File Offset: 0x0000AF0C
		public static pb_ActionResult Subdivide(this pb_Object pb, IList<pb_Face> faces, out pb_Face[] subdividedFaces)
		{
			return pb.Connect(faces, out subdividedFaces);
		}
	}
}
