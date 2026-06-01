using System;
using System.Collections.Generic;
using UnityEngine;

namespace Unity.AI.Navigation
{
	// Token: 0x02000006 RID: 6
	[ExecuteAlways]
	[AddComponentMenu("Navigation/NavMeshModifierVolume", 31)]
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.ai.navigation@1.1/manual/NavMeshModifierVolume.html")]
	public class NavMeshModifierVolume : MonoBehaviour
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000031 RID: 49 RVA: 0x0000252C File Offset: 0x0000072C
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00002534 File Offset: 0x00000734
		public Vector3 size
		{
			get
			{
				return this.m_Size;
			}
			set
			{
				this.m_Size = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000033 RID: 51 RVA: 0x0000253D File Offset: 0x0000073D
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00002545 File Offset: 0x00000745
		public Vector3 center
		{
			get
			{
				return this.m_Center;
			}
			set
			{
				this.m_Center = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000035 RID: 53 RVA: 0x0000254E File Offset: 0x0000074E
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002556 File Offset: 0x00000756
		public int area
		{
			get
			{
				return this.m_Area;
			}
			set
			{
				this.m_Area = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000037 RID: 55 RVA: 0x0000255F File Offset: 0x0000075F
		public static List<NavMeshModifierVolume> activeModifiers
		{
			get
			{
				return NavMeshModifierVolume.s_NavMeshModifiers;
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002566 File Offset: 0x00000766
		private void OnEnable()
		{
			if (!NavMeshModifierVolume.s_NavMeshModifiers.Contains(this))
			{
				NavMeshModifierVolume.s_NavMeshModifiers.Add(this);
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002580 File Offset: 0x00000780
		private void OnDisable()
		{
			NavMeshModifierVolume.s_NavMeshModifiers.Remove(this);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000258E File Offset: 0x0000078E
		public bool AffectsAgentType(int agentTypeID)
		{
			return this.m_AffectedAgents.Count != 0 && (this.m_AffectedAgents[0] == -1 || this.m_AffectedAgents.IndexOf(agentTypeID) != -1);
		}

		// Token: 0x04000019 RID: 25
		[SerializeField]
		private Vector3 m_Size = new Vector3(4f, 3f, 4f);

		// Token: 0x0400001A RID: 26
		[SerializeField]
		private Vector3 m_Center = new Vector3(0f, 1f, 0f);

		// Token: 0x0400001B RID: 27
		[SerializeField]
		private int m_Area;

		// Token: 0x0400001C RID: 28
		[SerializeField]
		private List<int> m_AffectedAgents = new List<int>(new int[] { -1 });

		// Token: 0x0400001D RID: 29
		private static readonly List<NavMeshModifierVolume> s_NavMeshModifiers = new List<NavMeshModifierVolume>();
	}
}
