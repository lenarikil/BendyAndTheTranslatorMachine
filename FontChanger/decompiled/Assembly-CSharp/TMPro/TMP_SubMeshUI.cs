using System;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x020002AE RID: 686
	[ExecuteInEditMode]
	[RequireComponent(typeof(CanvasRenderer))]
	public class TMP_SubMeshUI : MaskableGraphic, ITextElement, IClippable, IMaskable, IMaterialModifier
	{
		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06001D7E RID: 7550 RVA: 0x000A4F9C File Offset: 0x000A319C
		// (set) Token: 0x06001D7F RID: 7551 RVA: 0x000A4FA4 File Offset: 0x000A31A4
		public TMP_FontAsset fontAsset
		{
			get
			{
				return this.m_fontAsset;
			}
			set
			{
				this.m_fontAsset = value;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06001D80 RID: 7552 RVA: 0x000A4FAD File Offset: 0x000A31AD
		// (set) Token: 0x06001D81 RID: 7553 RVA: 0x000A4FB5 File Offset: 0x000A31B5
		public TMP_SpriteAsset spriteAsset
		{
			get
			{
				return this.m_spriteAsset;
			}
			set
			{
				this.m_spriteAsset = value;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06001D82 RID: 7554 RVA: 0x000A4FBE File Offset: 0x000A31BE
		public override Texture mainTexture
		{
			get
			{
				if (this.sharedMaterial != null)
				{
					return this.sharedMaterial.mainTexture;
				}
				return null;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06001D83 RID: 7555 RVA: 0x000A4FDB File Offset: 0x000A31DB
		// (set) Token: 0x06001D84 RID: 7556 RVA: 0x000A4FEC File Offset: 0x000A31EC
		public override Material material
		{
			get
			{
				return this.GetMaterial(this.m_sharedMaterial);
			}
			set
			{
				if (this.m_sharedMaterial != null && this.m_sharedMaterial.GetInstanceID() == value.GetInstanceID())
				{
					return;
				}
				this.m_material = value;
				this.m_sharedMaterial = value;
				this.m_padding = this.GetPaddingForMaterial();
				this.SetVerticesDirty();
				this.SetMaterialDirty();
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06001D85 RID: 7557 RVA: 0x000A5043 File Offset: 0x000A3243
		// (set) Token: 0x06001D86 RID: 7558 RVA: 0x000A504B File Offset: 0x000A324B
		public Material sharedMaterial
		{
			get
			{
				return this.m_sharedMaterial;
			}
			set
			{
				this.SetSharedMaterial(value);
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06001D87 RID: 7559 RVA: 0x000A5054 File Offset: 0x000A3254
		// (set) Token: 0x06001D88 RID: 7560 RVA: 0x000A505C File Offset: 0x000A325C
		public Material fallbackMaterial
		{
			get
			{
				return this.m_fallbackMaterial;
			}
			set
			{
				if (this.m_fallbackMaterial == value)
				{
					return;
				}
				if (this.m_fallbackMaterial && this.m_fallbackMaterial != value)
				{
					TMP_MaterialManager.ReleaseFallbackMaterial(this.m_fallbackMaterial);
				}
				this.m_fallbackMaterial = value;
				TMP_MaterialManager.AddFallbackMaterialReference(this.m_fallbackMaterial);
				this.SetSharedMaterial(this.m_fallbackMaterial);
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06001D89 RID: 7561 RVA: 0x000A50BC File Offset: 0x000A32BC
		// (set) Token: 0x06001D8A RID: 7562 RVA: 0x000A50C4 File Offset: 0x000A32C4
		public Material fallbackSourceMaterial
		{
			get
			{
				return this.m_fallbackSourceMaterial;
			}
			set
			{
				this.m_fallbackSourceMaterial = value;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06001D8B RID: 7563 RVA: 0x000A50CD File Offset: 0x000A32CD
		public override Material materialForRendering
		{
			get
			{
				if (this.m_sharedMaterial == null)
				{
					return null;
				}
				return this.GetModifiedMaterial(this.m_sharedMaterial);
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06001D8C RID: 7564 RVA: 0x000A50EB File Offset: 0x000A32EB
		// (set) Token: 0x06001D8D RID: 7565 RVA: 0x000A50F3 File Offset: 0x000A32F3
		public bool isDefaultMaterial
		{
			get
			{
				return this.m_isDefaultMaterial;
			}
			set
			{
				this.m_isDefaultMaterial = value;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06001D8E RID: 7566 RVA: 0x000A50FC File Offset: 0x000A32FC
		// (set) Token: 0x06001D8F RID: 7567 RVA: 0x000A5104 File Offset: 0x000A3304
		public float padding
		{
			get
			{
				return this.m_padding;
			}
			set
			{
				this.m_padding = value;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06001D90 RID: 7568 RVA: 0x000A510D File Offset: 0x000A330D
		public new CanvasRenderer canvasRenderer
		{
			get
			{
				if (this.m_canvasRenderer == null)
				{
					this.m_canvasRenderer = base.GetComponent<CanvasRenderer>();
				}
				if (this.m_canvasRenderer == null)
				{
					base.gameObject.AddComponent<CanvasRenderer>();
				}
				return this.m_canvasRenderer;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06001D91 RID: 7569 RVA: 0x000A5149 File Offset: 0x000A3349
		// (set) Token: 0x06001D92 RID: 7570 RVA: 0x000A5177 File Offset: 0x000A3377
		public Mesh mesh
		{
			get
			{
				if (this.m_mesh == null)
				{
					this.m_mesh = new Mesh();
					this.m_mesh.hideFlags = HideFlags.HideAndDontSave;
				}
				return this.m_mesh;
			}
			set
			{
				this.m_mesh = value;
			}
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x000A5180 File Offset: 0x000A3380
		public static TMP_SubMeshUI AddSubTextObject(TextMeshProUGUI textComponent, MaterialReference materialReference)
		{
			GameObject gameObject = new GameObject("TMP UI SubObject [" + materialReference.material.name + "]");
			gameObject.transform.SetParent(textComponent.transform, false);
			gameObject.layer = textComponent.gameObject.layer;
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.sizeDelta = Vector2.zero;
			rectTransform.pivot = textComponent.rectTransform.pivot;
			TMP_SubMeshUI tmp_SubMeshUI = gameObject.AddComponent<TMP_SubMeshUI>();
			tmp_SubMeshUI.m_canvasRenderer = tmp_SubMeshUI.canvasRenderer;
			tmp_SubMeshUI.m_TextComponent = textComponent;
			tmp_SubMeshUI.m_materialReferenceIndex = materialReference.index;
			tmp_SubMeshUI.m_fontAsset = materialReference.fontAsset;
			tmp_SubMeshUI.m_spriteAsset = materialReference.spriteAsset;
			tmp_SubMeshUI.m_isDefaultMaterial = materialReference.isDefaultMaterial;
			tmp_SubMeshUI.SetSharedMaterial(materialReference.material);
			return tmp_SubMeshUI;
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x000A525A File Offset: 0x000A345A
		protected override void OnEnable()
		{
			if (!this.m_isRegisteredForEvents)
			{
				this.m_isRegisteredForEvents = true;
			}
			this.m_ShouldRecalculateStencil = true;
			this.RecalculateClipping();
			this.RecalculateMasking();
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x000A5280 File Offset: 0x000A3480
		protected override void OnDisable()
		{
			TMP_UpdateRegistry.UnRegisterCanvasElementForRebuild(this);
			if (this.m_MaskMaterial != null)
			{
				TMP_MaterialManager.ReleaseStencilMaterial(this.m_MaskMaterial);
				this.m_MaskMaterial = null;
			}
			if (this.m_fallbackMaterial != null)
			{
				TMP_MaterialManager.ReleaseFallbackMaterial(this.m_fallbackMaterial);
				this.m_fallbackMaterial = null;
			}
			base.OnDisable();
		}

		// Token: 0x06001D96 RID: 7574 RVA: 0x000A52DC File Offset: 0x000A34DC
		protected override void OnDestroy()
		{
			if (this.m_mesh != null)
			{
				Object.DestroyImmediate(this.m_mesh);
			}
			if (this.m_MaskMaterial != null)
			{
				TMP_MaterialManager.ReleaseStencilMaterial(this.m_MaskMaterial);
			}
			if (this.m_fallbackMaterial != null)
			{
				TMP_MaterialManager.ReleaseFallbackMaterial(this.m_fallbackMaterial);
				this.m_fallbackMaterial = null;
			}
			this.m_isRegisteredForEvents = false;
			this.RecalculateClipping();
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x000A5348 File Offset: 0x000A3548
		protected override void OnTransformParentChanged()
		{
			if (!this.IsActive())
			{
				return;
			}
			this.m_ShouldRecalculateStencil = true;
			this.RecalculateClipping();
			this.RecalculateMasking();
		}

		// Token: 0x06001D98 RID: 7576 RVA: 0x000A5368 File Offset: 0x000A3568
		public override Material GetModifiedMaterial(Material baseMaterial)
		{
			Material material = baseMaterial;
			if (this.m_ShouldRecalculateStencil)
			{
				this.m_StencilValue = TMP_MaterialManager.GetStencilID(base.gameObject);
				this.m_ShouldRecalculateStencil = false;
			}
			if (this.m_StencilValue > 0)
			{
				material = TMP_MaterialManager.GetStencilMaterial(baseMaterial, this.m_StencilValue);
				if (this.m_MaskMaterial != null)
				{
					TMP_MaterialManager.ReleaseStencilMaterial(this.m_MaskMaterial);
				}
				this.m_MaskMaterial = material;
			}
			return material;
		}

		// Token: 0x06001D99 RID: 7577 RVA: 0x000A53CE File Offset: 0x000A35CE
		public float GetPaddingForMaterial()
		{
			return ShaderUtilities.GetPadding(this.m_sharedMaterial, this.m_TextComponent.extraPadding, this.m_TextComponent.isUsingBold);
		}

		// Token: 0x06001D9A RID: 7578 RVA: 0x000A53F1 File Offset: 0x000A35F1
		public float GetPaddingForMaterial(Material mat)
		{
			return ShaderUtilities.GetPadding(mat, this.m_TextComponent.extraPadding, this.m_TextComponent.isUsingBold);
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x000A540F File Offset: 0x000A360F
		public void UpdateMeshPadding(bool isExtraPadding, bool isUsingBold)
		{
			this.m_padding = ShaderUtilities.GetPadding(this.m_sharedMaterial, isExtraPadding, isUsingBold);
		}

		// Token: 0x06001D9C RID: 7580 RVA: 0x000A5424 File Offset: 0x000A3624
		public override void SetAllDirty()
		{
		}

		// Token: 0x06001D9D RID: 7581 RVA: 0x000A5426 File Offset: 0x000A3626
		public override void SetVerticesDirty()
		{
			if (!this.IsActive())
			{
				return;
			}
			if (this.m_TextComponent != null)
			{
				this.m_TextComponent.havePropertiesChanged = true;
				this.m_TextComponent.SetVerticesDirty();
			}
		}

		// Token: 0x06001D9E RID: 7582 RVA: 0x000A5456 File Offset: 0x000A3656
		public override void SetLayoutDirty()
		{
		}

		// Token: 0x06001D9F RID: 7583 RVA: 0x000A5458 File Offset: 0x000A3658
		public override void SetMaterialDirty()
		{
			this.m_materialDirty = true;
			this.UpdateMaterial();
		}

		// Token: 0x06001DA0 RID: 7584 RVA: 0x000A5467 File Offset: 0x000A3667
		public void SetPivotDirty()
		{
			if (!this.IsActive())
			{
				return;
			}
			base.rectTransform.pivot = this.m_TextComponent.rectTransform.pivot;
		}

		// Token: 0x06001DA1 RID: 7585 RVA: 0x000A548D File Offset: 0x000A368D
		protected override void UpdateGeometry()
		{
		}

		// Token: 0x06001DA2 RID: 7586 RVA: 0x000A548F File Offset: 0x000A368F
		public override void Rebuild(CanvasUpdate update)
		{
			if (update == CanvasUpdate.PreRender)
			{
				if (!this.m_materialDirty)
				{
					return;
				}
				this.UpdateMaterial();
				this.m_materialDirty = false;
			}
		}

		// Token: 0x06001DA3 RID: 7587 RVA: 0x000A54AB File Offset: 0x000A36AB
		public void RefreshMaterial()
		{
			this.UpdateMaterial();
		}

		// Token: 0x06001DA4 RID: 7588 RVA: 0x000A54B4 File Offset: 0x000A36B4
		protected override void UpdateMaterial()
		{
			if (this.m_canvasRenderer == null)
			{
				this.m_canvasRenderer = this.canvasRenderer;
			}
			this.m_canvasRenderer.materialCount = 1;
			this.m_canvasRenderer.SetMaterial(this.materialForRendering, 0);
			this.m_canvasRenderer.SetTexture(this.mainTexture);
		}

		// Token: 0x06001DA5 RID: 7589 RVA: 0x000A550A File Offset: 0x000A370A
		public override void RecalculateClipping()
		{
			base.RecalculateClipping();
		}

		// Token: 0x06001DA6 RID: 7590 RVA: 0x000A5512 File Offset: 0x000A3712
		public override void RecalculateMasking()
		{
			this.m_ShouldRecalculateStencil = true;
			this.SetMaterialDirty();
		}

		// Token: 0x06001DA7 RID: 7591 RVA: 0x000A5521 File Offset: 0x000A3721
		private Material GetMaterial()
		{
			return this.m_sharedMaterial;
		}

		// Token: 0x06001DA8 RID: 7592 RVA: 0x000A552C File Offset: 0x000A372C
		private Material GetMaterial(Material mat)
		{
			if (this.m_material == null || this.m_material.GetInstanceID() != mat.GetInstanceID())
			{
				this.m_material = this.CreateMaterialInstance(mat);
			}
			this.m_sharedMaterial = this.m_material;
			this.m_padding = this.GetPaddingForMaterial();
			this.SetVerticesDirty();
			this.SetMaterialDirty();
			return this.m_sharedMaterial;
		}

		// Token: 0x06001DA9 RID: 7593 RVA: 0x000A5591 File Offset: 0x000A3791
		private Material CreateMaterialInstance(Material source)
		{
			Material material = new Material(source);
			material.shaderKeywords = source.shaderKeywords;
			material.name += " (Instance)";
			return material;
		}

		// Token: 0x06001DAA RID: 7594 RVA: 0x000A55BB File Offset: 0x000A37BB
		private Material GetSharedMaterial()
		{
			if (this.m_canvasRenderer == null)
			{
				this.m_canvasRenderer = base.GetComponent<CanvasRenderer>();
			}
			return this.m_canvasRenderer.GetMaterial();
		}

		// Token: 0x06001DAB RID: 7595 RVA: 0x000A55E2 File Offset: 0x000A37E2
		private void SetSharedMaterial(Material mat)
		{
			this.m_sharedMaterial = mat;
			this.m_Material = this.m_sharedMaterial;
			this.m_padding = this.GetPaddingForMaterial();
			this.SetMaterialDirty();
		}

		// Token: 0x06001DAD RID: 7597 RVA: 0x000A5611 File Offset: 0x000A3811
		int ITextElement.GetInstanceID()
		{
			return base.GetInstanceID();
		}

		// Token: 0x04001910 RID: 6416
		[SerializeField]
		private TMP_FontAsset m_fontAsset;

		// Token: 0x04001911 RID: 6417
		[SerializeField]
		private TMP_SpriteAsset m_spriteAsset;

		// Token: 0x04001912 RID: 6418
		[SerializeField]
		private Material m_material;

		// Token: 0x04001913 RID: 6419
		[SerializeField]
		private Material m_sharedMaterial;

		// Token: 0x04001914 RID: 6420
		private Material m_fallbackMaterial;

		// Token: 0x04001915 RID: 6421
		private Material m_fallbackSourceMaterial;

		// Token: 0x04001916 RID: 6422
		[SerializeField]
		private bool m_isDefaultMaterial;

		// Token: 0x04001917 RID: 6423
		[SerializeField]
		private float m_padding;

		// Token: 0x04001918 RID: 6424
		[SerializeField]
		private CanvasRenderer m_canvasRenderer;

		// Token: 0x04001919 RID: 6425
		private Mesh m_mesh;

		// Token: 0x0400191A RID: 6426
		[SerializeField]
		private TextMeshProUGUI m_TextComponent;

		// Token: 0x0400191B RID: 6427
		[NonSerialized]
		private bool m_isRegisteredForEvents;

		// Token: 0x0400191C RID: 6428
		private bool m_materialDirty;

		// Token: 0x0400191D RID: 6429
		[SerializeField]
		private int m_materialReferenceIndex;
	}
}
