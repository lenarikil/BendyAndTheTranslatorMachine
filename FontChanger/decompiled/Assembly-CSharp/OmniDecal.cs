using System;
using UnityEngine;

// Token: 0x02000017 RID: 23
[ExecuteInEditMode]
public class OmniDecal : Projection
{
	// Token: 0x17000055 RID: 85
	// (get) Token: 0x060000F5 RID: 245 RVA: 0x0000653D File Offset: 0x0000473D
	// (set) Token: 0x060000F6 RID: 246 RVA: 0x00006545 File Offset: 0x00004745
	public Texture2D MainTex
	{
		get
		{
			return this.mainTex;
		}
		set
		{
			this.mainTex = value;
			base.UpdateMaterial();
		}
	}

	// Token: 0x17000056 RID: 86
	// (get) Token: 0x060000F7 RID: 247 RVA: 0x00006554 File Offset: 0x00004754
	// (set) Token: 0x060000F8 RID: 248 RVA: 0x0000655C File Offset: 0x0000475C
	public Color Color
	{
		get
		{
			return this.color;
		}
		set
		{
			this.color = value;
			base.UpdateMaterial();
		}
	}

	// Token: 0x17000057 RID: 87
	// (get) Token: 0x060000F9 RID: 249 RVA: 0x0000656B File Offset: 0x0000476B
	public override Material RenderMaterial
	{
		get
		{
			if (this.transparencyType != TransparencyType.Blend)
			{
				return DynamicDecals.System.Mat_OmniDecalCutout;
			}
			return DynamicDecals.System.Mat_OmniDecal;
		}
	}

	// Token: 0x17000058 RID: 88
	// (get) Token: 0x060000FA RID: 250 RVA: 0x0000658B File Offset: 0x0000478B
	public override int DeferredPass
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x17000059 RID: 89
	// (get) Token: 0x060000FB RID: 251 RVA: 0x0000658E File Offset: 0x0000478E
	public override bool DeferredPrePass
	{
		get
		{
			return this.transparencyType == TransparencyType.Blend;
		}
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00006599 File Offset: 0x00004799
	protected override void GrabIds()
	{
		base.GrabIds();
		this._MainTex = Shader.PropertyToID("_MainTex");
		this._Color = Shader.PropertyToID("_Color");
	}

	// Token: 0x060000FD RID: 253 RVA: 0x000065C1 File Offset: 0x000047C1
	protected override void UpdateMaterialProperties()
	{
		base.UpdateMaterialProperties();
		this.UpdateColor();
	}

	// Token: 0x060000FE RID: 254 RVA: 0x000065D0 File Offset: 0x000047D0
	private void UpdateColor()
	{
		if (this.mainTex != null)
		{
			this.materialProperties.SetTexture(this._MainTex, this.mainTex);
		}
		Color color = this.color;
		color.a *= base.AlphaModifier;
		this.materialProperties.SetColor(this._Color, color);
	}

	// Token: 0x060000FF RID: 255 RVA: 0x0000662C File Offset: 0x0000482C
	protected override void UpdateDeferredRendering()
	{
		base.DeferredBuffers = this.buffers;
		base.UpdateDeferredRendering();
	}

	// Token: 0x06000100 RID: 256 RVA: 0x00006640 File Offset: 0x00004840
	protected override void UpdateForwardRendering(MeshRenderer Renderer)
	{
		if (Renderer.sharedMaterials.Length != 1)
		{
			Renderer.sharedMaterials = new Material[1];
		}
		if (this.transparencyType == TransparencyType.Blend)
		{
			Renderer.sharedMaterial = new Material(DynamicDecals.System.Mat_OmniDecal);
		}
		else
		{
			Renderer.sharedMaterial = new Material(DynamicDecals.System.Mat_OmniDecalCutout);
		}
		base.UpdateForwardRendering(Renderer);
	}

	// Token: 0x06000101 RID: 257 RVA: 0x000066A0 File Offset: 0x000048A0
	public void CopyAllProperties(OmniDecal Target, bool IncludeTextures = true)
	{
		if (Target != null)
		{
			base.CopyBaseProperties(Target);
			this.CopyProperties(Target, IncludeTextures);
			base.CopyMaskProperties(Target);
			return;
		}
		Debug.LogWarning("No Decal found to copy from");
	}

	// Token: 0x06000102 RID: 258 RVA: 0x000066CC File Offset: 0x000048CC
	public void CopyProperties(OmniDecal Target, bool IncludeTextures = true)
	{
		if (IncludeTextures)
		{
			this.MainTex = Target.MainTex;
		}
		this.Color = Target.Color;
	}

	// Token: 0x040000C1 RID: 193
	[SerializeField]
	public Texture2D mainTex;

	// Token: 0x040000C2 RID: 194
	[SerializeField]
	public Color color = Color.white;

	// Token: 0x040000C3 RID: 195
	private bool[] buffers = new bool[] { true, true, false, true };

	// Token: 0x040000C4 RID: 196
	private int _MainTex;

	// Token: 0x040000C5 RID: 197
	private int _Color;
}
