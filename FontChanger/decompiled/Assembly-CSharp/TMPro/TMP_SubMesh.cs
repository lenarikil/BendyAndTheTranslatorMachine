using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x020002AD RID: 685
	[ExecuteInEditMode]
	[RequireComponent(typeof(MeshRenderer))]
	[RequireComponent(typeof(MeshFilter))]
	public class TMP_SubMesh : MonoBehaviour
	{
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06001D5B RID: 7515 RVA: 0x000A4A6C File Offset: 0x000A2C6C
		// (set) Token: 0x06001D5C RID: 7516 RVA: 0x000A4A74 File Offset: 0x000A2C74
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

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06001D5D RID: 7517 RVA: 0x000A4A7D File Offset: 0x000A2C7D
		// (set) Token: 0x06001D5E RID: 7518 RVA: 0x000A4A85 File Offset: 0x000A2C85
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

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06001D5F RID: 7519 RVA: 0x000A4A8E File Offset: 0x000A2C8E
		// (set) Token: 0x06001D60 RID: 7520 RVA: 0x000A4A9C File Offset: 0x000A2C9C
		public Material material
		{
			get
			{
				return this.GetMaterial(this.m_sharedMaterial);
			}
			set
			{
				if (this.m_sharedMaterial.GetInstanceID() == value.GetInstanceID())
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

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06001D61 RID: 7521 RVA: 0x000A4AE5 File Offset: 0x000A2CE5
		// (set) Token: 0x06001D62 RID: 7522 RVA: 0x000A4AED File Offset: 0x000A2CED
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

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06001D63 RID: 7523 RVA: 0x000A4AF6 File Offset: 0x000A2CF6
		// (set) Token: 0x06001D64 RID: 7524 RVA: 0x000A4B00 File Offset: 0x000A2D00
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
				if (this.m_fallbackMaterial != null && this.m_fallbackMaterial != value)
				{
					TMP_MaterialManager.ReleaseFallbackMaterial(this.m_fallbackMaterial);
				}
				this.m_fallbackMaterial = value;
				TMP_MaterialManager.AddFallbackMaterialReference(this.m_fallbackMaterial);
				this.SetSharedMaterial(this.m_fallbackMaterial);
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06001D65 RID: 7525 RVA: 0x000A4B61 File Offset: 0x000A2D61
		// (set) Token: 0x06001D66 RID: 7526 RVA: 0x000A4B69 File Offset: 0x000A2D69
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

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06001D67 RID: 7527 RVA: 0x000A4B72 File Offset: 0x000A2D72
		// (set) Token: 0x06001D68 RID: 7528 RVA: 0x000A4B7A File Offset: 0x000A2D7A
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

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06001D69 RID: 7529 RVA: 0x000A4B83 File Offset: 0x000A2D83
		// (set) Token: 0x06001D6A RID: 7530 RVA: 0x000A4B8B File Offset: 0x000A2D8B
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

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06001D6B RID: 7531 RVA: 0x000A4B94 File Offset: 0x000A2D94
		public Renderer renderer
		{
			get
			{
				if (this.m_renderer == null)
				{
					this.m_renderer = base.GetComponent<Renderer>();
				}
				return this.m_renderer;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06001D6C RID: 7532 RVA: 0x000A4BB6 File Offset: 0x000A2DB6
		public MeshFilter meshFilter
		{
			get
			{
				if (this.m_meshFilter == null)
				{
					this.m_meshFilter = base.GetComponent<MeshFilter>();
				}
				return this.m_meshFilter;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06001D6D RID: 7533 RVA: 0x000A4BD8 File Offset: 0x000A2DD8
		// (set) Token: 0x06001D6E RID: 7534 RVA: 0x000A4C17 File Offset: 0x000A2E17
		public Mesh mesh
		{
			get
			{
				if (this.m_mesh == null)
				{
					this.m_mesh = new Mesh();
					this.m_mesh.hideFlags = HideFlags.HideAndDontSave;
					this.meshFilter.mesh = this.m_mesh;
				}
				return this.m_mesh;
			}
			set
			{
				this.m_mesh = value;
			}
		}

		// Token: 0x06001D6F RID: 7535 RVA: 0x000A4C20 File Offset: 0x000A2E20
		private void OnEnable()
		{
			if (!this.m_isRegisteredForEvents)
			{
				this.m_isRegisteredForEvents = true;
			}
			this.meshFilter.sharedMesh = this.mesh;
			if (this.m_sharedMaterial != null)
			{
				this.m_sharedMaterial.SetVector(ShaderUtilities.ID_ClipRect, new Vector4(-10000f, -10000f, 10000f, 10000f));
			}
		}

		// Token: 0x06001D70 RID: 7536 RVA: 0x000A4C84 File Offset: 0x000A2E84
		private void OnDisable()
		{
			this.m_meshFilter.sharedMesh = null;
			if (this.m_fallbackMaterial != null)
			{
				TMP_MaterialManager.ReleaseFallbackMaterial(this.m_fallbackMaterial);
				this.m_fallbackMaterial = null;
			}
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x000A4CB4 File Offset: 0x000A2EB4
		private void OnDestroy()
		{
			if (this.m_mesh != null)
			{
				Object.DestroyImmediate(this.m_mesh);
			}
			if (this.m_fallbackMaterial != null)
			{
				TMP_MaterialManager.ReleaseFallbackMaterial(this.m_fallbackMaterial);
				this.m_fallbackMaterial = null;
			}
			this.m_isRegisteredForEvents = false;
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x000A4D04 File Offset: 0x000A2F04
		public static TMP_SubMesh AddSubTextObject(TextMeshPro textComponent, MaterialReference materialReference)
		{
			GameObject gameObject = new GameObject("TMP SubMesh [" + materialReference.material.name + "]");
			TMP_SubMesh tmp_SubMesh = gameObject.AddComponent<TMP_SubMesh>();
			gameObject.transform.SetParent(textComponent.transform, false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			gameObject.layer = textComponent.gameObject.layer;
			tmp_SubMesh.m_meshFilter = gameObject.GetComponent<MeshFilter>();
			tmp_SubMesh.m_TextComponent = textComponent;
			tmp_SubMesh.m_fontAsset = materialReference.fontAsset;
			tmp_SubMesh.m_spriteAsset = materialReference.spriteAsset;
			tmp_SubMesh.m_isDefaultMaterial = materialReference.isDefaultMaterial;
			tmp_SubMesh.SetSharedMaterial(materialReference.material);
			tmp_SubMesh.renderer.sortingLayerID = textComponent.renderer.sortingLayerID;
			tmp_SubMesh.renderer.sortingOrder = textComponent.renderer.sortingOrder;
			return tmp_SubMesh;
		}

		// Token: 0x06001D73 RID: 7539 RVA: 0x000A4DF9 File Offset: 0x000A2FF9
		public void DestroySelf()
		{
			Object.Destroy(base.gameObject, 1f);
		}

		// Token: 0x06001D74 RID: 7540 RVA: 0x000A4E0C File Offset: 0x000A300C
		private Material GetMaterial(Material mat)
		{
			if (this.m_renderer == null)
			{
				this.m_renderer = base.GetComponent<Renderer>();
			}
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

		// Token: 0x06001D75 RID: 7541 RVA: 0x000A4E8B File Offset: 0x000A308B
		private Material CreateMaterialInstance(Material source)
		{
			Material material = new Material(source);
			material.shaderKeywords = source.shaderKeywords;
			material.name += " (Instance)";
			return material;
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x000A4EB5 File Offset: 0x000A30B5
		private Material GetSharedMaterial()
		{
			if (this.m_renderer == null)
			{
				this.m_renderer = base.GetComponent<Renderer>();
			}
			return this.m_renderer.sharedMaterial;
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x000A4EDC File Offset: 0x000A30DC
		private void SetSharedMaterial(Material mat)
		{
			this.m_sharedMaterial = mat;
			this.m_padding = this.GetPaddingForMaterial();
			this.SetMaterialDirty();
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x000A4EF7 File Offset: 0x000A30F7
		public float GetPaddingForMaterial()
		{
			return ShaderUtilities.GetPadding(this.m_sharedMaterial, this.m_TextComponent.extraPadding, this.m_TextComponent.isUsingBold);
		}

		// Token: 0x06001D79 RID: 7545 RVA: 0x000A4F1A File Offset: 0x000A311A
		public void UpdateMeshPadding(bool isExtraPadding, bool isUsingBold)
		{
			this.m_padding = ShaderUtilities.GetPadding(this.m_sharedMaterial, isExtraPadding, isUsingBold);
		}

		// Token: 0x06001D7A RID: 7546 RVA: 0x000A4F2F File Offset: 0x000A312F
		public void SetVerticesDirty()
		{
			if (!base.enabled)
			{
				return;
			}
			if (this.m_TextComponent != null)
			{
				this.m_TextComponent.havePropertiesChanged = true;
				this.m_TextComponent.SetVerticesDirty();
			}
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x000A4F5F File Offset: 0x000A315F
		public void SetMaterialDirty()
		{
			this.UpdateMaterial();
		}

		// Token: 0x06001D7C RID: 7548 RVA: 0x000A4F67 File Offset: 0x000A3167
		protected void UpdateMaterial()
		{
			if (this.m_renderer == null)
			{
				this.m_renderer = this.renderer;
			}
			this.m_renderer.sharedMaterial = this.m_sharedMaterial;
		}

		// Token: 0x04001903 RID: 6403
		[SerializeField]
		private TMP_FontAsset m_fontAsset;

		// Token: 0x04001904 RID: 6404
		[SerializeField]
		private TMP_SpriteAsset m_spriteAsset;

		// Token: 0x04001905 RID: 6405
		[SerializeField]
		private Material m_material;

		// Token: 0x04001906 RID: 6406
		[SerializeField]
		private Material m_sharedMaterial;

		// Token: 0x04001907 RID: 6407
		private Material m_fallbackMaterial;

		// Token: 0x04001908 RID: 6408
		private Material m_fallbackSourceMaterial;

		// Token: 0x04001909 RID: 6409
		[SerializeField]
		private bool m_isDefaultMaterial;

		// Token: 0x0400190A RID: 6410
		[SerializeField]
		private float m_padding;

		// Token: 0x0400190B RID: 6411
		[SerializeField]
		private Renderer m_renderer;

		// Token: 0x0400190C RID: 6412
		[SerializeField]
		private MeshFilter m_meshFilter;

		// Token: 0x0400190D RID: 6413
		private Mesh m_mesh;

		// Token: 0x0400190E RID: 6414
		[SerializeField]
		private TextMeshPro m_TextComponent;

		// Token: 0x0400190F RID: 6415
		[NonSerialized]
		private bool m_isRegisteredForEvents;
	}
}
