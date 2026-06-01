using System;
using UnityEngine;

// Token: 0x02000016 RID: 22
[ExecuteInEditMode]
public class Eraser : Projection
{
	// Token: 0x1700004F RID: 79
	// (get) Token: 0x060000E4 RID: 228 RVA: 0x000062A1 File Offset: 0x000044A1
	// (set) Token: 0x060000E5 RID: 229 RVA: 0x000062A9 File Offset: 0x000044A9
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

	// Token: 0x17000050 RID: 80
	// (get) Token: 0x060000E6 RID: 230 RVA: 0x000062B8 File Offset: 0x000044B8
	// (set) Token: 0x060000E7 RID: 231 RVA: 0x000062C0 File Offset: 0x000044C0
	public float AlphaMultiplier
	{
		get
		{
			return this.multiplier;
		}
		set
		{
			this.multiplier = Mathf.Clamp01(value);
			base.UpdateMaterial();
		}
	}

	// Token: 0x17000051 RID: 81
	// (get) Token: 0x060000E8 RID: 232 RVA: 0x000062D4 File Offset: 0x000044D4
	// (set) Token: 0x060000E9 RID: 233 RVA: 0x000062DC File Offset: 0x000044DC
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

	// Token: 0x17000052 RID: 82
	// (get) Token: 0x060000EA RID: 234 RVA: 0x000062FA File Offset: 0x000044FA
	public override Material RenderMaterial
	{
		get
		{
			return this.renderMaterial;
		}
	}

	// Token: 0x17000053 RID: 83
	// (get) Token: 0x060000EB RID: 235 RVA: 0x00006302 File Offset: 0x00004502
	public override int DeferredPass
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x17000054 RID: 84
	// (get) Token: 0x060000EC RID: 236 RVA: 0x00006305 File Offset: 0x00004505
	public override bool DeferredPrePass
	{
		get
		{
			return this.transparencyType == TransparencyType.Blend;
		}
	}

	// Token: 0x060000ED RID: 237 RVA: 0x00006313 File Offset: 0x00004513
	protected override void GrabIds()
	{
		base.GrabIds();
		this._MainTex = Shader.PropertyToID("_MainTex");
		this._Multiplier = Shader.PropertyToID("_Multiplier");
		this._NormalCutoff = Shader.PropertyToID("_NormalCutoff");
	}

	// Token: 0x060000EE RID: 238 RVA: 0x0000634B File Offset: 0x0000454B
	protected override void UpdateMaterialProperties()
	{
		base.UpdateMaterialProperties();
		this.UpdateShape();
		this.UpdateProjectionClipping();
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00006360 File Offset: 0x00004560
	private void UpdateShape()
	{
		if (this.mainTex != null)
		{
			this.materialProperties.SetTexture(this._MainTex, this.mainTex);
		}
		this.materialProperties.SetFloat(this._Multiplier, this.multiplier * base.AlphaModifier);
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x000063B0 File Offset: 0x000045B0
	private void UpdateProjectionClipping()
	{
		float num = Mathf.Cos(0.017453292f * this.projectionLimit);
		this.materialProperties.SetFloat(this._NormalCutoff, num);
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x000063E4 File Offset: 0x000045E4
	protected override void UpdateDeferredRendering()
	{
		if (this.transparencyType == TransparencyType.Blend)
		{
			this.renderMaterial = DynamicDecals.System.Mat_Eraser;
		}
		else
		{
			this.renderMaterial = DynamicDecals.System.Mat_EraserCutout;
		}
		if (this.buffers == null || this.buffers.Length != 3)
		{
			this.buffers = new bool[3];
			this.buffers[0] = true;
			this.buffers[1] = true;
			this.buffers[2] = true;
		}
		base.DeferredBuffers = this.buffers;
		base.UpdateDeferredRendering();
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00006468 File Offset: 0x00004668
	protected override void UpdateForwardRendering(MeshRenderer Renderer)
	{
		Material[] array = new Material[2];
		if (this.transparencyType == TransparencyType.Blend)
		{
			array[0] = new Material(DynamicDecals.System.Mat_Eraser);
		}
		else
		{
			array[0] = new Material(DynamicDecals.System.Mat_EraserCutout);
		}
		array[1] = new Material(DynamicDecals.System.Mat_EraserGrab);
		Renderer.sharedMaterials = array;
		base.UpdateForwardRendering(Renderer);
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x000064CC File Offset: 0x000046CC
	public void CopyAllProperties(Eraser Target)
	{
		if (Target != null)
		{
			base.CopyBaseProperties(Target);
			this.ProjectionLimit = Target.ProjectionLimit;
			this.mainTex = Target.mainTex;
			this.multiplier = Target.multiplier;
			base.CopyMaskProperties(Target);
			return;
		}
		Debug.LogWarning("No Eraser found to copy from");
	}

	// Token: 0x040000B8 RID: 184
	[SerializeField]
	private Texture2D mainTex;

	// Token: 0x040000B9 RID: 185
	[SerializeField]
	private float multiplier = 1f;

	// Token: 0x040000BA RID: 186
	[SerializeField]
	private float projectionLimit = 80f;

	// Token: 0x040000BB RID: 187
	private Material renderMaterial;

	// Token: 0x040000BC RID: 188
	private int deferredPass;

	// Token: 0x040000BD RID: 189
	private bool[] buffers;

	// Token: 0x040000BE RID: 190
	private int _MainTex;

	// Token: 0x040000BF RID: 191
	private int _Multiplier;

	// Token: 0x040000C0 RID: 192
	private int _NormalCutoff;
}
