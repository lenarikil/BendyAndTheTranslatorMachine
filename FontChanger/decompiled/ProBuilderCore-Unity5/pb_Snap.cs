using System;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x0200003E RID: 62
	public static class pb_Snap
	{
		// Token: 0x06000203 RID: 515 RVA: 0x0001C732 File Offset: 0x0001AB32
		public static Vector3 SnapValue(Vector3 vertex, float snpVal)
		{
			return new Vector3(snpVal * Mathf.Round(vertex.x / snpVal), snpVal * Mathf.Round(vertex.y / snpVal), snpVal * Mathf.Round(vertex.z / snpVal));
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0001C769 File Offset: 0x0001AB69
		public static float SnapValue(float val, float snpVal)
		{
			return snpVal * Mathf.Round(val / snpVal);
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0001C778 File Offset: 0x0001AB78
		public static Vector3 SnapValue(Vector3 vertex, Vector3 snap)
		{
			float x = vertex.x;
			float y = vertex.y;
			float z = vertex.z;
			Vector3 vector = new Vector3((Mathf.Abs(snap.x) >= 0.0001f) ? (snap.x * Mathf.Round(x / snap.x)) : x, (Mathf.Abs(snap.y) >= 0.0001f) ? (snap.y * Mathf.Round(y / snap.y)) : y, (Mathf.Abs(snap.z) >= 0.0001f) ? (snap.z * Mathf.Round(z / snap.z)) : z);
			return vector;
		}
	}
}
