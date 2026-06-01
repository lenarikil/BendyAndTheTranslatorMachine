using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Unity.AI.Navigation
{
	// Token: 0x02000004 RID: 4
	[ExecuteAlways]
	[DefaultExecutionOrder(-101)]
	[AddComponentMenu("Navigation/NavMeshLink", 33)]
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.ai.navigation@1.1/manual/NavMeshLink.html")]
	public class NavMeshLink : MonoBehaviour
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020BE File Offset: 0x000002BE
		// (set) Token: 0x06000004 RID: 4 RVA: 0x000020C6 File Offset: 0x000002C6
		public int agentTypeID
		{
			get
			{
				return this.m_AgentTypeID;
			}
			set
			{
				this.m_AgentTypeID = value;
				this.UpdateLink();
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000020D5 File Offset: 0x000002D5
		// (set) Token: 0x06000006 RID: 6 RVA: 0x000020DD File Offset: 0x000002DD
		public Vector3 startPoint
		{
			get
			{
				return this.m_StartPoint;
			}
			set
			{
				this.m_StartPoint = value;
				this.UpdateLink();
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000020EC File Offset: 0x000002EC
		// (set) Token: 0x06000008 RID: 8 RVA: 0x000020F4 File Offset: 0x000002F4
		public Vector3 endPoint
		{
			get
			{
				return this.m_EndPoint;
			}
			set
			{
				this.m_EndPoint = value;
				this.UpdateLink();
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002103 File Offset: 0x00000303
		// (set) Token: 0x0600000A RID: 10 RVA: 0x0000210B File Offset: 0x0000030B
		public float width
		{
			get
			{
				return this.m_Width;
			}
			set
			{
				this.m_Width = value;
				this.UpdateLink();
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000B RID: 11 RVA: 0x0000211A File Offset: 0x0000031A
		// (set) Token: 0x0600000C RID: 12 RVA: 0x00002122 File Offset: 0x00000322
		public int costModifier
		{
			get
			{
				return this.m_CostModifier;
			}
			set
			{
				this.m_CostModifier = value;
				this.UpdateLink();
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002131 File Offset: 0x00000331
		// (set) Token: 0x0600000E RID: 14 RVA: 0x00002139 File Offset: 0x00000339
		public bool bidirectional
		{
			get
			{
				return this.m_Bidirectional;
			}
			set
			{
				this.m_Bidirectional = value;
				this.UpdateLink();
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002148 File Offset: 0x00000348
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00002150 File Offset: 0x00000350
		public bool autoUpdate
		{
			get
			{
				return this.m_AutoUpdatePosition;
			}
			set
			{
				this.SetAutoUpdate(value);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002159 File Offset: 0x00000359
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00002161 File Offset: 0x00000361
		public int area
		{
			get
			{
				return this.m_Area;
			}
			set
			{
				this.m_Area = value;
				this.UpdateLink();
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002170 File Offset: 0x00000370
		private void OnEnable()
		{
			this.AddLink();
			if (this.m_AutoUpdatePosition && this.m_LinkInstance.valid)
			{
				NavMeshLink.AddTracking(this);
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002193 File Offset: 0x00000393
		private void OnDisable()
		{
			NavMeshLink.RemoveTracking(this);
			this.m_LinkInstance.Remove();
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000021A6 File Offset: 0x000003A6
		public void UpdateLink()
		{
			this.m_LinkInstance.Remove();
			this.AddLink();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000021B9 File Offset: 0x000003B9
		private static void AddTracking(NavMeshLink link)
		{
			if (NavMeshLink.s_Tracked.Count == 0)
			{
				NavMesh.onPreUpdate = (NavMesh.OnNavMeshPreUpdate)Delegate.Combine(NavMesh.onPreUpdate, new NavMesh.OnNavMeshPreUpdate(NavMeshLink.UpdateTrackedInstances));
			}
			NavMeshLink.s_Tracked.Add(link);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000021F2 File Offset: 0x000003F2
		private static void RemoveTracking(NavMeshLink link)
		{
			NavMeshLink.s_Tracked.Remove(link);
			if (NavMeshLink.s_Tracked.Count == 0)
			{
				NavMesh.onPreUpdate = (NavMesh.OnNavMeshPreUpdate)Delegate.Remove(NavMesh.onPreUpdate, new NavMesh.OnNavMeshPreUpdate(NavMeshLink.UpdateTrackedInstances));
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000222C File Offset: 0x0000042C
		private void SetAutoUpdate(bool value)
		{
			if (this.m_AutoUpdatePosition == value)
			{
				return;
			}
			this.m_AutoUpdatePosition = value;
			if (value)
			{
				NavMeshLink.AddTracking(this);
				return;
			}
			NavMeshLink.RemoveTracking(this);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002250 File Offset: 0x00000450
		private void AddLink()
		{
			this.m_LinkInstance = NavMesh.AddLink(new NavMeshLinkData
			{
				startPosition = this.m_StartPoint,
				endPosition = this.m_EndPoint,
				width = this.m_Width,
				costModifier = (float)this.m_CostModifier,
				bidirectional = this.m_Bidirectional,
				area = this.m_Area,
				agentTypeID = this.m_AgentTypeID
			}, base.transform.position, base.transform.rotation);
			if (this.m_LinkInstance.valid)
			{
				this.m_LinkInstance.owner = this;
			}
			this.m_LastPosition = base.transform.position;
			this.m_LastRotation = base.transform.rotation;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000231E File Offset: 0x0000051E
		private bool HasTransformChanged()
		{
			return this.m_LastPosition != base.transform.position || this.m_LastRotation != base.transform.rotation;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002355 File Offset: 0x00000555
		private void OnDidApplyAnimationProperties()
		{
			this.UpdateLink();
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002360 File Offset: 0x00000560
		private static void UpdateTrackedInstances()
		{
			foreach (NavMeshLink navMeshLink in NavMeshLink.s_Tracked)
			{
				if (navMeshLink.HasTransformChanged())
				{
					navMeshLink.UpdateLink();
				}
			}
		}

		// Token: 0x04000005 RID: 5
		[SerializeField]
		private int m_AgentTypeID;

		// Token: 0x04000006 RID: 6
		[SerializeField]
		private Vector3 m_StartPoint = new Vector3(0f, 0f, -2.5f);

		// Token: 0x04000007 RID: 7
		[SerializeField]
		private Vector3 m_EndPoint = new Vector3(0f, 0f, 2.5f);

		// Token: 0x04000008 RID: 8
		[SerializeField]
		private float m_Width;

		// Token: 0x04000009 RID: 9
		[SerializeField]
		private int m_CostModifier = -1;

		// Token: 0x0400000A RID: 10
		[SerializeField]
		private bool m_Bidirectional = true;

		// Token: 0x0400000B RID: 11
		[SerializeField]
		private bool m_AutoUpdatePosition;

		// Token: 0x0400000C RID: 12
		[SerializeField]
		private int m_Area;

		// Token: 0x0400000D RID: 13
		private NavMeshLinkInstance m_LinkInstance;

		// Token: 0x0400000E RID: 14
		private Vector3 m_LastPosition = Vector3.zero;

		// Token: 0x0400000F RID: 15
		private Quaternion m_LastRotation = Quaternion.identity;

		// Token: 0x04000010 RID: 16
		private static readonly List<NavMeshLink> s_Tracked = new List<NavMeshLink>();
	}
}
