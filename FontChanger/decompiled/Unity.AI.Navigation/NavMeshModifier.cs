using System;
using System.Collections.Generic;
using UnityEngine;

namespace Unity.AI.Navigation
{
	// Token: 0x02000005 RID: 5
	[ExecuteAlways]
	[AddComponentMenu("Navigation/NavMeshModifier", 32)]
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.ai.navigation@1.1/manual/NavMeshModifier.html")]
	public class NavMeshModifier : MonoBehaviour
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002433 File Offset: 0x00000633
		// (set) Token: 0x06000020 RID: 32 RVA: 0x0000243B File Offset: 0x0000063B
		public bool overrideArea
		{
			get
			{
				return this.m_OverrideArea;
			}
			set
			{
				this.m_OverrideArea = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002444 File Offset: 0x00000644
		// (set) Token: 0x06000022 RID: 34 RVA: 0x0000244C File Offset: 0x0000064C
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002455 File Offset: 0x00000655
		// (set) Token: 0x06000024 RID: 36 RVA: 0x0000245D File Offset: 0x0000065D
		public bool overrideGenerateLinks
		{
			get
			{
				return this.m_OverrideGenerateLinks;
			}
			set
			{
				this.m_OverrideGenerateLinks = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002466 File Offset: 0x00000666
		// (set) Token: 0x06000026 RID: 38 RVA: 0x0000246E File Offset: 0x0000066E
		public bool generateLinks
		{
			get
			{
				return this.m_GenerateLinks;
			}
			set
			{
				this.m_GenerateLinks = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002477 File Offset: 0x00000677
		// (set) Token: 0x06000028 RID: 40 RVA: 0x0000247F File Offset: 0x0000067F
		public bool ignoreFromBuild
		{
			get
			{
				return this.m_IgnoreFromBuild;
			}
			set
			{
				this.m_IgnoreFromBuild = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002488 File Offset: 0x00000688
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00002490 File Offset: 0x00000690
		public bool applyToChildren
		{
			get
			{
				return this.m_ApplyToChildren;
			}
			set
			{
				this.m_ApplyToChildren = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002499 File Offset: 0x00000699
		public static List<NavMeshModifier> activeModifiers
		{
			get
			{
				return NavMeshModifier.s_NavMeshModifiers;
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000024A0 File Offset: 0x000006A0
		private void OnEnable()
		{
			if (!NavMeshModifier.s_NavMeshModifiers.Contains(this))
			{
				NavMeshModifier.s_NavMeshModifiers.Add(this);
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000024BA File Offset: 0x000006BA
		private void OnDisable()
		{
			NavMeshModifier.s_NavMeshModifiers.Remove(this);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000024C8 File Offset: 0x000006C8
		public bool AffectsAgentType(int agentTypeID)
		{
			return this.m_AffectedAgents.Count != 0 && (this.m_AffectedAgents[0] == -1 || this.m_AffectedAgents.IndexOf(agentTypeID) != -1);
		}

		// Token: 0x04000011 RID: 17
		[SerializeField]
		private bool m_OverrideArea;

		// Token: 0x04000012 RID: 18
		[SerializeField]
		private int m_Area;

		// Token: 0x04000013 RID: 19
		[SerializeField]
		private bool m_OverrideGenerateLinks;

		// Token: 0x04000014 RID: 20
		[SerializeField]
		private bool m_GenerateLinks;

		// Token: 0x04000015 RID: 21
		[SerializeField]
		private bool m_IgnoreFromBuild;

		// Token: 0x04000016 RID: 22
		[SerializeField]
		private bool m_ApplyToChildren = true;

		// Token: 0x04000017 RID: 23
		[SerializeField]
		private List<int> m_AffectedAgents = new List<int>(new int[] { -1 });

		// Token: 0x04000018 RID: 24
		private static readonly List<NavMeshModifier> s_NavMeshModifiers = new List<NavMeshModifier>();
	}
}
