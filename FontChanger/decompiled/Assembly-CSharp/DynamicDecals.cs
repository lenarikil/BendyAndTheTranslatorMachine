using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000002 RID: 2
[ExecuteInEditMode]
public class DynamicDecals : MonoBehaviour
{
	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	public static DynamicDecals System
	{
		get
		{
			if (DynamicDecals.system == null)
			{
				new GameObject("Dynamic Decals")
				{
					hideFlags = (HideFlags.HideInHierarchy | HideFlags.HideInInspector | HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild)
				}.AddComponent<DynamicDecals>();
			}
			return DynamicDecals.system;
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x06000002 RID: 2 RVA: 0x0000207C File Offset: 0x0000027C
	public SystemPath SystemPath
	{
		get
		{
			if (!this.Settings.forceForward)
			{
				return this.renderingPath;
			}
			return SystemPath.Forward;
		}
	}

	// Token: 0x06000003 RID: 3 RVA: 0x00002094 File Offset: 0x00000294
	private void UpdateRenderingPath()
	{
		Camera camera = null;
		if (Camera.main != null)
		{
			camera = Camera.main;
		}
		else if (Camera.current != null)
		{
			camera = Camera.current;
		}
		if (camera != null)
		{
			if (camera.actualRenderingPath == RenderingPath.Forward || camera.actualRenderingPath == RenderingPath.DeferredShading)
			{
				RenderingPath actualRenderingPath = camera.actualRenderingPath;
				if (actualRenderingPath == RenderingPath.Forward)
				{
					this.renderingPath = SystemPath.Forward;
					return;
				}
				if (actualRenderingPath != RenderingPath.DeferredShading)
				{
					return;
				}
				this.renderingPath = SystemPath.Deferred;
				return;
			}
			else
			{
				Debug.LogWarning("Current Rendering Path not supported! Please use either Forward or Deferred");
			}
		}
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00002110 File Offset: 0x00000310
	public void RestoreDepthTextureModes()
	{
		for (int i = 0; i < this.cameraData.Count; i++)
		{
			Camera key = this.cameraData.ElementAt<KeyValuePair<Camera, CameraData>>(i).Key;
			if (key != null)
			{
				this.cameraData.ElementAt<KeyValuePair<Camera, CameraData>>(i).Value.RestoreDepthTextureMode(key);
			}
		}
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x06000005 RID: 5 RVA: 0x0000216B File Offset: 0x0000036B
	public DynamicDecalSettings Settings
	{
		get
		{
			if (this.settings == null)
			{
				this.settings = Resources.Load<DynamicDecalSettings>("Settings");
			}
			if (this.settings == null)
			{
				this.settings = ScriptableObject.CreateInstance<DynamicDecalSettings>();
			}
			return this.settings;
		}
	}

	// Token: 0x06000006 RID: 6 RVA: 0x000021AC File Offset: 0x000003AC
	public void UpdateLODs()
	{
		Shader.Find("Decal/Metallic").maximumLOD = (this.Settings.forceForward ? 0 : 1000);
		Shader.Find("Decal/Specular").maximumLOD = (this.Settings.forceForward ? 0 : 1000);
		Shader.Find("Decal/Unlit").maximumLOD = (this.Settings.forceForward ? 0 : 1000);
		Shader.Find("Decal/OmniDecal").maximumLOD = (this.Settings.forceForward ? 0 : 1000);
		Shader.Find("Decal/Eraser/Read").maximumLOD = (this.Settings.forceForward ? 0 : 1000);
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x06000007 RID: 7 RVA: 0x0000226D File Offset: 0x0000046D
	public Shader NormalShader
	{
		get
		{
			if (this.normalShader == null)
			{
				this.normalShader = Shader.Find("Decal/Internal/DepthTexture/Normal");
			}
			return this.normalShader;
		}
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x06000008 RID: 8 RVA: 0x00002293 File Offset: 0x00000493
	public Material Mat_DeferredBlit
	{
		get
		{
			if (this.deferredBlit == null)
			{
				this.deferredBlit = new Material(Shader.Find("Decal/Internal/Blit"));
			}
			return this.deferredBlit;
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x06000009 RID: 9 RVA: 0x000022C0 File Offset: 0x000004C0
	public Material Mat_Decal_Metallic
	{
		get
		{
			if (this.metallic == null)
			{
				Shader shader = Shader.Find("Decal/Metallic");
				if (this.Settings.forceForward)
				{
					shader.maximumLOD = 0;
				}
				else
				{
					shader.maximumLOD = 1000;
				}
				this.metallic = new Material(shader);
				this.metallic.DisableKeyword("_AlphaTest");
				this.metallic.EnableKeyword("_Blend");
			}
			return this.metallic;
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x0600000A RID: 10 RVA: 0x0000233C File Offset: 0x0000053C
	public Material Mat_Decal_MetallicCutout
	{
		get
		{
			if (this.metallicCutout == null)
			{
				Shader shader = Shader.Find("Decal/Metallic");
				if (this.Settings.forceForward)
				{
					shader.maximumLOD = 0;
				}
				else
				{
					shader.maximumLOD = 1000;
				}
				this.metallicCutout = new Material(shader);
				this.metallicCutout.EnableKeyword("_AlphaTest");
				this.metallicCutout.DisableKeyword("_Blend");
			}
			return this.metallicCutout;
		}
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x0600000B RID: 11 RVA: 0x000023B8 File Offset: 0x000005B8
	public Material Mat_Decal_Specular
	{
		get
		{
			if (this.specular == null)
			{
				Shader shader = Shader.Find("Decal/Specular");
				if (this.Settings.forceForward)
				{
					shader.maximumLOD = 0;
				}
				else
				{
					shader.maximumLOD = 1000;
				}
				this.specular = new Material(shader);
				this.specular.DisableKeyword("_AlphaTest");
				this.specular.EnableKeyword("_Blend");
			}
			return this.specular;
		}
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x0600000C RID: 12 RVA: 0x00002434 File Offset: 0x00000634
	public Material Mat_Decal_SpecularCutout
	{
		get
		{
			if (this.specularCutout == null)
			{
				Shader shader = Shader.Find("Decal/Specular");
				if (this.Settings.forceForward)
				{
					shader.maximumLOD = 0;
				}
				else
				{
					shader.maximumLOD = 1000;
				}
				this.specularCutout = new Material(shader);
				this.specularCutout.EnableKeyword("_AlphaTest");
				this.specularCutout.DisableKeyword("_Blend");
			}
			return this.specularCutout;
		}
	}

	// Token: 0x1700000A RID: 10
	// (get) Token: 0x0600000D RID: 13 RVA: 0x000024B0 File Offset: 0x000006B0
	public Material Mat_Decal_Unlit
	{
		get
		{
			if (this.unlit == null)
			{
				Shader shader = Shader.Find("Decal/Unlit");
				if (this.Settings.forceForward)
				{
					shader.maximumLOD = 0;
				}
				else
				{
					shader.maximumLOD = 1000;
				}
				this.unlit = new Material(shader);
				this.unlit.DisableKeyword("_AlphaTest");
				this.unlit.EnableKeyword("_Blend");
			}
			return this.unlit;
		}
	}

	// Token: 0x1700000B RID: 11
	// (get) Token: 0x0600000E RID: 14 RVA: 0x0000252C File Offset: 0x0000072C
	public Material Mat_Decal_UnlitCutout
	{
		get
		{
			if (this.unlitCutout == null)
			{
				Shader shader = Shader.Find("Decal/Unlit");
				if (this.Settings.forceForward)
				{
					shader.maximumLOD = 0;
				}
				else
				{
					shader.maximumLOD = 1000;
				}
				this.unlitCutout = new Material(shader);
				this.unlitCutout.EnableKeyword("_AlphaTest");
				this.unlitCutout.DisableKeyword("_Blend");
			}
			return this.unlitCutout;
		}
	}

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x0600000F RID: 15 RVA: 0x000025A8 File Offset: 0x000007A8
	public Material Mat_Decal_Roughness
	{
		get
		{
			if (this.roughness == null)
			{
				this.roughness = new Material(Shader.Find("Decal/Roughness"));
				this.roughness.DisableKeyword("_AlphaTest");
				this.roughness.EnableKeyword("_Blend");
			}
			return this.roughness;
		}
	}

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x06000010 RID: 16 RVA: 0x00002600 File Offset: 0x00000800
	public Material Mat_Decal_RoughnessCutout
	{
		get
		{
			if (this.roughnessCutout == null)
			{
				this.roughnessCutout = new Material(Shader.Find("Decal/Roughness"));
				this.roughnessCutout.EnableKeyword("_AlphaTest");
				this.roughnessCutout.DisableKeyword("_Blend");
			}
			return this.roughnessCutout;
		}
	}

	// Token: 0x1700000E RID: 14
	// (get) Token: 0x06000011 RID: 17 RVA: 0x00002658 File Offset: 0x00000858
	public Material Mat_Decal_Normal
	{
		get
		{
			if (this.normal == null)
			{
				this.normal = new Material(Shader.Find("Decal/Normal"));
				this.normal.DisableKeyword("_AlphaTest");
				this.normal.EnableKeyword("_Blend");
			}
			return this.normal;
		}
	}

	// Token: 0x1700000F RID: 15
	// (get) Token: 0x06000012 RID: 18 RVA: 0x000026B0 File Offset: 0x000008B0
	public Material Mat_Decal_NormalCutout
	{
		get
		{
			if (this.normalCutout == null)
			{
				this.normalCutout = new Material(Shader.Find("Decal/Normal"));
				this.normalCutout.EnableKeyword("_AlphaTest");
				this.normalCutout.DisableKeyword("_Blend");
			}
			return this.normalCutout;
		}
	}

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x06000013 RID: 19 RVA: 0x00002708 File Offset: 0x00000908
	public Material Mat_OmniDecal
	{
		get
		{
			if (this.omnidecal == null)
			{
				Shader shader = Shader.Find("Decal/OmniDecal");
				if (this.Settings.forceForward)
				{
					shader.maximumLOD = 0;
				}
				else
				{
					shader.maximumLOD = 1000;
				}
				this.omnidecal = new Material(shader);
				this.omnidecal.DisableKeyword("_AlphaTest");
				this.omnidecal.EnableKeyword("_Blend");
			}
			return this.omnidecal;
		}
	}

	// Token: 0x17000011 RID: 17
	// (get) Token: 0x06000014 RID: 20 RVA: 0x00002784 File Offset: 0x00000984
	public Material Mat_OmniDecalCutout
	{
		get
		{
			if (this.omnidecalCutout == null)
			{
				Shader shader = Shader.Find("Decal/OmniDecal");
				if (this.Settings.forceForward)
				{
					shader.maximumLOD = 0;
				}
				else
				{
					shader.maximumLOD = 1000;
				}
				this.omnidecalCutout = new Material(shader);
				this.omnidecalCutout.EnableKeyword("_AlphaTest");
				this.omnidecalCutout.DisableKeyword("_Blend");
			}
			return this.omnidecalCutout;
		}
	}

	// Token: 0x17000012 RID: 18
	// (get) Token: 0x06000015 RID: 21 RVA: 0x00002800 File Offset: 0x00000A00
	public Material Mat_Eraser
	{
		get
		{
			if (this.eraser == null)
			{
				Shader shader = Shader.Find("Decal/Eraser/Read");
				if (this.Settings.forceForward)
				{
					shader.maximumLOD = 0;
				}
				else
				{
					shader.maximumLOD = 1000;
				}
				this.eraser = new Material(shader);
				this.eraser.DisableKeyword("_AlphaTest");
				this.eraser.EnableKeyword("_Blend");
			}
			return this.eraser;
		}
	}

	// Token: 0x17000013 RID: 19
	// (get) Token: 0x06000016 RID: 22 RVA: 0x0000287C File Offset: 0x00000A7C
	public Material Mat_EraserCutout
	{
		get
		{
			if (this.eraserCutout == null)
			{
				Shader shader = Shader.Find("Decal/Eraser/Read");
				if (this.Settings.forceForward)
				{
					shader.maximumLOD = 0;
				}
				else
				{
					shader.maximumLOD = 1000;
				}
				this.eraserCutout = new Material(shader);
				this.eraserCutout.EnableKeyword("_AlphaTest");
				this.eraserCutout.DisableKeyword("_Blend");
			}
			return this.eraserCutout;
		}
	}

	// Token: 0x17000014 RID: 20
	// (get) Token: 0x06000017 RID: 23 RVA: 0x000028F5 File Offset: 0x00000AF5
	public Material Mat_EraserGrab
	{
		get
		{
			if (this.eraserGrab == null)
			{
				this.eraserGrab = new Material(Shader.Find("Decal/Eraser/Write"));
			}
			return this.eraserGrab;
		}
	}

	// Token: 0x17000015 RID: 21
	// (get) Token: 0x06000018 RID: 24 RVA: 0x00002920 File Offset: 0x00000B20
	public Mesh Cube
	{
		get
		{
			if (this.cube == null)
			{
				this.cube = Resources.Load<Mesh>("Decal");
			}
			return this.cube;
		}
	}

	// Token: 0x17000016 RID: 22
	// (get) Token: 0x06000019 RID: 25 RVA: 0x00002946 File Offset: 0x00000B46
	public Mesh CameraBlit
	{
		get
		{
			if (this.cameraBlit == null)
			{
				this.cameraBlit = Object.Instantiate<Mesh>(this.Cube);
				this.ScaleMesh(this.cameraBlit, 100f);
			}
			return this.cameraBlit;
		}
	}

	// Token: 0x0600001A RID: 26 RVA: 0x00002980 File Offset: 0x00000B80
	private void ScaleMesh(Mesh Mesh, float Scale)
	{
		Vector3[] array = new Vector3[Mesh.vertices.Length];
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector = Mesh.vertices[i];
			vector.x *= Scale;
			vector.y *= Scale;
			vector.z *= Scale;
			array[i] = vector;
		}
		Mesh.vertices = array;
		Mesh.RecalculateBounds();
	}

	// Token: 0x0600001B RID: 27 RVA: 0x000029F8 File Offset: 0x00000BF8
	public void AddProjection(Projection Projection)
	{
		this.Initialize();
		if (this.projections == null)
		{
			this.projections = new List<Projection>();
		}
		this.projections.Add(Projection);
		if (!this.sortingProjections)
		{
			base.StartCoroutine(this.SortProjections());
		}
		if (Projection.GetType() == typeof(Eraser))
		{
			this.staticCount++;
		}
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00002A64 File Offset: 0x00000C64
	public void RemoveProjection(Projection Projection)
	{
		if (this.projections == null)
		{
			return;
		}
		if (Projection == null)
		{
			for (int i = this.projections.Count - 1; i >= 0; i--)
			{
				if (this.projections[i] == null)
				{
					this.projections.RemoveAt(i);
				}
			}
			return;
		}
		if (this.projections.Remove(Projection) && Projection.GetType() == typeof(Eraser))
		{
			this.staticCount = Mathf.Clamp(this.staticCount - 1, 0, 10000000);
		}
		if (this.projections.Count == 0)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(base.gameObject);
				return;
			}
			Object.DestroyImmediate(base.gameObject, true);
		}
	}

	// Token: 0x0600001D RID: 29 RVA: 0x00002B26 File Offset: 0x00000D26
	private IEnumerator SortProjections()
	{
		this.sortingProjections = true;
		yield return new WaitForEndOfFrame();
		if (this.projections != null)
		{
			this.projections = (from x in this.projections.Distinct<Projection>()
				orderby x.Priority
				select x).ToList<Projection>();
		}
		this.sortingProjections = false;
		yield break;
	}

	// Token: 0x0600001E RID: 30 RVA: 0x00002B35 File Offset: 0x00000D35
	public void Sort()
	{
		this.sort = true;
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00002B40 File Offset: 0x00000D40
	private void ReorderProjections()
	{
		if (this.sort && this.renderingPath == SystemPath.Deferred)
		{
			this.projections.Sort(delegate(Projection x, Projection y)
			{
				if (x.Priority > y.Priority)
				{
					return 1;
				}
				if (x.Priority < y.Priority)
				{
					return -1;
				}
				if (x.timeID > y.timeID)
				{
					return 1;
				}
				if (x.timeID < y.timeID)
				{
					return -1;
				}
				return 0;
			});
			this.sort = false;
		}
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00002B90 File Offset: 0x00000D90
	private void UpdateProjections()
	{
		if (this.projections != null)
		{
			for (int i = 0; i < this.projections.Count; i++)
			{
				if (this.projections[i])
				{
					this.projections[i].UpdateProjection();
				}
			}
		}
	}

	// Token: 0x17000017 RID: 23
	// (get) Token: 0x06000021 RID: 33 RVA: 0x00002BDF File Offset: 0x00000DDF
	public bool StaticPass
	{
		get
		{
			return this.staticCount > 0;
		}
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00002BED File Offset: 0x00000DED
	public void AddMask(ProjectionMask Mask)
	{
		if (this.masks == null)
		{
			this.masks = new List<ProjectionMask>();
		}
		if (!this.masks.Contains(Mask))
		{
			this.masks.Add(Mask);
		}
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00002C1C File Offset: 0x00000E1C
	public void RemoveMask(ProjectionMask Mask)
	{
		if (this.masks == null)
		{
			this.masks = new List<ProjectionMask>();
		}
		this.masks.Remove(Mask);
	}

	// Token: 0x06000024 RID: 36 RVA: 0x00002C40 File Offset: 0x00000E40
	public Material GetMaskMaterial(MaskValue Value)
	{
		if (this.MaskMaterials == null)
		{
			this.MaskMaterials = new Dictionary<MaskValue, Material>();
		}
		Material material;
		if (!this.MaskMaterials.TryGetValue(Value, out material))
		{
			material = new Material(Shader.Find("Decal/Internal/Mask"));
			material.SetFloat("_Layer1", (float)(Value.layer1 ? 1 : 0));
			material.SetFloat("_Layer2", (float)(Value.layer2 ? 1 : 0));
			material.SetFloat("_Layer3", (float)(Value.layer3 ? 1 : 0));
			material.SetFloat("_Layer4", (float)(Value.layer4 ? 1 : 0));
		}
		return material;
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00002CE4 File Offset: 0x00000EE4
	private void ClearMaskMaterials()
	{
		foreach (Material material in this.MaskMaterials.Values)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(material);
			}
			else
			{
				Object.DestroyImmediate(material, true);
			}
		}
		this.MaskMaterials.Clear();
	}

	// Token: 0x06000026 RID: 38 RVA: 0x00002D58 File Offset: 0x00000F58
	internal CameraData GetData(Camera Camera)
	{
		CameraData cameraData = null;
		if (!this.cameraData.TryGetValue(Camera, out cameraData))
		{
			cameraData = new CameraData(Camera);
			this.cameraData[Camera] = cameraData;
		}
		if (cameraData != null)
		{
			if (!cameraData.enabled && Camera.GetComponent<ProjectionBlocker>() == null)
			{
				cameraData.Initialize(Camera, this);
			}
			else if (cameraData.enabled && Camera.GetComponent<ProjectionBlocker>() != null)
			{
				cameraData.Terminate(Camera);
			}
		}
		return cameraData;
	}

	// Token: 0x17000018 RID: 24
	// (get) Token: 0x06000027 RID: 39 RVA: 0x00002DCC File Offset: 0x00000FCC
	private Camera CustomCamera
	{
		get
		{
			if (this.customCamera == null)
			{
				GameObject gameObject = new GameObject("Custom Camera");
				this.customCamera = gameObject.AddComponent<Camera>();
				gameObject.AddComponent<ProjectionBlocker>();
				this.customCamera.gameObject.hideFlags = HideFlags.HideAndDontSave;
				this.customCamera.enabled = false;
			}
			return this.customCamera;
		}
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00002E2C File Offset: 0x0000102C
	internal ProjectionPool PoolFromInstance(PoolInstance Instance)
	{
		if (this.Pools == null)
		{
			this.Pools = new Dictionary<int, ProjectionPool>();
		}
		ProjectionPool projectionPool;
		if (!this.Pools.TryGetValue(Instance.id, out projectionPool))
		{
			projectionPool = new ProjectionPool(Instance);
			this.Pools.Add(Instance.id, projectionPool);
		}
		return projectionPool;
	}

	// Token: 0x06000029 RID: 41 RVA: 0x00002E7C File Offset: 0x0000107C
	public ProjectionPool GetPool(string Title)
	{
		for (int i = 0; i < this.Settings.pools.Length; i++)
		{
			if (this.settings.pools[i].title == Title)
			{
				return this.PoolFromInstance(this.settings.pools[i]);
			}
		}
		Debug.LogWarning("No valid pool with the title : " + Title + " found. Returning default pool");
		return this.PoolFromInstance(this.settings.pools[0]);
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00002EF8 File Offset: 0x000010F8
	public ProjectionPool GetPool(int ID)
	{
		for (int i = 0; i < this.Settings.pools.Length; i++)
		{
			if (this.settings.pools[i].id == ID)
			{
				return this.PoolFromInstance(this.settings.pools[i]);
			}
		}
		Debug.LogWarning("No valid pool with the ID : " + ID.ToString() + " found. Returning default pool");
		return this.PoolFromInstance(this.settings.pools[0]);
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00002F74 File Offset: 0x00001174
	private void Initialize()
	{
		if (!this.initialized)
		{
			Debug.Log("[DynamicDecals] Initialize()", this);
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.CullProjections));
			Camera.onPreRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPreRender, new Camera.CameraCallback(this.RenderProjections));
			this.MaskMaterials = new Dictionary<MaskValue, Material>();
			this.initialized = true;
		}
	}

	// Token: 0x0600002C RID: 44 RVA: 0x00002FE8 File Offset: 0x000011E8
	private void Terminate()
	{
		if (this.initialized)
		{
			Debug.Log("[DynamicDecals] Terminate()", this);
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.CullProjections));
			Camera.onPreRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPreRender, new Camera.CameraCallback(this.RenderProjections));
			foreach (KeyValuePair<Camera, CameraData> keyValuePair in this.cameraData)
			{
				keyValuePair.Value.Terminate(keyValuePair.Key);
			}
			this.cameraData.Clear();
			this.ClearMaskMaterials();
			this.initialized = false;
		}
	}

	// Token: 0x0600002D RID: 45 RVA: 0x000030B8 File Offset: 0x000012B8
	private void OnEnable()
	{
		if (DynamicDecals.system == null)
		{
			DynamicDecals.system = this;
			return;
		}
		if (DynamicDecals.system != this)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(base.gameObject);
				return;
			}
			Object.DestroyImmediate(base.gameObject, true);
		}
	}

	// Token: 0x0600002E RID: 46 RVA: 0x00003105 File Offset: 0x00001305
	private void OnDisable()
	{
		Debug.Log("[DynamicDecals] OnDisable()", this);
		this.Terminate();
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00003118 File Offset: 0x00001318
	private void Start()
	{
		if (Application.isPlaying)
		{
			Object.DontDestroyOnLoad(base.gameObject);
		}
	}

	// Token: 0x06000030 RID: 48 RVA: 0x0000312C File Offset: 0x0000132C
	private void LateUpdate()
	{
		if (this.Pools != null && this.Pools.Count > 0)
		{
			for (int i = 0; i < this.Pools.Count; i++)
			{
				this.Pools.ElementAt<KeyValuePair<int, ProjectionPool>>(i).Value.Update(Time.deltaTime);
			}
		}
		this.UpdateRenderingPath();
		this.ReorderProjections();
		this.UpdateProjections();
		this.RequestCullUpdate();
	}

	// Token: 0x06000031 RID: 49 RVA: 0x0000319C File Offset: 0x0000139C
	private void CullProjections(Camera Camera)
	{
		if (Camera.cameraType == CameraType.Game && DynamicDecals.validCameras != null && !DynamicDecals.validCameras.Contains(Camera))
		{
			return;
		}
		CameraData data = this.GetData(Camera);
		if (data != null && data.enabled && (data.sceneCamera || data.previewCamera || Camera.isActiveAndEnabled))
		{
			data.UpdateRenderingMethod(Camera, this);
			if (this.masks != null && this.masks.Count > 0)
			{
				data.maskCulling.SetBoundingSpheres(this.maskSpheres);
			}
			if (this.renderingPath == SystemPath.Deferred && this.projections != null && this.projections.Count > 0)
			{
				data.projectionCulling.SetBoundingSpheres(this.projectionSpheres);
			}
		}
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00003254 File Offset: 0x00001454
	private void RenderProjections(Camera Camera)
	{
		if (Camera.cameraType == CameraType.Game && DynamicDecals.validCameras != null && !DynamicDecals.validCameras.Contains(Camera))
		{
			return;
		}
		CameraData data = this.GetData(Camera);
		if (data != null && data.enabled && (data.sceneCamera || data.previewCamera || Camera.isActiveAndEnabled))
		{
			if (!this.sceneFocus && data.sceneCamera && Camera.farClipPlane > 100000f)
			{
				Debug.LogWarning("Scene Camera Far Clipping Plane too far out - Projections in the scene view may appear strange or not at all. To fix this, simply focus on an object with a reasonable scale (Select then F key), or scroll in with the mouse wheel. This occurs as Unity sets its far clipping plane absurdly high when focusing large objects, or scrolling out with the mouse-wheel. As the depthbuffer is stored as a value between the near and far clipping planes, when the far clipping plane is set to high the depthbuffer becomes very inprecise. As a result, the position and Uv's of our projections also become very inprecise.");
				this.sceneFocus = true;
			}
			if (!this.cameraClipping && !data.sceneCamera && !data.previewCamera && Camera.farClipPlane > 1000000f)
			{
				Debug.LogWarning("Cameras far clipping plane is too high to maintain an accurate Depth Buffer - Projections may appear strange or not at all. You'll also have a host of other issues, z-fighting among your objects etc.");
				this.cameraClipping = true;
			}
			this.UpdateMaskBuffer(Camera, data);
			this.UpdateProjectionBuffer(Camera, data);
			this.CustomNormals(Camera, data);
		}
	}

	// Token: 0x06000033 RID: 51 RVA: 0x0000332C File Offset: 0x0000152C
	internal void RequestCullUpdate()
	{
		if (this.masks != null && this.masks.Count > 0)
		{
			if (this.maskSpheres == null || this.maskSpheres.Length < this.masks.Count)
			{
				this.maskSpheres = new BoundingSphere[this.masks.Count * 2];
			}
			for (int i = 0; i < this.masks.Count; i++)
			{
				if (this.masks[i].enabled && this.masks[i].Enabled)
				{
					Bounds bounds = this.masks[i].Bounds;
					this.maskSpheres[i].position = bounds.center;
					this.maskSpheres[i].radius = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z)) * 1.5f;
				}
			}
		}
		if (this.renderingPath == SystemPath.Deferred && this.projections != null && this.projections.Count > 0)
		{
			if (this.projectionSpheres == null || this.projectionSpheres.Length < this.projections.Count)
			{
				this.projectionSpheres = new BoundingSphere[this.projections.Count * 2];
			}
			for (int j = 0; j < this.projections.Count; j++)
			{
				if (this.projections[j])
				{
					Transform transform = this.projections[j].transform;
					Vector3 lossyScale = transform.lossyScale;
					this.projectionSpheres[j].position = transform.position;
					this.projectionSpheres[j].radius = Mathf.Max(lossyScale.x, Mathf.Max(lossyScale.y, lossyScale.z));
				}
			}
		}
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00003528 File Offset: 0x00001728
	private void CustomNormals(Camera Camera, CameraData Data)
	{
		if (Data.customDTM == CustomDepthTextureMode.Normal)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(Camera.pixelWidth, Camera.pixelHeight, 24, RenderTextureFormat.ARGB2101010);
			this.CustomCamera.CopyFrom(Camera);
			this.CustomCamera.targetTexture = temporary;
			this.CustomCamera.renderingPath = RenderingPath.Forward;
			this.CustomCamera.depthTextureMode = DepthTextureMode.None;
			this.CustomCamera.clearFlags = CameraClearFlags.Color;
			this.CustomCamera.rect = this.FullRect;
			this.CustomCamera.RenderWithShader(this.NormalShader, "RenderType");
			temporary.SetGlobalShaderProperty("_CameraNormalTexture");
			RenderTexture.ReleaseTemporary(temporary);
			Shader.DisableKeyword("_LowPrecision");
			Shader.EnableKeyword("_HighPrecision");
			return;
		}
		Shader.DisableKeyword("_HighPrecision");
		Shader.EnableKeyword("_LowPrecision");
	}

	// Token: 0x06000035 RID: 53 RVA: 0x000035F4 File Offset: 0x000017F4
	private void UpdateMaskBuffer(Camera Camera, CameraData Data)
	{
		Data.maskBuffer.Clear();
		RenderingPath actualRenderingPath = Camera.actualRenderingPath;
		if (actualRenderingPath == RenderingPath.Forward)
		{
			this.DrawMasksForward(Camera, Data.maskBuffer, Data.maskCulling);
			return;
		}
		if (actualRenderingPath != RenderingPath.DeferredShading)
		{
			return;
		}
		this.DrawMasksDeferrred(Camera, Data.maskBuffer, Data.maskCulling);
	}

	// Token: 0x06000036 RID: 54 RVA: 0x00003644 File Offset: 0x00001844
	private void DrawMasksForward(Camera Camera, CommandBuffer Buffer, CullingGroup MasksCullingGroup)
	{
		int num = Shader.PropertyToID("_MaskBuffer");
		Buffer.GetTemporaryRT(num, -1, -1);
		Buffer.SetRenderTarget(num, BuiltinRenderTextureType.CurrentActive);
		Buffer.ClearRenderTarget(false, true, Color.clear);
		if (this.masks != null && this.masks.Count > 0)
		{
			for (int i = 0; i < this.masks.Count; i++)
			{
				try
				{
					if (MasksCullingGroup.IsVisible(i))
					{
						this.DrawMask(Camera, Buffer, this.masks[i]);
					}
				}
				catch (IndexOutOfRangeException)
				{
					this.DrawMask(Camera, Buffer, this.masks[i]);
				}
			}
		}
		Buffer.ReleaseTemporaryRT(num);
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00003700 File Offset: 0x00001900
	private void DrawMasksDeferrred(Camera Camera, CommandBuffer Buffer, CullingGroup MasksCullingGroup)
	{
		int num = Shader.PropertyToID("_MaskBuffer");
		Buffer.GetTemporaryRT(num, -1, -1);
		Buffer.SetRenderTarget(num, BuiltinRenderTextureType.CameraTarget);
		Buffer.ClearRenderTarget(false, true, Color.clear);
		if (this.masks != null && this.masks.Count > 0)
		{
			for (int i = 0; i < this.masks.Count; i++)
			{
				try
				{
					if (MasksCullingGroup.IsVisible(i))
					{
						this.DrawMask(Camera, Buffer, this.masks[i]);
					}
				}
				catch (IndexOutOfRangeException)
				{
					this.DrawMask(Camera, Buffer, this.masks[i]);
				}
			}
		}
		Buffer.ReleaseTemporaryRT(num);
	}

	// Token: 0x06000038 RID: 56 RVA: 0x000037BC File Offset: 0x000019BC
	private void DrawMask(Camera Camera, CommandBuffer Buffer, ProjectionMask Mask)
	{
		if (Mask.Enabled)
		{
			for (int i = 0; i < Mask.SubMeshCount; i++)
			{
				Buffer.DrawRenderer(Mask.Renderer, Mask.Material, i, 0);
			}
		}
	}

	// Token: 0x06000039 RID: 57 RVA: 0x000037F8 File Offset: 0x000019F8
	private void UpdateProjectionBuffer(Camera Camera, CameraData Data)
	{
		if (Data.method == RenderingMethod.Deferred)
		{
			Data.projectionBuffer.Clear();
			if (this.projections != null && this.projections.Count > 0)
			{
				if (this.staticRts == null)
				{
					this.staticRts = new int[4];
				}
				if (this.StaticPass)
				{
					this.staticRts[0] = Shader.PropertyToID("_StcAlbedo");
					this.staticRts[1] = Shader.PropertyToID("_StcGloss");
					this.staticRts[2] = Shader.PropertyToID("_StcNormal");
					this.staticRts[3] = Shader.PropertyToID("_StcAmbient");
					Data.projectionBuffer.GetTemporaryRT(this.staticRts[0], -1, -1, 0, FilterMode.Point, RenderTextureFormat.ARGB32);
					Data.projectionBuffer.GetTemporaryRT(this.staticRts[1], -1, -1, 0, FilterMode.Point, RenderTextureFormat.ARGB32);
					Data.projectionBuffer.GetTemporaryRT(this.staticRts[2], -1, -1, 0, FilterMode.Point, RenderTextureFormat.ARGB2101010);
					if (Camera.allowHDR)
					{
						Data.projectionBuffer.GetTemporaryRT(this.staticRts[3], -1, -1, 0, FilterMode.Point, RenderTextureFormat.ARGB2101010);
					}
					else
					{
						Data.projectionBuffer.GetTemporaryRT(this.staticRts[3], -1, -1, 0, FilterMode.Point, RenderTextureFormat.ARGBHalf);
					}
					this.MultiChannelFullScreenBlit(Camera, Data.projectionBuffer, this.staticRts);
				}
				else
				{
					this.staticRts[2] = Shader.PropertyToID("_StcNormal");
					Data.projectionBuffer.GetTemporaryRT(this.staticRts[2], -1, -1, 0, FilterMode.Point, RenderTextureFormat.ARGB2101010);
					this.StaticNormalFullScreenBlit(Camera, Data.projectionBuffer, this.staticRts[2]);
				}
				if (this.dynamicRts == null)
				{
					this.dynamicRts = new int[4];
				}
				this.dynamicRts[0] = Shader.PropertyToID("_DynAlbedo");
				this.dynamicRts[1] = Shader.PropertyToID("_DynGloss");
				this.dynamicRts[2] = Shader.PropertyToID("_DynNormal");
				this.dynamicRts[3] = Shader.PropertyToID("_DynAmbient");
				Data.projectionBuffer.GetTemporaryRT(this.dynamicRts[0], -1, -1, 0, FilterMode.Point, RenderTextureFormat.ARGB32);
				Data.projectionBuffer.GetTemporaryRT(this.dynamicRts[1], -1, -1, 0, FilterMode.Point, RenderTextureFormat.ARGB32);
				Data.projectionBuffer.GetTemporaryRT(this.dynamicRts[2], -1, -1, 0, FilterMode.Point, RenderTextureFormat.ARGB2101010);
				if (Camera.allowHDR)
				{
					Data.projectionBuffer.GetTemporaryRT(this.dynamicRts[3], -1, -1, 0, FilterMode.Point, RenderTextureFormat.ARGB2101010);
				}
				else
				{
					Data.projectionBuffer.GetTemporaryRT(this.dynamicRts[3], -1, -1, 0, FilterMode.Point, RenderTextureFormat.ARGBHalf);
				}
				for (int i = 0; i < this.projections.Count; i++)
				{
					if (this.projections[i])
					{
						try
						{
							if (Data.projectionCulling.IsVisible(i) && (Camera.cullingMask & (1 << this.projections[i].gameObject.layer)) != 0)
							{
								this.DrawDeferredProjection(Camera, Data.projectionBuffer, this.projections[i], this.dynamicRts, i);
								this.projections[i].SetVisibility(true);
							}
							else
							{
								this.projections[i].SetVisibility(false);
							}
						}
						catch (IndexOutOfRangeException)
						{
							this.DrawDeferredProjection(Camera, Data.projectionBuffer, this.projections[i], this.dynamicRts, i);
						}
					}
				}
				if (this.StaticPass)
				{
					Data.projectionBuffer.ReleaseTemporaryRT(this.staticRts[0]);
					Data.projectionBuffer.ReleaseTemporaryRT(this.staticRts[1]);
					Data.projectionBuffer.ReleaseTemporaryRT(this.staticRts[2]);
					Data.projectionBuffer.ReleaseTemporaryRT(this.staticRts[3]);
				}
				else
				{
					Data.projectionBuffer.ReleaseTemporaryRT(this.staticRts[2]);
				}
				Data.projectionBuffer.ReleaseTemporaryRT(this.dynamicRts[0]);
				Data.projectionBuffer.ReleaseTemporaryRT(this.dynamicRts[1]);
				Data.projectionBuffer.ReleaseTemporaryRT(this.dynamicRts[2]);
				Data.projectionBuffer.ReleaseTemporaryRT(this.dynamicRts[3]);
				return;
			}
		}
		else if (Data.projectionBuffer.sizeInBytes > 0)
		{
			Data.projectionBuffer.Clear();
		}
	}

	// Token: 0x0600003A RID: 58 RVA: 0x00003C04 File Offset: 0x00001E04
	private void DrawDeferredProjection(Camera Camera, CommandBuffer Buffer, Projection Projection, int[] Rts, int Index)
	{
		if (Projection.isActiveAndEnabled && Projection.RenderMaterial != null && Projection.DeferredBuffers != null && Projection.DeferredBuffers.Length != 0)
		{
			if (Projection.DeferredPrePass)
			{
				this.MultiChannelBlit(Camera, Buffer, Projection, Rts);
			}
			if (Camera.allowHDR)
			{
				Buffer.SetRenderTarget(Projection.DeferredHDRTargets, BuiltinRenderTextureType.CameraTarget);
			}
			else
			{
				Buffer.SetRenderTarget(Projection.DeferredTargets, BuiltinRenderTextureType.CameraTarget);
			}
			Buffer.DrawMesh(this.Cube, Projection.RenderMatrix, Projection.RenderMaterial, 0, Projection.DeferredPass, Projection.MaterialProperties);
		}
	}

	// Token: 0x0600003B RID: 59 RVA: 0x00003CA4 File Offset: 0x00001EA4
	public RenderTargetIdentifier[] PassesToTargets(bool[] Channels, bool HDR)
	{
		int num = 0;
		if (Channels[0])
		{
			num += 2;
		}
		if (Channels[1])
		{
			num++;
		}
		if (Channels[2])
		{
			num++;
		}
		RenderTargetIdentifier[] array = null;
		switch (num)
		{
		case 0:
			return null;
		case 1:
			array = this.one;
			break;
		case 2:
			array = this.two;
			break;
		case 3:
			array = this.three;
			break;
		case 4:
			array = this.four;
			break;
		}
		num = 0;
		if (Channels[0])
		{
			array[num] = BuiltinRenderTextureType.GBuffer0;
			num++;
		}
		if (Channels[1])
		{
			array[num] = BuiltinRenderTextureType.GBuffer1;
			num++;
		}
		if (Channels[2])
		{
			array[num] = BuiltinRenderTextureType.GBuffer2;
			num++;
		}
		if (Channels[0])
		{
			if (HDR)
			{
				array[num] = BuiltinRenderTextureType.CameraTarget;
				num++;
			}
			else
			{
				array[num] = BuiltinRenderTextureType.GBuffer3;
				num++;
			}
		}
		return array;
	}

	// Token: 0x0600003C RID: 60 RVA: 0x00003D88 File Offset: 0x00001F88
	private void MultiChannelBlit(Camera Camera, CommandBuffer Buffer, Projection Projection, int[] Rts)
	{
		if (Projection.DeferredBuffers[0] && Projection.DeferredBuffers[1] && Projection.DeferredBuffers[2])
		{
			this.four[0] = Rts[0];
			this.four[1] = Rts[1];
			this.four[2] = Rts[2];
			this.four[3] = Rts[3];
			this.DrawPrePass(Camera, Buffer, this.four, 6, Projection);
			return;
		}
		if (Projection.DeferredBuffers[1] && Projection.DeferredBuffers[2])
		{
			this.two[0] = Rts[1];
			this.two[1] = Rts[2];
			this.DrawPrePass(Camera, Buffer, this.two, 5, Projection);
			return;
		}
		if (Projection.DeferredBuffers[0] && Projection.DeferredBuffers[2])
		{
			this.three[0] = Rts[0];
			this.three[1] = Rts[2];
			this.three[2] = Rts[3];
			this.DrawPrePass(Camera, Buffer, this.three, 4, Projection);
			return;
		}
		if (Projection.DeferredBuffers[0] && Projection.DeferredBuffers[1])
		{
			this.three[0] = Rts[0];
			this.three[1] = Rts[1];
			this.three[2] = Rts[3];
			this.DrawPrePass(Camera, Buffer, this.three, 3, Projection);
			return;
		}
		if (Projection.DeferredBuffers[2])
		{
			this.one[0] = Rts[2];
			this.DrawPrePass(Camera, Buffer, this.one, 2, Projection);
			return;
		}
		if (Projection.DeferredBuffers[1])
		{
			this.one[0] = Rts[1];
			this.DrawPrePass(Camera, Buffer, this.one, 1, Projection);
			return;
		}
		this.two[0] = Rts[0];
		this.two[1] = Rts[3];
		this.DrawPrePass(Camera, Buffer, this.two, 0, Projection);
	}

	// Token: 0x0600003D RID: 61 RVA: 0x00003FC9 File Offset: 0x000021C9
	private void DrawPrePass(Camera Camera, CommandBuffer Buffer, RenderTargetIdentifier[] Rts, int Pass, Projection Projection)
	{
		if (Rts.Length != 0)
		{
			Buffer.SetRenderTarget(Rts, BuiltinRenderTextureType.CameraTarget);
			Buffer.DrawMesh(this.Cube, Projection.RenderMatrix, this.Mat_DeferredBlit, 0, Pass);
		}
	}

	// Token: 0x0600003E RID: 62 RVA: 0x00003FF8 File Offset: 0x000021F8
	private void StaticNormalFullScreenBlit(Camera Camera, CommandBuffer Buffer, int Rt)
	{
		Buffer.SetRenderTarget(Rt, BuiltinRenderTextureType.CameraTarget);
		Buffer.DrawMesh(this.CameraBlit, Camera.transform.localToWorldMatrix, this.Mat_DeferredBlit, 0, 2);
	}

	// Token: 0x0600003F RID: 63 RVA: 0x0000402C File Offset: 0x0000222C
	private void MultiChannelFullScreenBlit(Camera Camera, CommandBuffer Buffer, int[] Rts)
	{
		this.four[0] = Rts[0];
		this.four[1] = Rts[1];
		this.four[2] = Rts[2];
		this.four[3] = Rts[3];
		Buffer.SetRenderTarget(this.four, BuiltinRenderTextureType.CameraTarget);
		Buffer.DrawMesh(this.CameraBlit, Camera.transform.localToWorldMatrix, this.Mat_DeferredBlit, 0, 6);
	}

	// Token: 0x04000001 RID: 1
	private static DynamicDecals system;

	// Token: 0x04000002 RID: 2
	public static List<Camera> validCameras = new List<Camera>();

	// Token: 0x04000003 RID: 3
	public SystemPath renderingPath;

	// Token: 0x04000004 RID: 4
	private DynamicDecalSettings settings;

	// Token: 0x04000005 RID: 5
	private bool sceneFocus;

	// Token: 0x04000006 RID: 6
	private bool cameraClipping;

	// Token: 0x04000007 RID: 7
	private Shader normalShader;

	// Token: 0x04000008 RID: 8
	private Material deferredBlit;

	// Token: 0x04000009 RID: 9
	private Material metallic;

	// Token: 0x0400000A RID: 10
	private Material metallicCutout;

	// Token: 0x0400000B RID: 11
	private Material specular;

	// Token: 0x0400000C RID: 12
	private Material specularCutout;

	// Token: 0x0400000D RID: 13
	private Material unlit;

	// Token: 0x0400000E RID: 14
	private Material unlitCutout;

	// Token: 0x0400000F RID: 15
	private Material roughness;

	// Token: 0x04000010 RID: 16
	private Material roughnessCutout;

	// Token: 0x04000011 RID: 17
	private Material normal;

	// Token: 0x04000012 RID: 18
	private Material normalCutout;

	// Token: 0x04000013 RID: 19
	private Material omnidecal;

	// Token: 0x04000014 RID: 20
	private Material omnidecalCutout;

	// Token: 0x04000015 RID: 21
	private Material eraser;

	// Token: 0x04000016 RID: 22
	private Material eraserCutout;

	// Token: 0x04000017 RID: 23
	private Material eraserGrab;

	// Token: 0x04000018 RID: 24
	private Mesh cube;

	// Token: 0x04000019 RID: 25
	private Mesh cameraBlit;

	// Token: 0x0400001A RID: 26
	private bool sortingProjections;

	// Token: 0x0400001B RID: 27
	private bool sort;

	// Token: 0x0400001C RID: 28
	private List<Projection> projections;

	// Token: 0x0400001D RID: 29
	private BoundingSphere[] projectionSpheres;

	// Token: 0x0400001E RID: 30
	private int staticCount;

	// Token: 0x0400001F RID: 31
	private List<ProjectionMask> masks;

	// Token: 0x04000020 RID: 32
	private BoundingSphere[] maskSpheres;

	// Token: 0x04000021 RID: 33
	private Dictionary<MaskValue, Material> MaskMaterials;

	// Token: 0x04000022 RID: 34
	internal Dictionary<Camera, CameraData> cameraData = new Dictionary<Camera, CameraData>();

	// Token: 0x04000023 RID: 35
	private Camera customCamera;

	// Token: 0x04000024 RID: 36
	public Rect FullRect = new Rect(0f, 0f, 1f, 1f);

	// Token: 0x04000025 RID: 37
	private Dictionary<int, ProjectionPool> Pools;

	// Token: 0x04000026 RID: 38
	private bool initialized;

	// Token: 0x04000027 RID: 39
	private RenderTargetIdentifier[] one = new RenderTargetIdentifier[1];

	// Token: 0x04000028 RID: 40
	private RenderTargetIdentifier[] two = new RenderTargetIdentifier[2];

	// Token: 0x04000029 RID: 41
	private RenderTargetIdentifier[] three = new RenderTargetIdentifier[3];

	// Token: 0x0400002A RID: 42
	private RenderTargetIdentifier[] four = new RenderTargetIdentifier[4];

	// Token: 0x0400002B RID: 43
	private int[] staticRts;

	// Token: 0x0400002C RID: 44
	private int[] dynamicRts;
}
