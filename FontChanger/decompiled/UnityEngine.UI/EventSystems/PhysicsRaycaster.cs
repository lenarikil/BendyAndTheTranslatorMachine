using System;
using System.Collections.Generic;
using UnityEngine.UI;

namespace UnityEngine.EventSystems
{
	// Token: 0x02000072 RID: 114
	[AddComponentMenu("Event/Physics Raycaster")]
	[RequireComponent(typeof(Camera))]
	public class PhysicsRaycaster : BaseRaycaster
	{
		// Token: 0x0600067D RID: 1661 RVA: 0x0001B985 File Offset: 0x00019B85
		protected PhysicsRaycaster()
		{
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x0001B999 File Offset: 0x00019B99
		public override Camera eventCamera
		{
			get
			{
				if (this.m_EventCamera == null)
				{
					this.m_EventCamera = base.GetComponent<Camera>();
				}
				if (this.m_EventCamera == null)
				{
					return Camera.main;
				}
				return this.m_EventCamera;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x0001B9CF File Offset: 0x00019BCF
		public virtual int depth
		{
			get
			{
				if (!(this.eventCamera != null))
				{
					return 16777215;
				}
				return (int)this.eventCamera.depth;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x0001B9F1 File Offset: 0x00019BF1
		public int finalEventMask
		{
			get
			{
				if (!(this.eventCamera != null))
				{
					return -1;
				}
				return this.eventCamera.cullingMask & this.m_EventMask;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x0001BA1A File Offset: 0x00019C1A
		// (set) Token: 0x06000682 RID: 1666 RVA: 0x0001BA22 File Offset: 0x00019C22
		public LayerMask eventMask
		{
			get
			{
				return this.m_EventMask;
			}
			set
			{
				this.m_EventMask = value;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x0001BA2B File Offset: 0x00019C2B
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x0001BA33 File Offset: 0x00019C33
		public int maxRayIntersections
		{
			get
			{
				return this.m_MaxRayIntersections;
			}
			set
			{
				this.m_MaxRayIntersections = value;
			}
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0001BA3C File Offset: 0x00019C3C
		protected bool ComputeRayAndDistance(PointerEventData eventData, ref Ray ray, ref int eventDisplayIndex, ref float distanceToClipPlane)
		{
			if (this.eventCamera == null)
			{
				return false;
			}
			Vector3 vector = MultipleDisplayUtilities.RelativeMouseAtScaled(eventData.position, eventData.displayIndex);
			if (vector != Vector3.zero)
			{
				eventDisplayIndex = (int)vector.z;
				if (eventDisplayIndex != this.eventCamera.targetDisplay)
				{
					return false;
				}
			}
			else
			{
				vector = eventData.position;
			}
			if (!this.eventCamera.pixelRect.Contains(vector))
			{
				return false;
			}
			ray = this.eventCamera.ScreenPointToRay(vector);
			float z = ray.direction.z;
			distanceToClipPlane = (Mathf.Approximately(0f, z) ? float.PositiveInfinity : Mathf.Abs((this.eventCamera.farClipPlane - this.eventCamera.nearClipPlane) / z));
			return true;
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0001BB0C File Offset: 0x00019D0C
		public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
		{
			Ray ray = default(Ray);
			int num = 0;
			float num2 = 0f;
			if (!this.ComputeRayAndDistance(eventData, ref ray, ref num, ref num2))
			{
				return;
			}
			int num3;
			if (this.m_MaxRayIntersections == 0)
			{
				if (ReflectionMethodsCache.Singleton.raycast3DAll == null)
				{
					return;
				}
				this.m_Hits = ReflectionMethodsCache.Singleton.raycast3DAll(ray, num2, this.finalEventMask);
				num3 = this.m_Hits.Length;
			}
			else
			{
				if (ReflectionMethodsCache.Singleton.getRaycastNonAlloc == null)
				{
					return;
				}
				if (this.m_LastMaxRayIntersections != this.m_MaxRayIntersections)
				{
					this.m_Hits = new RaycastHit[this.m_MaxRayIntersections];
					this.m_LastMaxRayIntersections = this.m_MaxRayIntersections;
				}
				num3 = ReflectionMethodsCache.Singleton.getRaycastNonAlloc(ray, this.m_Hits, num2, this.finalEventMask);
			}
			if (num3 != 0)
			{
				if (num3 > 1)
				{
					Array.Sort<RaycastHit>(this.m_Hits, 0, num3, PhysicsRaycaster.RaycastHitComparer.instance);
				}
				int i = 0;
				int num4 = num3;
				while (i < num4)
				{
					RaycastResult raycastResult = new RaycastResult
					{
						gameObject = this.m_Hits[i].collider.gameObject,
						module = this,
						distance = this.m_Hits[i].distance,
						worldPosition = this.m_Hits[i].point,
						worldNormal = this.m_Hits[i].normal,
						screenPosition = eventData.position,
						displayIndex = num,
						index = (float)resultAppendList.Count,
						sortingLayer = 0,
						sortingOrder = 0
					};
					resultAppendList.Add(raycastResult);
					i++;
				}
			}
		}

		// Token: 0x04000232 RID: 562
		protected const int kNoEventMaskSet = -1;

		// Token: 0x04000233 RID: 563
		protected Camera m_EventCamera;

		// Token: 0x04000234 RID: 564
		[SerializeField]
		protected LayerMask m_EventMask = -1;

		// Token: 0x04000235 RID: 565
		[SerializeField]
		protected int m_MaxRayIntersections;

		// Token: 0x04000236 RID: 566
		protected int m_LastMaxRayIntersections;

		// Token: 0x04000237 RID: 567
		private RaycastHit[] m_Hits;

		// Token: 0x020000CA RID: 202
		private class RaycastHitComparer : IComparer<RaycastHit>
		{
			// Token: 0x06000769 RID: 1897 RVA: 0x0001CE2C File Offset: 0x0001B02C
			public int Compare(RaycastHit x, RaycastHit y)
			{
				return x.distance.CompareTo(y.distance);
			}

			// Token: 0x0400035D RID: 861
			public static PhysicsRaycaster.RaycastHitComparer instance = new PhysicsRaycaster.RaycastHitComparer();
		}
	}
}
