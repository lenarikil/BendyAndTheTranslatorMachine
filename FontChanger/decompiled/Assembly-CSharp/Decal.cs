using System;
using UnityEngine;

// Token: 0x02000013 RID: 19
[ExecuteInEditMode]
public class Decal : Projection
{
	// Token: 0x17000037 RID: 55
	// (get) Token: 0x060000A6 RID: 166 RVA: 0x0000570E File Offset: 0x0000390E
	// (set) Token: 0x060000A7 RID: 167 RVA: 0x00005716 File Offset: 0x00003916
	public DecalType DecalType
	{
		get
		{
			return this.decalType;
		}
		set
		{
			this.decalType = value;
			base.ReplaceMaterial();
			base.UpdateMaterial();
		}
	}

	// Token: 0x17000038 RID: 56
	// (get) Token: 0x060000A8 RID: 168 RVA: 0x0000572B File Offset: 0x0000392B
	// (set) Token: 0x060000A9 RID: 169 RVA: 0x00005733 File Offset: 0x00003933
	public LightingModel LightModel
	{
		get
		{
			return this.lightingModel;
		}
		set
		{
			this.lightingModel = value;
			base.ReplaceMaterial();
			base.UpdateMaterial();
		}
	}

	// Token: 0x17000039 RID: 57
	// (get) Token: 0x060000AA RID: 170 RVA: 0x00005748 File Offset: 0x00003948
	// (set) Token: 0x060000AB RID: 171 RVA: 0x00005750 File Offset: 0x00003950
	public GlossType GlossType
	{
		get
		{
			return this.glossType;
		}
		set
		{
			this.glossType = value;
			base.ReplaceMaterial();
			base.UpdateMaterial();
		}
	}

	// Token: 0x1700003A RID: 58
	// (get) Token: 0x060000AC RID: 172 RVA: 0x00005765 File Offset: 0x00003965
	// (set) Token: 0x060000AD RID: 173 RVA: 0x0000576D File Offset: 0x0000396D
	public bool Emissive
	{
		get
		{
			return this.emissive;
		}
		set
		{
			this.emissive = value;
			base.UpdateMaterial();
		}
	}

	// Token: 0x1700003B RID: 59
	// (get) Token: 0x060000AE RID: 174 RVA: 0x0000577C File Offset: 0x0000397C
	// (set) Token: 0x060000AF RID: 175 RVA: 0x00005784 File Offset: 0x00003984
	public Texture2D ShapeMap
	{
		get
		{
			return this.shapeTex;
		}
		set
		{
			this.shapeTex = value;
			base.UpdateMaterial();
		}
	}

	// Token: 0x1700003C RID: 60
	// (get) Token: 0x060000B0 RID: 176 RVA: 0x00005793 File Offset: 0x00003993
	// (set) Token: 0x060000B1 RID: 177 RVA: 0x0000579B File Offset: 0x0000399B
	public float ShapeMultiplier
	{
		get
		{
			return this.shapeMultiplier;
		}
		set
		{
			this.shapeMultiplier = value;
			base.UpdateMaterial();
		}
	}

	// Token: 0x1700003D RID: 61
	// (get) Token: 0x060000B2 RID: 178 RVA: 0x000057AA File Offset: 0x000039AA
	// (set) Token: 0x060000B3 RID: 179 RVA: 0x000057B2 File Offset: 0x000039B2
	public Texture2D AlbedoMap
	{
		get
		{
			return this.albedoTex;
		}
		set
		{
			this.albedoTex = value;
			base.UpdateMaterial();
		}
	}

	// Token: 0x1700003E RID: 62
	// (get) Token: 0x060000B4 RID: 180 RVA: 0x000057C1 File Offset: 0x000039C1
	// (set) Token: 0x060000B5 RID: 181 RVA: 0x000057C9 File Offset: 0x000039C9
	public Color AlbedoColor
	{
		get
		{
			return this.albedoColor;
		}
		set
		{
			this.albedoColor = value;
			base.UpdateMaterial();
		}
	}

	// Token: 0x1700003F RID: 63
	// (get) Token: 0x060000B6 RID: 182 RVA: 0x000057D8 File Offset: 0x000039D8
	// (set) Token: 0x060000B7 RID: 183 RVA: 0x000057E0 File Offset: 0x000039E0
	public Texture2D SmoothnessMap
	{
		get
		{
			return this.smoothnessTex;
		}
		set
		{
			this.smoothnessTex = value;
			base.UpdateMaterial();
		}
	}

	// Token: 0x17000040 RID: 64
	// (get) Token: 0x060000B8 RID: 184 RVA: 0x000057EF File Offset: 0x000039EF
	// (set) Token: 0x060000B9 RID: 185 RVA: 0x000057F7 File Offset: 0x000039F7
	public float Smoothness
	{
		get
		{
			return this.smoothness;
		}
		set
		{
			this.smoothness = Mathf.Clamp01(value);
			base.UpdateMaterial();
		}
	}

	// Token: 0x17000041 RID: 65
	// (get) Token: 0x060000BA RID: 186 RVA: 0x0000580B File Offset: 0x00003A0B
	// (set) Token: 0x060000BB RID: 187 RVA: 0x00005813 File Offset: 0x00003A13
	public Texture2D MetallicMap
	{
		get
		{
			return this.metallicTex;
		}
		set
		{
			this.metallicTex = value;
			base.UpdateMaterial();
		}
	}

	// Token: 0x17000042 RID: 66
	// (get) Token: 0x060000BC RID: 188 RVA: 0x00005822 File Offset: 0x00003A22
	// (set) Token: 0x060000BD RID: 189 RVA: 0x0000582A File Offset: 0x00003A2A
	public float Metallicity
	{
		get
		{
			return this.metallicity;
		}
		set
		{
			this.metallicity = value;
			base.UpdateMaterial();
		}
	}

	// Token: 0x17000043 RID: 67
	// (get) Token: 0x060000BE RID: 190 RVA: 0x00005839 File Offset: 0x00003A39
	// (set) Token: 0x060000BF RID: 191 RVA: 0x00005841 File Offset: 0x00003A41
	public Texture2D SpecularMap
	{
		get
		{
			return this.specularTex;
		}
		set
		{
			this.specularTex = value;
			base.UpdateMaterial();
		}
	}

	// Token: 0x17000044 RID: 68
	// (get) Token: 0x060000C0 RID: 192 RVA: 0x00005850 File Offset: 0x00003A50
	// (set) Token: 0x060000C1 RID: 193 RVA: 0x00005858 File Offset: 0x00003A58
	public Color SpecularColor
	{
		get
		{
			return this.specularColor;
		}
		set
		{
			this.specularColor = value;
			base.UpdateMaterial();
		}
	}

	// Token: 0x17000045 RID: 69
	// (get) Token: 0x060000C2 RID: 194 RVA: 0x00005867 File Offset: 0x00003A67
	// (set) Token: 0x060000C3 RID: 195 RVA: 0x0000586F File Offset: 0x00003A6F
	public Texture2D NormalMap
	{
		get
		{
			return this.normalTex;
		}
		set
		{
			this.normalTex = value;
			base.UpdateMaterial();
		}
	}

	// Token: 0x17000046 RID: 70
	// (get) Token: 0x060000C4 RID: 196 RVA: 0x0000587E File Offset: 0x00003A7E
	// (set) Token: 0x060000C5 RID: 197 RVA: 0x00005886 File Offset: 0x00003A86
	public float NormalStrength
	{
		get
		{
			return this.normalStrength;
		}
		set
		{
			this.normalStrength = Mathf.Clamp(value, 0f, 4f);
			base.UpdateMaterial();
		}
	}

	// Token: 0x17000047 RID: 71
	// (get) Token: 0x060000C6 RID: 198 RVA: 0x000058A4 File Offset: 0x00003AA4
	// (set) Token: 0x060000C7 RID: 199 RVA: 0x000058AC File Offset: 0x00003AAC
	public Texture2D EmissionMap
	{
		get
		{
			return this.emissionTex;
		}
		set
		{
			this.emissionTex = value;
			base.UpdateMaterial();
		}
	}

	// Token: 0x17000048 RID: 72
	// (get) Token: 0x060000C8 RID: 200 RVA: 0x000058BB File Offset: 0x00003ABB
	// (set) Token: 0x060000C9 RID: 201 RVA: 0x000058C3 File Offset: 0x00003AC3
	public Color EmissionColor
	{
		get
		{
			return this.emissionColor;
		}
		set
		{
			this.emissionColor = value;
			base.UpdateMaterial();
		}
	}

	// Token: 0x17000049 RID: 73
	// (get) Token: 0x060000CA RID: 202 RVA: 0x000058D2 File Offset: 0x00003AD2
	// (set) Token: 0x060000CB RID: 203 RVA: 0x000058DA File Offset: 0x00003ADA
	public float EmissionIntensity
	{
		get
		{
			return this.emissionIntensity;
		}
		set
		{
			this.emissionIntensity = value;
			base.UpdateMaterial();
		}
	}

	// Token: 0x1700004A RID: 74
	// (get) Token: 0x060000CC RID: 204 RVA: 0x000058E9 File Offset: 0x00003AE9
	// (set) Token: 0x060000CD RID: 205 RVA: 0x000058F1 File Offset: 0x00003AF1
	public float ProjectionLimit
	{
		get
		{
			return this.projectionLimit;
		}
		set
		{
			this.projectionLimit = Mathf.Clamp(value, 0f, 180f);
			base.UpdateMaterial();
		}
	}

	// Token: 0x060000CE RID: 206 RVA: 0x0000590F File Offset: 0x00003B0F
	public override void UpdateProjection()
	{
		base.UpdateProjection();
		this.UpdateNormalFlip();
	}

	// Token: 0x1700004B RID: 75
	// (get) Token: 0x060000CF RID: 207 RVA: 0x0000591D File Offset: 0x00003B1D
	public override Material RenderMaterial
	{
		get
		{
			return this.renderMaterial;
		}
	}

	// Token: 0x1700004C RID: 76
	// (get) Token: 0x060000D0 RID: 208 RVA: 0x00005925 File Offset: 0x00003B25
	public override int DeferredPass
	{
		get
		{
			return this.deferredPass;
		}
	}

	// Token: 0x1700004D RID: 77
	// (get) Token: 0x060000D1 RID: 209 RVA: 0x0000592D File Offset: 0x00003B2D
	public override bool DeferredPrePass
	{
		get
		{
			return this.DecalType == DecalType.Roughness || this.transparencyType == TransparencyType.Blend;
		}
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00005948 File Offset: 0x00003B48
	protected override void GrabIds()
	{
		base.GrabIds();
		this._Glossiness = Shader.PropertyToID("_Glossiness");
		this._GlossTex = Shader.PropertyToID("_GlossTex");
		this._MainTex = Shader.PropertyToID("_MainTex");
		this._Multiplier = Shader.PropertyToID("_Multiplier");
		this._Color = Shader.PropertyToID("_Color");
		this._MetallicGlossMap = Shader.PropertyToID("_MetallicGlossMap");
		this._Metallic = Shader.PropertyToID("_Metallic");
		this._SpecGlossMap = Shader.PropertyToID("_SpecGlossMap");
		this._SpecColor = Shader.PropertyToID("_SpecColor");
		this._BumpMap = Shader.PropertyToID("_BumpMap");
		this._BumpScale = Shader.PropertyToID("_BumpScale");
		this._EmissionMap = Shader.PropertyToID("_EmissionMap");
		this._EmissionColor = Shader.PropertyToID("_EmissionColor");
		this._NormalCutoff = Shader.PropertyToID("_NormalCutoff");
		this._BumpFlip = Shader.PropertyToID("_BumpFlip");
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00005A4C File Offset: 0x00003C4C
	protected override void UpdateMaterialProperties()
	{
		base.UpdateMaterialProperties();
		this.UpdateProjectionClipping();
		switch (this.decalType)
		{
		case DecalType.Full:
			if (this.lightingModel == LightingModel.PBR)
			{
				this.UpdateGloss();
				this.UpdateNormal();
				this.UpdateEmissive();
			}
			this.UpdateColor();
			return;
		case DecalType.Roughness:
			this.UpdateShape();
			this.materialProperties.SetFloat(this._Glossiness, this.smoothness);
			if (this.smoothnessTex != null)
			{
				this.materialProperties.SetTexture(this._GlossTex, this.smoothnessTex);
				return;
			}
			break;
		case DecalType.Normal:
			this.UpdateShape();
			this.UpdateNormal();
			break;
		default:
			return;
		}
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x00005AF0 File Offset: 0x00003CF0
	private void UpdateShape()
	{
		if (this.shapeTex != null)
		{
			this.materialProperties.SetTexture(this._MainTex, this.shapeTex);
		}
		this.materialProperties.SetFloat(this._Multiplier, this.shapeMultiplier * base.AlphaModifier);
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x00005B40 File Offset: 0x00003D40
	private void UpdateColor()
	{
		if (this.albedoTex != null)
		{
			this.materialProperties.SetTexture(this._MainTex, this.albedoTex);
		}
		Color color = this.albedoColor;
		color.a *= base.AlphaModifier;
		this.materialProperties.SetColor(this._Color, color);
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x00005B9C File Offset: 0x00003D9C
	private void UpdateGloss()
	{
		this.materialProperties.SetFloat(this._Glossiness, this.smoothness);
		GlossType glossType = this.GlossType;
		if (glossType == GlossType.Metallic)
		{
			if (this.metallicTex != null)
			{
				this.materialProperties.SetTexture(this._MetallicGlossMap, this.metallicTex);
			}
			else
			{
				this.materialProperties.SetTexture(this._MetallicGlossMap, Texture2D.whiteTexture);
			}
			this.materialProperties.SetFloat(this._Metallic, this.metallicity);
			return;
		}
		if (glossType != GlossType.Specular)
		{
			return;
		}
		if (this.specularTex != null)
		{
			this.materialProperties.SetTexture(this._SpecGlossMap, this.specularTex);
		}
		else
		{
			this.materialProperties.SetTexture(this._SpecGlossMap, Texture2D.whiteTexture);
		}
		this.materialProperties.SetColor(this._SpecColor, this.specularColor);
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x00005C78 File Offset: 0x00003E78
	private void UpdateNormal()
	{
		if (this.normalTex != null)
		{
			this.materialProperties.SetTexture(this._BumpMap, this.normalTex);
		}
		this.materialProperties.SetFloat(this._BumpScale, this.normalStrength);
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x00005CB8 File Offset: 0x00003EB8
	private void UpdateEmissive()
	{
		if (this.emissive)
		{
			if (this.emissionTex != null)
			{
				this.materialProperties.SetTexture(this._EmissionMap, this.emissionTex);
			}
			this.materialProperties.SetColor(this._EmissionColor, this.emissionColor * this.emissionIntensity);
		}
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00005D14 File Offset: 0x00003F14
	private void UpdateProjectionClipping()
	{
		float num = Mathf.Cos(0.017453292f * this.projectionLimit);
		this.materialProperties.SetFloat(this._NormalCutoff, num);
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00005D48 File Offset: 0x00003F48
	private void UpdateNormalFlip()
	{
		Transform transform = base.transform;
		Vector3 localScale = transform.localScale;
		if (transform.hasChanged)
		{
			bool flag = false;
			if (Mathf.Sign(localScale.x) == -1f)
			{
				flag = !flag;
			}
			if (Mathf.Sign(localScale.y) == -1f)
			{
				flag = !flag;
			}
			if (Mathf.Sign(localScale.z) == -1f)
			{
				flag = !flag;
			}
			if (this.flipNormals != flag)
			{
				this.flipNormals = flag;
				this.materialProperties.SetFloat(this._BumpFlip, (float)(this.flipNormals ? 1 : 0));
				base.UpdateMaterial();
			}
		}
	}

	// Token: 0x060000DB RID: 219 RVA: 0x00005DE4 File Offset: 0x00003FE4
	protected override void UpdateDeferredRendering()
	{
		if (this.buffers == null || this.buffers.Length != 3)
		{
			this.buffers = new bool[3];
		}
		switch (this.decalType)
		{
		case DecalType.Full:
			if (this.lightingModel == LightingModel.Unlit)
			{
				if (base.TransparencyType == TransparencyType.Blend)
				{
					this.renderMaterial = DynamicDecals.System.Mat_Decal_Unlit;
				}
				else
				{
					this.renderMaterial = DynamicDecals.System.Mat_Decal_UnlitCutout;
				}
				this.buffers[0] = true;
				this.buffers[1] = true;
				this.buffers[2] = false;
				this.deferredPass = 1;
			}
			else
			{
				if (this.GlossType == GlossType.Metallic)
				{
					if (base.TransparencyType == TransparencyType.Blend)
					{
						this.renderMaterial = DynamicDecals.System.Mat_Decal_Metallic;
					}
					else
					{
						this.renderMaterial = DynamicDecals.System.Mat_Decal_MetallicCutout;
					}
				}
				else if (base.TransparencyType == TransparencyType.Blend)
				{
					this.renderMaterial = DynamicDecals.System.Mat_Decal_Specular;
				}
				else
				{
					this.renderMaterial = DynamicDecals.System.Mat_Decal_SpecularCutout;
				}
				this.buffers[0] = true;
				this.buffers[1] = true;
				this.buffers[2] = true;
				this.deferredPass = 2;
			}
			break;
		case DecalType.Roughness:
			if (base.TransparencyType == TransparencyType.Blend)
			{
				this.renderMaterial = DynamicDecals.System.Mat_Decal_Roughness;
			}
			else
			{
				this.renderMaterial = DynamicDecals.System.Mat_Decal_RoughnessCutout;
			}
			this.buffers[0] = false;
			this.buffers[1] = true;
			this.buffers[2] = false;
			this.deferredPass = 0;
			break;
		case DecalType.Normal:
			if (base.TransparencyType == TransparencyType.Blend)
			{
				this.renderMaterial = DynamicDecals.System.Mat_Decal_Normal;
			}
			else
			{
				this.renderMaterial = DynamicDecals.System.Mat_Decal_NormalCutout;
			}
			this.buffers[0] = false;
			this.buffers[1] = false;
			this.buffers[2] = true;
			this.deferredPass = 0;
			break;
		}
		base.DeferredBuffers = this.buffers;
		base.UpdateDeferredRendering();
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00005FC0 File Offset: 0x000041C0
	protected override void UpdateForwardRendering(MeshRenderer Renderer)
	{
		if (Renderer.sharedMaterials.Length != 1)
		{
			Renderer.sharedMaterials = new Material[1];
		}
		if (this.lightingModel == LightingModel.Unlit)
		{
			if (this.transparencyType == TransparencyType.Blend)
			{
				Renderer.sharedMaterial = new Material(DynamicDecals.System.Mat_Decal_Unlit);
			}
			else
			{
				Renderer.sharedMaterial = new Material(DynamicDecals.System.Mat_Decal_UnlitCutout);
			}
		}
		else
		{
			GlossType glossType = this.glossType;
			if (glossType != GlossType.Metallic)
			{
				if (glossType == GlossType.Specular)
				{
					if (this.transparencyType == TransparencyType.Blend)
					{
						Renderer.sharedMaterial = new Material(DynamicDecals.System.Mat_Decal_Specular);
					}
					else
					{
						Renderer.sharedMaterial = new Material(DynamicDecals.System.Mat_Decal_SpecularCutout);
					}
				}
			}
			else if (this.transparencyType == TransparencyType.Blend)
			{
				Renderer.sharedMaterial = new Material(DynamicDecals.System.Mat_Decal_Metallic);
			}
			else
			{
				Renderer.sharedMaterial = new Material(DynamicDecals.System.Mat_Decal_MetallicCutout);
			}
		}
		base.UpdateForwardRendering(Renderer);
	}

	// Token: 0x1700004E RID: 78
	// (get) Token: 0x060000DD RID: 221 RVA: 0x000060A9 File Offset: 0x000042A9
	protected override bool RequiresRenderer
	{
		get
		{
			return this.decalType == DecalType.Full;
		}
	}

	// Token: 0x060000DE RID: 222 RVA: 0x000060B4 File Offset: 0x000042B4
	public void CopyAllProperties(Decal Target, bool IncludeTextures = true)
	{
		if (Target != null)
		{
			base.CopyBaseProperties(Target);
			this.ProjectionLimit = Target.ProjectionLimit;
			this.DecalType = Target.DecalType;
			this.LightModel = Target.LightModel;
			if (IncludeTextures)
			{
				this.ShapeMap = Target.ShapeMap;
			}
			this.ShapeMultiplier = Target.ShapeMultiplier;
			this.CopyAlbedoProperties(Target, IncludeTextures);
			this.CopyGlossProperties(Target, IncludeTextures);
			this.CopyNormalProperties(Target, IncludeTextures);
			this.CopyEmissiveProperties(Target, IncludeTextures);
			base.CopyMaskProperties(Target);
			return;
		}
		Debug.LogWarning("No Decal found to copy from");
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00006142 File Offset: 0x00004342
	public void CopyAlbedoProperties(Decal Target, bool IncludeTextures = true)
	{
		if (IncludeTextures)
		{
			this.AlbedoMap = Target.AlbedoMap;
		}
		this.AlbedoColor = Target.AlbedoColor;
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x00006160 File Offset: 0x00004360
	public void CopyGlossProperties(Decal Target, bool IncludeTextures = true)
	{
		this.Smoothness = Target.Smoothness;
		this.GlossType = Target.GlossType;
		if (IncludeTextures)
		{
			this.MetallicMap = Target.MetallicMap;
		}
		if (IncludeTextures)
		{
			this.MetallicMap = Target.MetallicMap;
		}
		this.Metallicity = Target.Metallicity;
		if (IncludeTextures)
		{
			this.SpecularMap = Target.SpecularMap;
		}
		this.SpecularColor = Target.SpecularColor;
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x000061CA File Offset: 0x000043CA
	public void CopyNormalProperties(Decal Target, bool IncludeTextures = true)
	{
		if (IncludeTextures)
		{
			this.NormalMap = Target.NormalMap;
		}
		this.NormalStrength = Target.NormalStrength;
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x000061E7 File Offset: 0x000043E7
	public void CopyEmissiveProperties(Decal Target, bool IncludeTextures = true)
	{
		this.Emissive = Target.Emissive;
		if (this.Emissive)
		{
			if (IncludeTextures)
			{
				this.EmissionMap = Target.EmissionMap;
			}
			this.EmissionColor = Target.EmissionColor;
			this.EmissionIntensity = Target.EmissionIntensity;
		}
	}

	// Token: 0x0400008A RID: 138
	[SerializeField]
	private DecalType decalType;

	// Token: 0x0400008B RID: 139
	[SerializeField]
	private LightingModel lightingModel = LightingModel.PBR;

	// Token: 0x0400008C RID: 140
	[SerializeField]
	private GlossType glossType;

	// Token: 0x0400008D RID: 141
	[SerializeField]
	private Texture2D shapeTex;

	// Token: 0x0400008E RID: 142
	[SerializeField]
	private float shapeMultiplier = 1f;

	// Token: 0x0400008F RID: 143
	[SerializeField]
	private Texture2D albedoTex;

	// Token: 0x04000090 RID: 144
	[SerializeField]
	private Color albedoColor = Color.grey;

	// Token: 0x04000091 RID: 145
	[SerializeField]
	private Texture2D smoothnessTex;

	// Token: 0x04000092 RID: 146
	[SerializeField]
	private float smoothness = 0.2f;

	// Token: 0x04000093 RID: 147
	[SerializeField]
	private Texture2D specularTex;

	// Token: 0x04000094 RID: 148
	[SerializeField]
	private Color specularColor = Color.white;

	// Token: 0x04000095 RID: 149
	[SerializeField]
	private Texture2D metallicTex;

	// Token: 0x04000096 RID: 150
	[SerializeField]
	private float metallicity = 0.5f;

	// Token: 0x04000097 RID: 151
	[SerializeField]
	private Texture2D normalTex;

	// Token: 0x04000098 RID: 152
	[SerializeField]
	private float normalStrength = 1f;

	// Token: 0x04000099 RID: 153
	[SerializeField]
	private bool emissive;

	// Token: 0x0400009A RID: 154
	[SerializeField]
	private Texture2D emissionTex;

	// Token: 0x0400009B RID: 155
	[SerializeField]
	private Color emissionColor = Color.white;

	// Token: 0x0400009C RID: 156
	[SerializeField]
	private float emissionIntensity = 1f;

	// Token: 0x0400009D RID: 157
	[SerializeField]
	private float projectionLimit = 80f;

	// Token: 0x0400009E RID: 158
	private Material renderMaterial;

	// Token: 0x0400009F RID: 159
	private int deferredPass;

	// Token: 0x040000A0 RID: 160
	private bool[] buffers;

	// Token: 0x040000A1 RID: 161
	private int _Glossiness;

	// Token: 0x040000A2 RID: 162
	private int _GlossTex;

	// Token: 0x040000A3 RID: 163
	private int _MainTex;

	// Token: 0x040000A4 RID: 164
	private int _Multiplier;

	// Token: 0x040000A5 RID: 165
	private int _Color;

	// Token: 0x040000A6 RID: 166
	private int _MetallicGlossMap;

	// Token: 0x040000A7 RID: 167
	private int _Metallic;

	// Token: 0x040000A8 RID: 168
	private int _SpecGlossMap;

	// Token: 0x040000A9 RID: 169
	private int _SpecColor;

	// Token: 0x040000AA RID: 170
	private int _BumpMap;

	// Token: 0x040000AB RID: 171
	private int _BumpScale;

	// Token: 0x040000AC RID: 172
	private int _EmissionMap;

	// Token: 0x040000AD RID: 173
	private int _EmissionColor;

	// Token: 0x040000AE RID: 174
	private int _NormalCutoff;

	// Token: 0x040000AF RID: 175
	private int _BumpFlip;

	// Token: 0x040000B0 RID: 176
	private bool flipNormals;
}
