using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

namespace Unity.AI.Navigation
{
	// Token: 0x02000008 RID: 8
	[ExecuteAlways]
	[DefaultExecutionOrder(-102)]
	[AddComponentMenu("Navigation/NavMeshSurface", 30)]
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.ai.navigation@1.1/manual/NavMeshSurface.html")]
	public class NavMeshSurface : MonoBehaviour
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600003D RID: 61 RVA: 0x0000262C File Offset: 0x0000082C
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002634 File Offset: 0x00000834
		public int agentTypeID
		{
			get
			{
				return this.m_AgentTypeID;
			}
			set
			{
				this.m_AgentTypeID = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600003F RID: 63 RVA: 0x0000263D File Offset: 0x0000083D
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00002645 File Offset: 0x00000845
		public CollectObjects collectObjects
		{
			get
			{
				return this.m_CollectObjects;
			}
			set
			{
				this.m_CollectObjects = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0000264E File Offset: 0x0000084E
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00002656 File Offset: 0x00000856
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

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000043 RID: 67 RVA: 0x0000265F File Offset: 0x0000085F
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00002667 File Offset: 0x00000867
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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002670 File Offset: 0x00000870
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002678 File Offset: 0x00000878
		public LayerMask layerMask
		{
			get
			{
				return this.m_LayerMask;
			}
			set
			{
				this.m_LayerMask = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002681 File Offset: 0x00000881
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00002689 File Offset: 0x00000889
		public NavMeshCollectGeometry useGeometry
		{
			get
			{
				return this.m_UseGeometry;
			}
			set
			{
				this.m_UseGeometry = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002692 File Offset: 0x00000892
		// (set) Token: 0x0600004A RID: 74 RVA: 0x0000269A File Offset: 0x0000089A
		public int defaultArea
		{
			get
			{
				return this.m_DefaultArea;
			}
			set
			{
				this.m_DefaultArea = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000026A3 File Offset: 0x000008A3
		// (set) Token: 0x0600004C RID: 76 RVA: 0x000026AB File Offset: 0x000008AB
		public bool ignoreNavMeshAgent
		{
			get
			{
				return this.m_IgnoreNavMeshAgent;
			}
			set
			{
				this.m_IgnoreNavMeshAgent = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000026B4 File Offset: 0x000008B4
		// (set) Token: 0x0600004E RID: 78 RVA: 0x000026BC File Offset: 0x000008BC
		public bool ignoreNavMeshObstacle
		{
			get
			{
				return this.m_IgnoreNavMeshObstacle;
			}
			set
			{
				this.m_IgnoreNavMeshObstacle = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000026C5 File Offset: 0x000008C5
		// (set) Token: 0x06000050 RID: 80 RVA: 0x000026CD File Offset: 0x000008CD
		public bool overrideTileSize
		{
			get
			{
				return this.m_OverrideTileSize;
			}
			set
			{
				this.m_OverrideTileSize = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000026D6 File Offset: 0x000008D6
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000026DE File Offset: 0x000008DE
		public int tileSize
		{
			get
			{
				return this.m_TileSize;
			}
			set
			{
				this.m_TileSize = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000026E7 File Offset: 0x000008E7
		// (set) Token: 0x06000054 RID: 84 RVA: 0x000026EF File Offset: 0x000008EF
		public bool overrideVoxelSize
		{
			get
			{
				return this.m_OverrideVoxelSize;
			}
			set
			{
				this.m_OverrideVoxelSize = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000055 RID: 85 RVA: 0x000026F8 File Offset: 0x000008F8
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00002700 File Offset: 0x00000900
		public float voxelSize
		{
			get
			{
				return this.m_VoxelSize;
			}
			set
			{
				this.m_VoxelSize = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002709 File Offset: 0x00000909
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00002711 File Offset: 0x00000911
		public float minRegionArea
		{
			get
			{
				return this.m_MinRegionArea;
			}
			set
			{
				this.m_MinRegionArea = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000059 RID: 89 RVA: 0x0000271A File Offset: 0x0000091A
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00002722 File Offset: 0x00000922
		public bool buildHeightMesh
		{
			get
			{
				return this.m_BuildHeightMesh;
			}
			set
			{
				this.m_BuildHeightMesh = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600005B RID: 91 RVA: 0x0000272B File Offset: 0x0000092B
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00002733 File Offset: 0x00000933
		public NavMeshData navMeshData
		{
			get
			{
				return this.m_NavMeshData;
			}
			set
			{
				this.m_NavMeshData = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600005D RID: 93 RVA: 0x0000273C File Offset: 0x0000093C
		internal NavMeshDataInstance navMeshDataInstance
		{
			get
			{
				return this.m_NavMeshDataInstance;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002744 File Offset: 0x00000944
		public static List<NavMeshSurface> activeSurfaces
		{
			get
			{
				return NavMeshSurface.s_NavMeshSurfaces;
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000274C File Offset: 0x0000094C
		private Bounds GetInflatedBounds()
		{
			NavMeshBuildSettings settingsByID = NavMesh.GetSettingsByID(this.m_AgentTypeID);
			float num = ((settingsByID.agentTypeID != -1) ? settingsByID.agentRadius : 0f);
			Bounds bounds = new Bounds(this.center, this.size);
			bounds.Expand(new Vector3(num, 0f, num));
			return bounds;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000027A5 File Offset: 0x000009A5
		private void OnEnable()
		{
			NavMeshSurface.Register(this);
			this.AddData();
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000027B3 File Offset: 0x000009B3
		private void OnDisable()
		{
			this.RemoveData();
			NavMeshSurface.Unregister(this);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000027C4 File Offset: 0x000009C4
		public void AddData()
		{
			if (this.m_NavMeshDataInstance.valid)
			{
				return;
			}
			if (this.m_NavMeshData != null)
			{
				this.m_NavMeshDataInstance = NavMesh.AddNavMeshData(this.m_NavMeshData, base.transform.position, base.transform.rotation);
				this.m_NavMeshDataInstance.owner = this;
			}
			this.m_LastPosition = base.transform.position;
			this.m_LastRotation = base.transform.rotation;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002842 File Offset: 0x00000A42
		public void RemoveData()
		{
			this.m_NavMeshDataInstance.Remove();
			this.m_NavMeshDataInstance = default(NavMeshDataInstance);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000285C File Offset: 0x00000A5C
		public NavMeshBuildSettings GetBuildSettings()
		{
			NavMeshBuildSettings settingsByID = NavMesh.GetSettingsByID(this.m_AgentTypeID);
			if (settingsByID.agentTypeID == -1)
			{
				Debug.LogWarning("No build settings for agent type ID " + this.agentTypeID.ToString(), this);
				settingsByID.agentTypeID = this.m_AgentTypeID;
			}
			if (this.overrideTileSize)
			{
				settingsByID.overrideTileSize = true;
				settingsByID.tileSize = this.tileSize;
			}
			if (this.overrideVoxelSize)
			{
				settingsByID.overrideVoxelSize = true;
				settingsByID.voxelSize = this.voxelSize;
			}
			settingsByID.minRegionArea = this.minRegionArea;
			settingsByID.buildHeightMesh = this.buildHeightMesh;
			return settingsByID;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002900 File Offset: 0x00000B00
		public void BuildNavMesh()
		{
			List<NavMeshBuildSource> list = this.CollectSources();
			Bounds bounds = new Bounds(this.m_Center, NavMeshSurface.Abs(this.m_Size));
			if (this.m_CollectObjects != CollectObjects.Volume)
			{
				bounds = this.CalculateWorldBounds(list);
			}
			NavMeshData navMeshData = NavMeshBuilder.BuildNavMeshData(this.GetBuildSettings(), list, bounds, base.transform.position, base.transform.rotation);
			if (navMeshData != null)
			{
				navMeshData.name = base.gameObject.name;
				this.RemoveData();
				this.m_NavMeshData = navMeshData;
				if (base.isActiveAndEnabled)
				{
					this.AddData();
				}
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002998 File Offset: 0x00000B98
		public AsyncOperation UpdateNavMesh(NavMeshData data)
		{
			List<NavMeshBuildSource> list = this.CollectSources();
			Bounds bounds = new Bounds(this.m_Center, NavMeshSurface.Abs(this.m_Size));
			if (this.m_CollectObjects != CollectObjects.Volume)
			{
				bounds = this.CalculateWorldBounds(list);
			}
			return NavMeshBuilder.UpdateNavMeshDataAsync(data, this.GetBuildSettings(), list, bounds);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000029E4 File Offset: 0x00000BE4
		private static void Register(NavMeshSurface surface)
		{
			if (NavMeshSurface.s_NavMeshSurfaces.Count == 0)
			{
				NavMesh.onPreUpdate = (NavMesh.OnNavMeshPreUpdate)Delegate.Combine(NavMesh.onPreUpdate, new NavMesh.OnNavMeshPreUpdate(NavMeshSurface.UpdateActive));
			}
			if (!NavMeshSurface.s_NavMeshSurfaces.Contains(surface))
			{
				NavMeshSurface.s_NavMeshSurfaces.Add(surface);
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002A35 File Offset: 0x00000C35
		private static void Unregister(NavMeshSurface surface)
		{
			NavMeshSurface.s_NavMeshSurfaces.Remove(surface);
			if (NavMeshSurface.s_NavMeshSurfaces.Count == 0)
			{
				NavMesh.onPreUpdate = (NavMesh.OnNavMeshPreUpdate)Delegate.Remove(NavMesh.onPreUpdate, new NavMesh.OnNavMeshPreUpdate(NavMeshSurface.UpdateActive));
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002A70 File Offset: 0x00000C70
		private static void UpdateActive()
		{
			for (int i = 0; i < NavMeshSurface.s_NavMeshSurfaces.Count; i++)
			{
				NavMeshSurface.s_NavMeshSurfaces[i].UpdateDataIfTransformChanged();
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002AA4 File Offset: 0x00000CA4
		private void AppendModifierVolumes(ref List<NavMeshBuildSource> sources)
		{
			List<NavMeshModifierVolume> list;
			if (this.m_CollectObjects == CollectObjects.Children)
			{
				list = new List<NavMeshModifierVolume>(base.GetComponentsInChildren<NavMeshModifierVolume>());
				list.RemoveAll((NavMeshModifierVolume x) => !x.isActiveAndEnabled);
			}
			else
			{
				list = NavMeshModifierVolume.activeModifiers;
			}
			foreach (NavMeshModifierVolume navMeshModifierVolume in list)
			{
				if ((this.m_LayerMask & (1 << navMeshModifierVolume.gameObject.layer)) != 0 && navMeshModifierVolume.AffectsAgentType(this.m_AgentTypeID))
				{
					Vector3 vector = navMeshModifierVolume.transform.TransformPoint(navMeshModifierVolume.center);
					Vector3 lossyScale = navMeshModifierVolume.transform.lossyScale;
					Vector3 vector2 = new Vector3(navMeshModifierVolume.size.x * Mathf.Abs(lossyScale.x), navMeshModifierVolume.size.y * Mathf.Abs(lossyScale.y), navMeshModifierVolume.size.z * Mathf.Abs(lossyScale.z));
					NavMeshBuildSource navMeshBuildSource = default(NavMeshBuildSource);
					navMeshBuildSource.shape = NavMeshBuildSourceShape.ModifierBox;
					navMeshBuildSource.transform = Matrix4x4.TRS(vector, navMeshModifierVolume.transform.rotation, Vector3.one);
					navMeshBuildSource.size = vector2;
					navMeshBuildSource.area = navMeshModifierVolume.area;
					sources.Add(navMeshBuildSource);
				}
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002C2C File Offset: 0x00000E2C
		private List<NavMeshBuildSource> CollectSources()
		{
			List<NavMeshBuildSource> list = new List<NavMeshBuildSource>();
			List<NavMeshBuildMarkup> list2 = new List<NavMeshBuildMarkup>();
			List<NavMeshModifier> list3;
			if (this.m_CollectObjects == CollectObjects.Children)
			{
				list3 = new List<NavMeshModifier>(base.GetComponentsInChildren<NavMeshModifier>());
				list3.RemoveAll((NavMeshModifier x) => !x.isActiveAndEnabled);
			}
			else
			{
				list3 = NavMeshModifier.activeModifiers;
			}
			foreach (NavMeshModifier navMeshModifier in list3)
			{
				if ((this.m_LayerMask & (1 << navMeshModifier.gameObject.layer)) != 0 && navMeshModifier.AffectsAgentType(this.m_AgentTypeID))
				{
					list2.Add(new NavMeshBuildMarkup
					{
						root = navMeshModifier.transform,
						overrideArea = navMeshModifier.overrideArea,
						area = navMeshModifier.area,
						ignoreFromBuild = navMeshModifier.ignoreFromBuild,
						applyToChildren = navMeshModifier.applyToChildren,
						overrideGenerateLinks = navMeshModifier.overrideGenerateLinks,
						generateLinks = navMeshModifier.generateLinks
					});
				}
			}
			if (this.m_CollectObjects == CollectObjects.All)
			{
				NavMeshBuilder.CollectSources(null, this.m_LayerMask, this.m_UseGeometry, this.m_DefaultArea, this.m_GenerateLinks, list2, false, list);
			}
			else if (this.m_CollectObjects == CollectObjects.Children)
			{
				NavMeshBuilder.CollectSources(base.transform, this.m_LayerMask, this.m_UseGeometry, this.m_DefaultArea, this.m_GenerateLinks, list2, false, list);
			}
			else if (this.m_CollectObjects == CollectObjects.Volume)
			{
				NavMeshBuilder.CollectSources(NavMeshSurface.GetWorldBounds(Matrix4x4.TRS(base.transform.position, base.transform.rotation, Vector3.one), this.GetInflatedBounds()), this.m_LayerMask, this.m_UseGeometry, this.m_DefaultArea, this.m_GenerateLinks, list2, false, list);
			}
			else if (this.m_CollectObjects == CollectObjects.MarkedWithModifier)
			{
				NavMeshBuilder.CollectSources(null, this.m_LayerMask, this.m_UseGeometry, this.m_DefaultArea, this.m_GenerateLinks, list2, true, list);
			}
			if (this.m_IgnoreNavMeshAgent)
			{
				list.RemoveAll((NavMeshBuildSource x) => x.component != null && x.component.gameObject.GetComponent<NavMeshAgent>() != null);
			}
			if (this.m_IgnoreNavMeshObstacle)
			{
				list.RemoveAll((NavMeshBuildSource x) => x.component != null && x.component.gameObject.GetComponent<NavMeshObstacle>() != null);
			}
			this.AppendModifierVolumes(ref list);
			return list;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002EC8 File Offset: 0x000010C8
		private static Vector3 Abs(Vector3 v)
		{
			return new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002EF0 File Offset: 0x000010F0
		private static Bounds GetWorldBounds(Matrix4x4 mat, Bounds bounds)
		{
			Vector3 vector = NavMeshSurface.Abs(mat.MultiplyVector(Vector3.right));
			Vector3 vector2 = NavMeshSurface.Abs(mat.MultiplyVector(Vector3.up));
			Vector3 vector3 = NavMeshSurface.Abs(mat.MultiplyVector(Vector3.forward));
			Vector3 vector4 = mat.MultiplyPoint(bounds.center);
			Vector3 vector5 = vector * bounds.size.x + vector2 * bounds.size.y + vector3 * bounds.size.z;
			return new Bounds(vector4, vector5);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002F88 File Offset: 0x00001188
		private Bounds CalculateWorldBounds(List<NavMeshBuildSource> sources)
		{
			Matrix4x4 inverse = Matrix4x4.TRS(base.transform.position, base.transform.rotation, Vector3.one).inverse;
			Bounds bounds = default(Bounds);
			foreach (NavMeshBuildSource navMeshBuildSource in sources)
			{
				switch (navMeshBuildSource.shape)
				{
				case NavMeshBuildSourceShape.Mesh:
				{
					Mesh mesh = navMeshBuildSource.sourceObject as Mesh;
					bounds.Encapsulate(NavMeshSurface.GetWorldBounds(inverse * navMeshBuildSource.transform, mesh.bounds));
					break;
				}
				case NavMeshBuildSourceShape.Terrain:
					Debug.LogWarning("The NavMesh cannot be properly baked for the terrain because the necessary functionality is missing. Add the com.unity.modules.terrain package through the Package Manager.");
					break;
				case NavMeshBuildSourceShape.Box:
				case NavMeshBuildSourceShape.Sphere:
				case NavMeshBuildSourceShape.Capsule:
				case NavMeshBuildSourceShape.ModifierBox:
					bounds.Encapsulate(NavMeshSurface.GetWorldBounds(inverse * navMeshBuildSource.transform, new Bounds(Vector3.zero, navMeshBuildSource.size)));
					break;
				}
			}
			bounds.Expand(0.1f);
			return bounds;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000030A4 File Offset: 0x000012A4
		private bool HasTransformChanged()
		{
			return this.m_LastPosition != base.transform.position || this.m_LastRotation != base.transform.rotation;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000030DB File Offset: 0x000012DB
		private void UpdateDataIfTransformChanged()
		{
			if (this.HasTransformChanged())
			{
				this.RemoveData();
				this.AddData();
			}
		}

		// Token: 0x04000023 RID: 35
		[SerializeField]
		private int m_AgentTypeID;

		// Token: 0x04000024 RID: 36
		[SerializeField]
		private CollectObjects m_CollectObjects;

		// Token: 0x04000025 RID: 37
		[SerializeField]
		private Vector3 m_Size = new Vector3(10f, 10f, 10f);

		// Token: 0x04000026 RID: 38
		[SerializeField]
		private Vector3 m_Center = new Vector3(0f, 2f, 0f);

		// Token: 0x04000027 RID: 39
		[SerializeField]
		private LayerMask m_LayerMask = -1;

		// Token: 0x04000028 RID: 40
		[SerializeField]
		private NavMeshCollectGeometry m_UseGeometry;

		// Token: 0x04000029 RID: 41
		[SerializeField]
		private int m_DefaultArea;

		// Token: 0x0400002A RID: 42
		[SerializeField]
		private bool m_GenerateLinks;

		// Token: 0x0400002B RID: 43
		[SerializeField]
		private bool m_IgnoreNavMeshAgent = true;

		// Token: 0x0400002C RID: 44
		[SerializeField]
		private bool m_IgnoreNavMeshObstacle = true;

		// Token: 0x0400002D RID: 45
		[SerializeField]
		private bool m_OverrideTileSize;

		// Token: 0x0400002E RID: 46
		[SerializeField]
		private int m_TileSize = 256;

		// Token: 0x0400002F RID: 47
		[SerializeField]
		private bool m_OverrideVoxelSize;

		// Token: 0x04000030 RID: 48
		[SerializeField]
		private float m_VoxelSize;

		// Token: 0x04000031 RID: 49
		[SerializeField]
		private float m_MinRegionArea = 2f;

		// Token: 0x04000032 RID: 50
		[FormerlySerializedAs("m_BakedNavMeshData")]
		[SerializeField]
		private NavMeshData m_NavMeshData;

		// Token: 0x04000033 RID: 51
		[SerializeField]
		private bool m_BuildHeightMesh;

		// Token: 0x04000034 RID: 52
		private NavMeshDataInstance m_NavMeshDataInstance;

		// Token: 0x04000035 RID: 53
		private Vector3 m_LastPosition = Vector3.zero;

		// Token: 0x04000036 RID: 54
		private Quaternion m_LastRotation = Quaternion.identity;

		// Token: 0x04000037 RID: 55
		private static readonly List<NavMeshSurface> s_NavMeshSurfaces = new List<NavMeshSurface>();
	}
}
