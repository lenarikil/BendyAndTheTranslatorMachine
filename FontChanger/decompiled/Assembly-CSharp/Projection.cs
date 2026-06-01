using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200000A RID: 10
[ExecuteInEditMode]
public abstract class Projection : MonoBehaviour
{
	// Token: 0x17000019 RID: 25
	// (get) Token: 0x0600004D RID: 77 RVA: 0x000045F0 File Offset: 0x000027F0
	// (set) Token: 0x0600004E RID: 78 RVA: 0x000045F8 File Offset: 0x000027F8
	public int Priority
	{
		get
		{
			return this.priority;
		}
		set
		{
			this.priority = value;
			this.Reprioritise();
		}
	}

	// Token: 0x1700001A RID: 26
	// (get) Token: 0x0600004F RID: 79 RVA: 0x00004607 File Offset: 0x00002807
	// (set) Token: 0x06000050 RID: 80 RVA: 0x00004610 File Offset: 0x00002810
	public TransparencyType TransparencyType
	{
		get
		{
			return this.transparencyType;
		}
		set
		{
			this.transparencyType = value;
			TransparencyType transparencyType = this.transparencyType;
			if (transparencyType != TransparencyType.Cutout)
			{
				if (transparencyType != TransparencyType.Blend)
				{
				}
			}
			else
			{
				this.cutoff = 0.2f;
			}
			this.ReplaceMaterial();
			this.UpdateMaterial();
		}
	}

	// Token: 0x1700001B RID: 27
	// (get) Token: 0x06000051 RID: 81 RVA: 0x0000464B File Offset: 0x0000284B
	// (set) Token: 0x06000052 RID: 82 RVA: 0x00004653 File Offset: 0x00002853
	public float AlphaCutoff
	{
		get
		{
			return this.cutoff;
		}
		set
		{
			this.cutoff = Mathf.Clamp01(value);
			this.UpdateMaterial();
		}
	}

	// Token: 0x1700001C RID: 28
	// (get) Token: 0x06000053 RID: 83 RVA: 0x00004667 File Offset: 0x00002867
	// (set) Token: 0x06000054 RID: 84 RVA: 0x0000466F File Offset: 0x0000286F
	public MaskMethod MaskMethod
	{
		get
		{
			return this.maskMethod;
		}
		set
		{
			this.maskMethod = value;
			this.UpdateMaterial();
		}
	}

	// Token: 0x1700001D RID: 29
	// (get) Token: 0x06000055 RID: 85 RVA: 0x0000467E File Offset: 0x0000287E
	// (set) Token: 0x06000056 RID: 86 RVA: 0x00004688 File Offset: 0x00002888
	public bool MaskLayer1
	{
		get
		{
			return this.masks[0];
		}
		set
		{
			this.masks[0] = value;
			this.UpdateMaterial();
		}
	}

	// Token: 0x1700001E RID: 30
	// (get) Token: 0x06000057 RID: 87 RVA: 0x00004699 File Offset: 0x00002899
	// (set) Token: 0x06000058 RID: 88 RVA: 0x000046A3 File Offset: 0x000028A3
	public bool MaskLayer2
	{
		get
		{
			return this.masks[1];
		}
		set
		{
			this.masks[1] = value;
			this.UpdateMaterial();
		}
	}

	// Token: 0x1700001F RID: 31
	// (get) Token: 0x06000059 RID: 89 RVA: 0x000046B4 File Offset: 0x000028B4
	// (set) Token: 0x0600005A RID: 90 RVA: 0x000046BE File Offset: 0x000028BE
	public bool MaskLayer3
	{
		get
		{
			return this.masks[2];
		}
		set
		{
			this.masks[2] = value;
			this.UpdateMaterial();
		}
	}

	// Token: 0x17000020 RID: 32
	// (get) Token: 0x0600005B RID: 91 RVA: 0x000046CF File Offset: 0x000028CF
	// (set) Token: 0x0600005C RID: 92 RVA: 0x000046D9 File Offset: 0x000028D9
	public bool MaskLayer4
	{
		get
		{
			return this.masks[3];
		}
		set
		{
			this.masks[3] = value;
			this.UpdateMaterial();
		}
	}

	// Token: 0x17000021 RID: 33
	// (get) Token: 0x0600005D RID: 93 RVA: 0x000046EA File Offset: 0x000028EA
	// (set) Token: 0x0600005E RID: 94 RVA: 0x000046F2 File Offset: 0x000028F2
	public PoolItem PoolItem
	{
		get
		{
			return this.poolItem;
		}
		set
		{
			this.poolItem = value;
		}
	}

	// Token: 0x17000022 RID: 34
	// (get) Token: 0x0600005F RID: 95 RVA: 0x000046FB File Offset: 0x000028FB
	// (set) Token: 0x06000060 RID: 96 RVA: 0x00004703 File Offset: 0x00002903
	public float ScaleModifier
	{
		get
		{
			return this.scaleModifier;
		}
		set
		{
			this.scaleModifier = value;
		}
	}

	// Token: 0x17000023 RID: 35
	// (get) Token: 0x06000061 RID: 97 RVA: 0x0000470C File Offset: 0x0000290C
	// (set) Token: 0x06000062 RID: 98 RVA: 0x00004714 File Offset: 0x00002914
	public float AlphaModifier
	{
		get
		{
			return this.alphaModifier;
		}
		set
		{
			this.alphaModifier = Mathf.Clamp01(value);
			this.UpdateMaterial();
		}
	}

	// Token: 0x17000024 RID: 36
	// (get) Token: 0x06000063 RID: 99 RVA: 0x00004728 File Offset: 0x00002928
	public bool Visible
	{
		get
		{
			if (this && DynamicDecals.System.SystemPath != SystemPath.Deferred)
			{
				MeshRenderer component = base.GetComponent<MeshRenderer>();
				return !(component != null) || component.isVisible;
			}
			Visibility visibility = this.visibility;
			return visibility != Visibility.NotVisible;
		}
	}

	// Token: 0x17000025 RID: 37
	// (get) Token: 0x06000064 RID: 100 RVA: 0x00004778 File Offset: 0x00002978
	public Matrix4x4 RenderMatrix
	{
		get
		{
			if (this.scaleModifier == 1f)
			{
				return base.transform.localToWorldMatrix;
			}
			return base.transform.localToWorldMatrix * Matrix4x4.Scale(new Vector3(this.scaleModifier, this.scaleModifier, this.scaleModifier));
		}
	}

	// Token: 0x17000026 RID: 38
	// (get) Token: 0x06000065 RID: 101
	public abstract Material RenderMaterial { get; }

	// Token: 0x17000027 RID: 39
	// (get) Token: 0x06000066 RID: 102
	public abstract int DeferredPass { get; }

	// Token: 0x17000028 RID: 40
	// (get) Token: 0x06000067 RID: 103
	public abstract bool DeferredPrePass { get; }

	// Token: 0x17000029 RID: 41
	// (get) Token: 0x06000068 RID: 104 RVA: 0x000047CA File Offset: 0x000029CA
	// (set) Token: 0x06000069 RID: 105 RVA: 0x000047D2 File Offset: 0x000029D2
	public bool[] DeferredBuffers { get; set; }

	// Token: 0x1700002A RID: 42
	// (get) Token: 0x0600006A RID: 106 RVA: 0x000047DB File Offset: 0x000029DB
	// (set) Token: 0x0600006B RID: 107 RVA: 0x00004817 File Offset: 0x00002A17
	public RenderTargetIdentifier[] DeferredTargets
	{
		get
		{
			if (this.deferredTargets == null || this.deferredTargets.Length < 1)
			{
				this.deferredTargets = (RenderTargetIdentifier[])DynamicDecals.System.PassesToTargets(this.DeferredBuffers, false).Clone();
			}
			return this.deferredTargets;
		}
		set
		{
			this.deferredTargets = value;
		}
	}

	// Token: 0x1700002B RID: 43
	// (get) Token: 0x0600006C RID: 108 RVA: 0x00004820 File Offset: 0x00002A20
	// (set) Token: 0x0600006D RID: 109 RVA: 0x0000485C File Offset: 0x00002A5C
	public RenderTargetIdentifier[] DeferredHDRTargets
	{
		get
		{
			if (this.deferredHDRTargets == null || this.deferredHDRTargets.Length < 1)
			{
				this.deferredHDRTargets = (RenderTargetIdentifier[])DynamicDecals.System.PassesToTargets(this.DeferredBuffers, true).Clone();
			}
			return this.deferredHDRTargets;
		}
		set
		{
			this.deferredHDRTargets = value;
		}
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00004865 File Offset: 0x00002A65
	protected virtual void GrabIds()
	{
		this._Cutoff = Shader.PropertyToID("_Cutoff");
		this._MaskBase = Shader.PropertyToID("_MaskBase");
		this._MaskLayers = Shader.PropertyToID("_MaskLayers");
	}

	// Token: 0x0600006F RID: 111 RVA: 0x00004897 File Offset: 0x00002A97
	private void Start()
	{
		this.Initialize();
	}

	// Token: 0x06000070 RID: 112 RVA: 0x0000489F File Offset: 0x00002A9F
	private void OnEnable()
	{
		if (!Application.isPlaying)
		{
			this.Initialize();
		}
	}

	// Token: 0x06000071 RID: 113 RVA: 0x000048AE File Offset: 0x00002AAE
	private void OnDisable()
	{
		if (!Application.isPlaying)
		{
			this.DestroyRenderer(false);
			this.Deregister();
		}
	}

	// Token: 0x06000072 RID: 114 RVA: 0x000048C4 File Offset: 0x00002AC4
	private void Initialize()
	{
		this.GrabIds();
		this.UpdateMaterialImmeditately();
		this.UpdateRenderer();
		this.Register();
	}

	// Token: 0x1700002C RID: 44
	// (get) Token: 0x06000073 RID: 115 RVA: 0x000048DE File Offset: 0x00002ADE
	// (set) Token: 0x06000074 RID: 116 RVA: 0x000048E6 File Offset: 0x00002AE6
	public float timeID { get; private set; }

	// Token: 0x06000075 RID: 117 RVA: 0x000048EF File Offset: 0x00002AEF
	private void Register()
	{
		this.timeID = Time.timeSinceLevelLoad;
		DynamicDecals.System.AddProjection(this);
	}

	// Token: 0x06000076 RID: 118 RVA: 0x00004907 File Offset: 0x00002B07
	private void Deregister()
	{
		DynamicDecals.System.RemoveProjection(this);
	}

	// Token: 0x06000077 RID: 119 RVA: 0x00004914 File Offset: 0x00002B14
	public void Reprioritise()
	{
		this.Reprioritise(false);
	}

	// Token: 0x06000078 RID: 120 RVA: 0x0000491D File Offset: 0x00002B1D
	public void Reprioritise(bool DelayedSort)
	{
		if (DelayedSort)
		{
			DynamicDecals.System.Sort();
			return;
		}
		this.Deregister();
		this.Register();
	}

	// Token: 0x06000079 RID: 121 RVA: 0x00004939 File Offset: 0x00002B39
	public virtual void UpdateProjection()
	{
		if (!base.enabled)
		{
			return;
		}
		this.visibility = Visibility.Unknown;
		if (DynamicDecals.System.SystemPath == SystemPath.Forward && this.RequiresRenderer)
		{
			this.UpdateRenderer();
			return;
		}
		this.DestroyRenderer(true);
	}

	// Token: 0x0600007A RID: 122 RVA: 0x0000496D File Offset: 0x00002B6D
	public void ReplaceMaterial()
	{
		this.replaceDeferred = true;
		this.replaceForward = true;
	}

	// Token: 0x0600007B RID: 123 RVA: 0x0000497D File Offset: 0x00002B7D
	public void UpdateMaterialImmeditately()
	{
		this.UpdateMaterialProperties();
		this.materialUpdated = true;
		this.materialApplied = false;
	}

	// Token: 0x0600007C RID: 124 RVA: 0x00004993 File Offset: 0x00002B93
	public void UpdateMaterial()
	{
		this.materialUpdated = false;
		this.materialApplied = false;
	}

	// Token: 0x1700002D RID: 45
	// (get) Token: 0x0600007D RID: 125 RVA: 0x000049A3 File Offset: 0x00002BA3
	public MaterialPropertyBlock MaterialProperties
	{
		get
		{
			if (!this.materialUpdated)
			{
				this.UpdateMaterialProperties();
			}
			this.materialUpdated = true;
			return this.materialProperties;
		}
	}

	// Token: 0x0600007E RID: 126 RVA: 0x000049C0 File Offset: 0x00002BC0
	protected virtual void UpdateMaterialProperties()
	{
		if (this.materialProperties == null)
		{
			this.materialProperties = new MaterialPropertyBlock();
		}
		else
		{
			this.materialProperties.Clear();
		}
		this.UpdateTransparency();
		this.UpdateMasking();
		if (this.replaceDeferred)
		{
			this.UpdateDeferredRendering();
			this.replaceDeferred = false;
		}
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00004A0E File Offset: 0x00002C0E
	private void UpdateTransparency()
	{
		this.materialProperties.SetFloat(this._Cutoff, this.cutoff);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00004A28 File Offset: 0x00002C28
	private void UpdateMasking()
	{
		MaskMethod maskMethod = this.maskMethod;
		if (maskMethod == MaskMethod.DrawOnEverythingExcept)
		{
			this.materialProperties.SetFloat(this._MaskBase, 1f);
			this.MaskLayers.r = (this.masks[0] ? 0f : 0.5f);
			this.MaskLayers.g = (this.masks[1] ? 0f : 0.5f);
			this.MaskLayers.b = (this.masks[2] ? 0f : 0.5f);
			this.MaskLayers.a = (this.masks[3] ? 0f : 0.5f);
			this.materialProperties.SetVector(this._MaskLayers, this.MaskLayers);
			return;
		}
		if (maskMethod != MaskMethod.OnlyDrawOn)
		{
			return;
		}
		this.materialProperties.SetFloat(this._MaskBase, 0f);
		this.MaskLayers.r = (this.masks[0] ? 1f : 0.5f);
		this.MaskLayers.g = (this.masks[1] ? 1f : 0.5f);
		this.MaskLayers.b = (this.masks[2] ? 1f : 0.5f);
		this.MaskLayers.a = (this.masks[3] ? 1f : 0.5f);
		this.materialProperties.SetVector(this._MaskLayers, this.MaskLayers);
	}

	// Token: 0x06000081 RID: 129 RVA: 0x00004BB4 File Offset: 0x00002DB4
	protected virtual void UpdateDeferredRendering()
	{
		this.DeferredTargets = (RenderTargetIdentifier[])DynamicDecals.System.PassesToTargets(this.DeferredBuffers, false).Clone();
		this.DeferredHDRTargets = (RenderTargetIdentifier[])DynamicDecals.System.PassesToTargets(this.DeferredBuffers, true).Clone();
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00004C03 File Offset: 0x00002E03
	protected virtual void UpdateForwardRendering(MeshRenderer Renderer)
	{
		Renderer.sharedMaterial.renderQueue = 2455 + this.Priority;
	}

	// Token: 0x1700002E RID: 46
	// (get) Token: 0x06000083 RID: 131 RVA: 0x00004C1C File Offset: 0x00002E1C
	protected virtual bool RequiresRenderer
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000084 RID: 132 RVA: 0x00004C20 File Offset: 0x00002E20
	private void UpdateRenderer()
	{
		MeshRenderer meshRenderer = null;
		if (!this.forwardRenderer)
		{
			foreach (object obj in base.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.name == "Forward Renderer")
				{
					this.forwardRenderer = transform;
				}
			}
			if (!this.forwardRenderer)
			{
				this.forwardRenderer = new GameObject("Forward Renderer").transform;
				this.forwardRenderer.SetParent(base.transform, false);
				this.forwardRenderer.gameObject.layer = base.gameObject.layer;
				this.forwardRenderer.gameObject.hideFlags = HideFlags.HideAndDontSave;
				this.forwardRenderer.gameObject.AddComponent<MeshFilter>().mesh = DynamicDecals.System.Cube;
				meshRenderer = this.forwardRenderer.gameObject.AddComponent<MeshRenderer>();
				meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
				this.UpdateMaterial();
			}
		}
		if (meshRenderer == null)
		{
			meshRenderer = this.forwardRenderer.GetComponent<MeshRenderer>();
		}
		if (this.replaceForward || meshRenderer.sharedMaterial == null)
		{
			this.DestroyMaterials(meshRenderer);
			this.UpdateForwardRendering(meshRenderer);
			this.replaceForward = false;
		}
		if (!this.materialApplied)
		{
			meshRenderer.SetPropertyBlock(this.MaterialProperties);
			this.materialApplied = true;
		}
		float num = Mathf.Clamp(this.scaleModifier, 1E-08f, 1E+09f);
		this.forwardRenderer.localScale = new Vector3(num, num, num);
	}

	// Token: 0x06000085 RID: 133 RVA: 0x00004DC8 File Offset: 0x00002FC8
	private void DestroyRenderer(bool ForceDestroy = true)
	{
		if (this.forwardRenderer && Application.isPlaying)
		{
			this.DestroyMaterials(this.forwardRenderer.GetComponent<MeshRenderer>());
			Object.Destroy(this.forwardRenderer.gameObject);
		}
	}

	// Token: 0x06000086 RID: 134 RVA: 0x00004E00 File Offset: 0x00003000
	private void DestroyMaterials(MeshRenderer Renderer)
	{
		if (Renderer.sharedMaterials != null && Renderer.sharedMaterials.Length != 0)
		{
			for (int i = 0; i < Renderer.sharedMaterials.Length; i++)
			{
				if (Application.isPlaying)
				{
					Object.Destroy(Renderer.sharedMaterials[i]);
				}
				else
				{
					Object.DestroyImmediate(Renderer.sharedMaterials[i], true);
				}
			}
		}
	}

	// Token: 0x06000087 RID: 135 RVA: 0x00004E55 File Offset: 0x00003055
	public void SetVisibility(bool Visible)
	{
		if (!Visible && this.visibility == Visibility.Unknown)
		{
			this.visibility = Visibility.NotVisible;
		}
		if (Visible)
		{
			this.visibility = Visibility.Visible;
		}
	}

	// Token: 0x06000088 RID: 136 RVA: 0x00004E74 File Offset: 0x00003074
	public void Fade(FadeMethod Method, float InDuration, float Delay, float OutDuration)
	{
		if (this.poolItem != null)
		{
			this.poolItem.Fade(Method, InDuration, Delay, OutDuration);
			float num;
			if (InDuration > 0f)
			{
				num = 0f;
			}
			else
			{
				num = 1f;
			}
			if (Method == FadeMethod.Alpha || Method == FadeMethod.Both)
			{
				this.AlphaModifier = num;
			}
			if (Method == FadeMethod.Scale || Method == FadeMethod.Both)
			{
				this.ScaleModifier = num;
			}
			this.UpdateMaterialImmeditately();
		}
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00004ED9 File Offset: 0x000030D9
	public void Culled(CullMethod Method, float Duration)
	{
		if (this.poolItem != null)
		{
			this.poolItem.Culled(Method, Duration);
		}
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00004EF0 File Offset: 0x000030F0
	public void Return()
	{
		if (this.poolItem != null)
		{
			this.poolItem.Return();
		}
	}

	// Token: 0x0600008B RID: 139 RVA: 0x00004F08 File Offset: 0x00003108
	public float CheckIntersecting(Vector3 Point)
	{
		Vector3 vector = base.transform.InverseTransformPoint(Point);
		return Mathf.Clamp01(2f * (0.5f - Mathf.Max(new float[]
		{
			Mathf.Abs(vector.x),
			Mathf.Abs(vector.y),
			Mathf.Abs(vector.z)
		})));
	}

	// Token: 0x0600008C RID: 140 RVA: 0x00004F68 File Offset: 0x00003168
	public void CopyBaseProperties(Projection Target)
	{
		this.Priority = Target.Priority;
		base.transform.localScale = Target.transform.localScale;
		this.TransparencyType = Target.TransparencyType;
		this.AlphaCutoff = Target.AlphaCutoff;
	}

	// Token: 0x0600008D RID: 141 RVA: 0x00004FA4 File Offset: 0x000031A4
	public void CopyMaskProperties(Projection Target)
	{
		this.MaskMethod = Target.MaskMethod;
		this.MaskLayer1 = Target.MaskLayer1;
		this.MaskLayer2 = Target.MaskLayer2;
		this.MaskLayer3 = Target.MaskLayer3;
		this.MaskLayer4 = Target.MaskLayer4;
	}

	// Token: 0x0400004F RID: 79
	[SerializeField]
	private int priority;

	// Token: 0x04000050 RID: 80
	[SerializeField]
	protected TransparencyType transparencyType;

	// Token: 0x04000051 RID: 81
	[SerializeField]
	private float cutoff = 0.2f;

	// Token: 0x04000052 RID: 82
	[SerializeField]
	private MaskMethod maskMethod;

	// Token: 0x04000053 RID: 83
	[SerializeField]
	private bool[] masks = new bool[4];

	// Token: 0x04000054 RID: 84
	private Color MaskLayers;

	// Token: 0x04000055 RID: 85
	private PoolItem poolItem;

	// Token: 0x04000056 RID: 86
	private float scaleModifier = 1f;

	// Token: 0x04000057 RID: 87
	private float alphaModifier = 1f;

	// Token: 0x04000058 RID: 88
	private Visibility visibility;

	// Token: 0x04000059 RID: 89
	protected Transform forwardRenderer;

	// Token: 0x0400005A RID: 90
	private RenderTargetIdentifier[] deferredTargets;

	// Token: 0x0400005B RID: 91
	private RenderTargetIdentifier[] deferredHDRTargets;

	// Token: 0x0400005C RID: 92
	private int _Cutoff;

	// Token: 0x0400005D RID: 93
	private int _MaskBase;

	// Token: 0x0400005E RID: 94
	private int _MaskLayers;

	// Token: 0x04000060 RID: 96
	private bool replaceDeferred = true;

	// Token: 0x04000061 RID: 97
	private bool replaceForward = true;

	// Token: 0x04000062 RID: 98
	private bool materialUpdated;

	// Token: 0x04000063 RID: 99
	private bool materialApplied;

	// Token: 0x04000064 RID: 100
	protected MaterialPropertyBlock materialProperties;
}
