using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x02000048 RID: 72
	public class pb_Bounds2D
	{
		// Token: 0x06000220 RID: 544 RVA: 0x0001DAB9 File Offset: 0x0001BEB9
		public pb_Bounds2D()
		{
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0001DAE2 File Offset: 0x0001BEE2
		public pb_Bounds2D(Vector2 center, Vector2 size)
		{
			this.center = center;
			this.size = size;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0001DB19 File Offset: 0x0001BF19
		public pb_Bounds2D(Vector2[] points)
		{
			this.SetWithPoints(points);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0001DB49 File Offset: 0x0001BF49
		public pb_Bounds2D(Vector2[] points, int[] indices)
		{
			this.SetWithPoints(points, indices);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0001DB7C File Offset: 0x0001BF7C
		public pb_Bounds2D(Vector2[] points, pb_Edge[] edges)
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			if (points.Length > 0 && edges.Length > 0)
			{
				num = points[edges[0].x].x;
				num3 = points[edges[0].x].y;
				num2 = num;
				num4 = num3;
				for (int i = 0; i < edges.Length; i++)
				{
					num = Mathf.Min(num, points[edges[i].x].x);
					num = Mathf.Min(num, points[edges[i].y].x);
					num3 = Mathf.Min(num3, points[edges[i].x].y);
					num3 = Mathf.Min(num3, points[edges[i].y].y);
					num2 = Mathf.Max(num2, points[edges[i].x].x);
					num2 = Mathf.Max(num2, points[edges[i].y].x);
					num4 = Mathf.Max(num4, points[edges[i].x].y);
					num4 = Mathf.Max(num4, points[edges[i].y].y);
				}
			}
			this.center = new Vector2((num + num2) / 2f, (num3 + num4) / 2f);
			this.size = new Vector3(num2 - num, num4 - num3);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0001DD2C File Offset: 0x0001C12C
		public pb_Bounds2D(Vector2[] points, int length)
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			if (points.Length > 0)
			{
				num = points[0].x;
				num3 = points[0].y;
				num2 = num;
				num4 = num3;
				for (int i = 1; i < length; i++)
				{
					num = Mathf.Min(num, points[i].x);
					num3 = Mathf.Min(num3, points[i].y);
					num2 = Mathf.Max(num2, points[i].x);
					num4 = Mathf.Max(num4, points[i].y);
				}
			}
			this.center = new Vector2((num + num2) / 2f, (num3 + num4) / 2f);
			this.size = new Vector3(num2 - num, num4 - num3);
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000226 RID: 550 RVA: 0x0001DE38 File Offset: 0x0001C238
		// (set) Token: 0x06000227 RID: 551 RVA: 0x0001DE40 File Offset: 0x0001C240
		public Vector2 size
		{
			get
			{
				return this._size;
			}
			set
			{
				this._size = value;
				this._extents.x = this._size.x * 0.5f;
				this._extents.y = this._size.y * 0.5f;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000228 RID: 552 RVA: 0x0001DE8C File Offset: 0x0001C28C
		public Vector2 extents
		{
			get
			{
				return this._extents;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000229 RID: 553 RVA: 0x0001DE94 File Offset: 0x0001C294
		public Vector2[] corners
		{
			get
			{
				return new Vector2[]
				{
					new Vector2(this.center.x - this.extents.x, this.center.y + this.extents.y),
					new Vector2(this.center.x + this.extents.x, this.center.y + this.extents.y),
					new Vector2(this.center.x - this.extents.x, this.center.y - this.extents.y),
					new Vector2(this.center.x + this.extents.x, this.center.y - this.extents.y)
				};
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0001DFC0 File Offset: 0x0001C3C0
		public bool ContainsPoint(Vector2 point)
		{
			return point.x <= this.center.x + this.extents.x && point.x >= this.center.x - this.extents.x && point.y <= this.center.y + this.extents.y && point.y >= this.center.y - this.extents.y;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0001E068 File Offset: 0x0001C468
		public bool IntersectsLineSegment(Vector2 lineStart, Vector2 lineEnd)
		{
			if (this.ContainsPoint(lineStart) || this.ContainsPoint(lineEnd))
			{
				return true;
			}
			Vector2[] corners = this.corners;
			return pb_Math.GetLineSegmentIntersect(corners[0], corners[1], lineStart, lineEnd) || pb_Math.GetLineSegmentIntersect(corners[1], corners[3], lineStart, lineEnd) || pb_Math.GetLineSegmentIntersect(corners[3], corners[2], lineStart, lineEnd) || pb_Math.GetLineSegmentIntersect(corners[2], corners[0], lineStart, lineEnd);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0001E124 File Offset: 0x0001C524
		public bool Intersects(pb_Bounds2D bounds)
		{
			Vector2 vector = this.center - bounds.center;
			Vector2 vector2 = this.size + bounds.size;
			return Mathf.Abs(vector.x) * 2f < vector2.x && Mathf.Abs(vector.y) * 2f < vector2.y;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0001E194 File Offset: 0x0001C594
		public bool Intersects(Rect rect)
		{
			Vector2 vector = this.center - rect.center;
			Vector2 vector2 = this.size + rect.size;
			return Mathf.Abs(vector.x) * 2f < vector2.x && Mathf.Abs(vector.y) * 2f < vector2.y;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0001E204 File Offset: 0x0001C604
		public void SetWithPoints(IList<Vector2> points)
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			int count = points.Count;
			if (count > 0)
			{
				num = points[0].x;
				num3 = points[0].y;
				num2 = num;
				num4 = num3;
				for (int i = 1; i < count; i++)
				{
					float x = points[i].x;
					float y = points[i].y;
					if (x < num)
					{
						num = x;
					}
					if (x > num2)
					{
						num2 = x;
					}
					if (y < num3)
					{
						num3 = y;
					}
					if (y > num4)
					{
						num4 = y;
					}
				}
			}
			this.center.x = (num + num2) / 2f;
			this.center.y = (num3 + num4) / 2f;
			this._size.x = num2 - num;
			this._size.y = num4 - num3;
			this._extents.x = this._size.x * 0.5f;
			this._extents.y = this._size.y * 0.5f;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0001E344 File Offset: 0x0001C744
		public void SetWithPoints(IList<Vector2> points, IList<int> indices)
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			if (points.Count > 0 && indices.Count > 0)
			{
				num = points[indices[0]].x;
				num3 = points[indices[0]].y;
				num2 = num;
				num4 = num3;
				for (int i = 1; i < indices.Count; i++)
				{
					float x = points[indices[i]].x;
					float y = points[indices[i]].y;
					if (x < num)
					{
						num = x;
					}
					if (x > num2)
					{
						num2 = x;
					}
					if (y < num3)
					{
						num3 = y;
					}
					if (y > num4)
					{
						num4 = y;
					}
				}
			}
			this.center.x = (num + num2) / 2f;
			this.center.y = (num3 + num4) / 2f;
			this._size.x = num2 - num;
			this._size.y = num4 - num3;
			this._extents.x = this._size.x * 0.5f;
			this._extents.y = this._size.y * 0.5f;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0001E4A8 File Offset: 0x0001C8A8
		public static Vector2 Center(Vector2[] points, int length = -1)
		{
			int num = ((length >= 1) ? length : points.Length);
			float num2 = points[0].x;
			float num3 = points[0].y;
			float num4 = num2;
			float num5 = num3;
			for (int i = 1; i < num; i++)
			{
				float x = points[i].x;
				float y = points[i].y;
				if (x < num2)
				{
					num2 = x;
				}
				if (x > num4)
				{
					num4 = x;
				}
				if (y < num3)
				{
					num3 = y;
				}
				if (y > num5)
				{
					num5 = y;
				}
			}
			return new Vector2((num2 + num4) / 2f, (num3 + num5) / 2f);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0001E578 File Offset: 0x0001C978
		public static Vector2 Center(Vector2[] points, int[] indices)
		{
			int num = indices.Length;
			float num2 = points[indices[0]].x;
			float num3 = points[indices[0]].y;
			float num4 = num2;
			float num5 = num3;
			for (int i = 1; i < num; i++)
			{
				float x = points[indices[i]].x;
				float y = points[indices[i]].y;
				if (x < num2)
				{
					num2 = x;
				}
				if (x > num4)
				{
					num4 = x;
				}
				if (y < num3)
				{
					num3 = y;
				}
				if (y > num5)
				{
					num5 = y;
				}
			}
			return new Vector2((num2 + num4) / 2f, (num3 + num5) / 2f);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0001E640 File Offset: 0x0001CA40
		public override string ToString()
		{
			return string.Concat(new object[] { "[cen: ", this.center, " size: ", this.size, "]" });
		}

		// Token: 0x0400019F RID: 415
		public Vector2 center = Vector2.zero;

		// Token: 0x040001A0 RID: 416
		[SerializeField]
		private Vector2 _size = Vector2.zero;

		// Token: 0x040001A1 RID: 417
		[SerializeField]
		private Vector2 _extents = Vector2.zero;
	}
}
