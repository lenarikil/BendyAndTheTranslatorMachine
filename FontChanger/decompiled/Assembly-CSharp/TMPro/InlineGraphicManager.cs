using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000274 RID: 628
	[ExecuteInEditMode]
	public class InlineGraphicManager : MonoBehaviour
	{
		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06001AE1 RID: 6881 RVA: 0x00089CAD File Offset: 0x00087EAD
		// (set) Token: 0x06001AE2 RID: 6882 RVA: 0x00089CB5 File Offset: 0x00087EB5
		public TMP_SpriteAsset spriteAsset
		{
			get
			{
				return this.m_spriteAsset;
			}
			set
			{
				this.LoadSpriteAsset(value);
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06001AE3 RID: 6883 RVA: 0x00089CBE File Offset: 0x00087EBE
		// (set) Token: 0x06001AE4 RID: 6884 RVA: 0x00089CC6 File Offset: 0x00087EC6
		public InlineGraphic inlineGraphic
		{
			get
			{
				return this.m_inlineGraphic;
			}
			set
			{
				if (this.m_inlineGraphic != value)
				{
					this.m_inlineGraphic = value;
				}
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06001AE5 RID: 6885 RVA: 0x00089CDD File Offset: 0x00087EDD
		public CanvasRenderer canvasRenderer
		{
			get
			{
				return this.m_inlineGraphicCanvasRenderer;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06001AE6 RID: 6886 RVA: 0x00089CE5 File Offset: 0x00087EE5
		public UIVertex[] uiVertex
		{
			get
			{
				return this.m_uiVertex;
			}
		}

		// Token: 0x06001AE7 RID: 6887 RVA: 0x00089CF0 File Offset: 0x00087EF0
		private void Awake()
		{
			if (!TMP_Settings.warningsDisabled)
			{
				Debug.LogWarning("InlineGraphicManager component is now Obsolete and has been removed from [" + base.gameObject.name + "] along with its InlineGraphic child.", this);
			}
			if (this.inlineGraphic.gameObject != null)
			{
				Object.DestroyImmediate(this.inlineGraphic.gameObject);
				this.inlineGraphic = null;
			}
			Object.DestroyImmediate(this);
		}

		// Token: 0x06001AE8 RID: 6888 RVA: 0x00089D54 File Offset: 0x00087F54
		private void OnEnable()
		{
			base.enabled = false;
		}

		// Token: 0x06001AE9 RID: 6889 RVA: 0x00089D5D File Offset: 0x00087F5D
		private void OnDisable()
		{
		}

		// Token: 0x06001AEA RID: 6890 RVA: 0x00089D5F File Offset: 0x00087F5F
		private void OnDestroy()
		{
		}

		// Token: 0x06001AEB RID: 6891 RVA: 0x00089D64 File Offset: 0x00087F64
		private void LoadSpriteAsset(TMP_SpriteAsset spriteAsset)
		{
			if (spriteAsset == null)
			{
				if (TMP_Settings.defaultSpriteAsset != null)
				{
					spriteAsset = TMP_Settings.defaultSpriteAsset;
				}
				else
				{
					spriteAsset = Resources.Load("Sprite Assets/Default Sprite Asset") as TMP_SpriteAsset;
				}
			}
			this.m_spriteAsset = spriteAsset;
			this.m_inlineGraphic.texture = this.m_spriteAsset.spriteSheet;
			if (this.m_textComponent != null && this.m_isInitialized)
			{
				this.m_textComponent.havePropertiesChanged = true;
				this.m_textComponent.SetVerticesDirty();
			}
		}

		// Token: 0x06001AEC RID: 6892 RVA: 0x00089DEC File Offset: 0x00087FEC
		public void AddInlineGraphicsChild()
		{
			if (this.m_inlineGraphic != null)
			{
				return;
			}
			GameObject gameObject = new GameObject("Inline Graphic");
			this.m_inlineGraphic = gameObject.AddComponent<InlineGraphic>();
			this.m_inlineGraphicRectTransform = gameObject.GetComponent<RectTransform>();
			this.m_inlineGraphicCanvasRenderer = gameObject.GetComponent<CanvasRenderer>();
			this.m_inlineGraphicRectTransform.SetParent(base.transform, false);
			this.m_inlineGraphicRectTransform.localPosition = Vector3.zero;
			this.m_inlineGraphicRectTransform.anchoredPosition3D = Vector3.zero;
			this.m_inlineGraphicRectTransform.sizeDelta = Vector2.zero;
			this.m_inlineGraphicRectTransform.anchorMin = Vector2.zero;
			this.m_inlineGraphicRectTransform.anchorMax = Vector2.one;
			this.m_textComponent = base.GetComponent<TMP_Text>();
		}

		// Token: 0x06001AED RID: 6893 RVA: 0x00089EA8 File Offset: 0x000880A8
		public void AllocatedVertexBuffers(int size)
		{
			if (this.m_inlineGraphic == null)
			{
				this.AddInlineGraphicsChild();
				this.LoadSpriteAsset(this.m_spriteAsset);
			}
			if (this.m_uiVertex == null)
			{
				this.m_uiVertex = new UIVertex[4];
			}
			int num = size * 4;
			if (num > this.m_uiVertex.Length)
			{
				this.m_uiVertex = new UIVertex[Mathf.NextPowerOfTwo(num)];
			}
		}

		// Token: 0x06001AEE RID: 6894 RVA: 0x00089F09 File Offset: 0x00088109
		public void UpdatePivot(Vector2 pivot)
		{
			if (this.m_inlineGraphicRectTransform == null)
			{
				this.m_inlineGraphicRectTransform = this.m_inlineGraphic.GetComponent<RectTransform>();
			}
			this.m_inlineGraphicRectTransform.pivot = pivot;
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x00089F36 File Offset: 0x00088136
		public void ClearUIVertex()
		{
			if (this.uiVertex != null && this.uiVertex.Length != 0)
			{
				Array.Clear(this.uiVertex, 0, this.uiVertex.Length);
				this.m_inlineGraphicCanvasRenderer.Clear();
			}
		}

		// Token: 0x06001AF0 RID: 6896 RVA: 0x00089F68 File Offset: 0x00088168
		public void DrawSprite(UIVertex[] uiVertices, int spriteCount)
		{
			if (this.m_inlineGraphicCanvasRenderer == null)
			{
				this.m_inlineGraphicCanvasRenderer = this.m_inlineGraphic.GetComponent<CanvasRenderer>();
			}
			this.m_inlineGraphicCanvasRenderer.SetVertices(uiVertices, spriteCount * 4);
			this.m_inlineGraphic.UpdateMaterial();
		}

		// Token: 0x06001AF1 RID: 6897 RVA: 0x00089FA4 File Offset: 0x000881A4
		public TMP_Sprite GetSprite(int index)
		{
			if (this.m_spriteAsset == null)
			{
				Debug.LogWarning("No Sprite Asset is assigned.", this);
				return null;
			}
			if (this.m_spriteAsset.spriteInfoList == null || index > this.m_spriteAsset.spriteInfoList.Count - 1)
			{
				Debug.LogWarning("Sprite index exceeds the number of sprites in this Sprite Asset.", this);
				return null;
			}
			return this.m_spriteAsset.spriteInfoList[index];
		}

		// Token: 0x06001AF2 RID: 6898 RVA: 0x0008A00C File Offset: 0x0008820C
		public int GetSpriteIndexByHashCode(int hashCode)
		{
			if (this.m_spriteAsset == null || this.m_spriteAsset.spriteInfoList == null)
			{
				Debug.LogWarning("No Sprite Asset is assigned.", this);
				return -1;
			}
			return this.m_spriteAsset.spriteInfoList.FindIndex((TMP_Sprite item) => item.hashCode == hashCode);
		}

		// Token: 0x06001AF3 RID: 6899 RVA: 0x0008A06C File Offset: 0x0008826C
		public int GetSpriteIndexByIndex(int index)
		{
			if (this.m_spriteAsset == null || this.m_spriteAsset.spriteInfoList == null)
			{
				Debug.LogWarning("No Sprite Asset is assigned.", this);
				return -1;
			}
			return this.m_spriteAsset.spriteInfoList.FindIndex((TMP_Sprite item) => item.id == index);
		}

		// Token: 0x06001AF4 RID: 6900 RVA: 0x0008A0CA File Offset: 0x000882CA
		public void SetUIVertex(UIVertex[] uiVertex)
		{
			this.m_uiVertex = uiVertex;
		}

		// Token: 0x040016E5 RID: 5861
		[SerializeField]
		private TMP_SpriteAsset m_spriteAsset;

		// Token: 0x040016E6 RID: 5862
		[SerializeField]
		[HideInInspector]
		private InlineGraphic m_inlineGraphic;

		// Token: 0x040016E7 RID: 5863
		[SerializeField]
		[HideInInspector]
		private CanvasRenderer m_inlineGraphicCanvasRenderer;

		// Token: 0x040016E8 RID: 5864
		private UIVertex[] m_uiVertex;

		// Token: 0x040016E9 RID: 5865
		private RectTransform m_inlineGraphicRectTransform;

		// Token: 0x040016EA RID: 5866
		private TMP_Text m_textComponent;

		// Token: 0x040016EB RID: 5867
		private bool m_isInitialized;
	}
}
