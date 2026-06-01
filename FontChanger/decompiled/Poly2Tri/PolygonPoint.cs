using System;

namespace Poly2Tri
{
	// Token: 0x02000004 RID: 4
	public class PolygonPoint : TriangulationPoint
	{
		// Token: 0x0600001D RID: 29 RVA: 0x00002568 File Offset: 0x00000768
		public PolygonPoint(double x, double y, int index = -1)
			: base(x, y, index)
		{
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002573 File Offset: 0x00000773
		// (set) Token: 0x0600001F RID: 31 RVA: 0x0000257B File Offset: 0x0000077B
		public PolygonPoint Next { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002584 File Offset: 0x00000784
		// (set) Token: 0x06000021 RID: 33 RVA: 0x0000258C File Offset: 0x0000078C
		public PolygonPoint Previous { get; set; }
	}
}
