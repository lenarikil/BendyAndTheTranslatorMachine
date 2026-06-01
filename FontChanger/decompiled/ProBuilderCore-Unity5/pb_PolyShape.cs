using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x02000036 RID: 54
	[AddComponentMenu("")]
	[DisallowMultipleComponent]
	[ProGridsConditionalSnap]
	public class pb_PolyShape : MonoBehaviour
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00016B64 File Offset: 0x00014F64
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00016B89 File Offset: 0x00014F89
		public pb_Object mesh
		{
			get
			{
				if (this.m_Mesh == null)
				{
					this.m_Mesh = base.GetComponent<pb_Object>();
				}
				return this.m_Mesh;
			}
			set
			{
				this.m_Mesh = value;
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00016B92 File Offset: 0x00014F92
		private bool IsSnapEnabled()
		{
			return this.isOnGrid;
		}

		// Token: 0x04000146 RID: 326
		public List<Vector3> points = new List<Vector3>();

		// Token: 0x04000147 RID: 327
		public float extrude;

		// Token: 0x04000148 RID: 328
		public pb_PolyShape.PolyEditMode polyEditMode;

		// Token: 0x04000149 RID: 329
		public bool flipNormals;

		// Token: 0x0400014A RID: 330
		private pb_Object m_Mesh;

		// Token: 0x0400014B RID: 331
		public bool isOnGrid = true;

		// Token: 0x02000037 RID: 55
		public enum PolyEditMode
		{
			// Token: 0x0400014D RID: 333
			None,
			// Token: 0x0400014E RID: 334
			Path,
			// Token: 0x0400014F RID: 335
			Height,
			// Token: 0x04000150 RID: 336
			Edit
		}
	}
}
