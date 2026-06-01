using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x02000047 RID: 71
	[Serializable]
	public struct pb_BezierPoint
	{
		// Token: 0x06000218 RID: 536 RVA: 0x0001D68B File Offset: 0x0001BA8B
		public pb_BezierPoint(Vector3 position, Vector3 tangentIn, Vector3 tangentOut, Quaternion rotation)
		{
			this.position = position;
			this.tangentIn = tangentIn;
			this.tangentOut = tangentOut;
			this.rotation = rotation;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0001D6AC File Offset: 0x0001BAAC
		public void EnforceTangentMode(pb_BezierTangentDirection master, pb_BezierTangentMode mode)
		{
			if (mode == pb_BezierTangentMode.Aligned)
			{
				if (master == pb_BezierTangentDirection.In)
				{
					this.tangentOut = this.position + (this.tangentOut - this.position).normalized * (this.tangentIn - this.position).magnitude;
				}
				else
				{
					this.tangentIn = this.position + (this.tangentIn - this.position).normalized * (this.tangentOut - this.position).magnitude;
				}
			}
			else if (mode == pb_BezierTangentMode.Mirrored)
			{
				if (master == pb_BezierTangentDirection.In)
				{
					this.tangentOut = this.position - (this.tangentIn - this.position);
				}
				else
				{
					this.tangentIn = this.position - (this.tangentOut - this.position);
				}
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0001D7B8 File Offset: 0x0001BBB8
		public void SetPosition(Vector3 position)
		{
			Vector3 vector = position - this.position;
			this.position = position;
			this.tangentIn += vector;
			this.tangentOut += vector;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0001D7FD File Offset: 0x0001BBFD
		public void SetTangentIn(Vector3 tangent, pb_BezierTangentMode mode)
		{
			this.tangentIn = tangent;
			this.EnforceTangentMode(pb_BezierTangentDirection.In, mode);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0001D80E File Offset: 0x0001BC0E
		public void SetTangentOut(Vector3 tangent, pb_BezierTangentMode mode)
		{
			this.tangentOut = tangent;
			this.EnforceTangentMode(pb_BezierTangentDirection.Out, mode);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0001D820 File Offset: 0x0001BC20
		public static Vector3 QuadraticPosition(pb_BezierPoint a, pb_BezierPoint b, float t)
		{
			float num = (1f - t) * (1f - t) * a.position.x + 2f * (1f - t) * t * a.tangentOut.x + t * t * b.position.x;
			float num2 = (1f - t) * (1f - t) * a.position.y + 2f * (1f - t) * t * a.tangentOut.y + t * t * b.position.y;
			float num3 = (1f - t) * (1f - t) * a.position.z + 2f * (1f - t) * t * a.tangentOut.z + t * t * b.position.z;
			return new Vector3(num, num2, num3);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0001D918 File Offset: 0x0001BD18
		public static Vector3 CubicPosition(pb_BezierPoint a, pb_BezierPoint b, float t)
		{
			t = Mathf.Clamp01(t);
			float num = 1f - t;
			return num * num * num * a.position + 3f * num * num * t * a.tangentOut + 3f * num * t * t * b.tangentIn + t * t * t * b.position;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0001D994 File Offset: 0x0001BD94
		public static Vector3 GetLookDirection(IList<pb_BezierPoint> points, int index, int previous, int next)
		{
			if (previous < 0)
			{
				return (points[index].position - pb_BezierPoint.QuadraticPosition(points[index], points[next], 0.1f)).normalized;
			}
			if (next < 0)
			{
				return (pb_BezierPoint.QuadraticPosition(points[index], points[previous], 0.1f) - points[index].position).normalized;
			}
			if (next > -1 && previous > -1)
			{
				Vector3 normalized = (pb_BezierPoint.QuadraticPosition(points[index], points[previous], 0.1f) - points[index].position).normalized;
				Vector3 normalized2 = (pb_BezierPoint.QuadraticPosition(points[index], points[next], 0.1f) - points[index].position).normalized;
				return ((normalized + normalized2) * 0.5f).normalized;
			}
			return Vector3.forward;
		}

		// Token: 0x0400019B RID: 411
		public Vector3 position;

		// Token: 0x0400019C RID: 412
		public Vector3 tangentIn;

		// Token: 0x0400019D RID: 413
		public Vector3 tangentOut;

		// Token: 0x0400019E RID: 414
		public Quaternion rotation;
	}
}
