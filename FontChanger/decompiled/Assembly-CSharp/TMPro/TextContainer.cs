using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TMPro
{
	// Token: 0x02000278 RID: 632
	[ExecuteInEditMode]
	[RequireComponent(typeof(RectTransform))]
	[AddComponentMenu("Layout/Text Container")]
	public class TextContainer : UIBehaviour
	{
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06001B0C RID: 6924 RVA: 0x0008A498 File Offset: 0x00088698
		// (set) Token: 0x06001B0D RID: 6925 RVA: 0x0008A4A0 File Offset: 0x000886A0
		public bool hasChanged
		{
			get
			{
				return this.m_hasChanged;
			}
			set
			{
				this.m_hasChanged = value;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06001B0E RID: 6926 RVA: 0x0008A4A9 File Offset: 0x000886A9
		// (set) Token: 0x06001B0F RID: 6927 RVA: 0x0008A4B1 File Offset: 0x000886B1
		public Vector2 pivot
		{
			get
			{
				return this.m_pivot;
			}
			set
			{
				if (this.m_pivot != value)
				{
					this.m_pivot = value;
					this.m_anchorPosition = this.GetAnchorPosition(this.m_pivot);
					this.m_hasChanged = true;
					this.OnContainerChanged();
				}
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06001B10 RID: 6928 RVA: 0x0008A4E7 File Offset: 0x000886E7
		// (set) Token: 0x06001B11 RID: 6929 RVA: 0x0008A4EF File Offset: 0x000886EF
		public TextContainerAnchors anchorPosition
		{
			get
			{
				return this.m_anchorPosition;
			}
			set
			{
				if (this.m_anchorPosition != value)
				{
					this.m_anchorPosition = value;
					this.m_pivot = this.GetPivot(this.m_anchorPosition);
					this.m_hasChanged = true;
					this.OnContainerChanged();
				}
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06001B12 RID: 6930 RVA: 0x0008A520 File Offset: 0x00088720
		// (set) Token: 0x06001B13 RID: 6931 RVA: 0x0008A528 File Offset: 0x00088728
		public Rect rect
		{
			get
			{
				return this.m_rect;
			}
			set
			{
				if (this.m_rect != value)
				{
					this.m_rect = value;
					this.m_hasChanged = true;
					this.OnContainerChanged();
				}
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06001B14 RID: 6932 RVA: 0x0008A54C File Offset: 0x0008874C
		// (set) Token: 0x06001B15 RID: 6933 RVA: 0x0008A56C File Offset: 0x0008876C
		public Vector2 size
		{
			get
			{
				return new Vector2(this.m_rect.width, this.m_rect.height);
			}
			set
			{
				if (new Vector2(this.m_rect.width, this.m_rect.height) != value)
				{
					this.SetRect(value);
					this.m_hasChanged = true;
					this.m_isDefaultWidth = false;
					this.m_isDefaultHeight = false;
					this.OnContainerChanged();
				}
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06001B16 RID: 6934 RVA: 0x0008A5BE File Offset: 0x000887BE
		// (set) Token: 0x06001B17 RID: 6935 RVA: 0x0008A5CB File Offset: 0x000887CB
		public float width
		{
			get
			{
				return this.m_rect.width;
			}
			set
			{
				this.SetRect(new Vector2(value, this.m_rect.height));
				this.m_hasChanged = true;
				this.m_isDefaultWidth = false;
				this.OnContainerChanged();
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06001B18 RID: 6936 RVA: 0x0008A5F8 File Offset: 0x000887F8
		// (set) Token: 0x06001B19 RID: 6937 RVA: 0x0008A605 File Offset: 0x00088805
		public float height
		{
			get
			{
				return this.m_rect.height;
			}
			set
			{
				this.SetRect(new Vector2(this.m_rect.width, value));
				this.m_hasChanged = true;
				this.m_isDefaultHeight = false;
				this.OnContainerChanged();
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06001B1A RID: 6938 RVA: 0x0008A632 File Offset: 0x00088832
		public bool isDefaultWidth
		{
			get
			{
				return this.m_isDefaultWidth;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06001B1B RID: 6939 RVA: 0x0008A63A File Offset: 0x0008883A
		public bool isDefaultHeight
		{
			get
			{
				return this.m_isDefaultHeight;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06001B1C RID: 6940 RVA: 0x0008A642 File Offset: 0x00088842
		// (set) Token: 0x06001B1D RID: 6941 RVA: 0x0008A64A File Offset: 0x0008884A
		public bool isAutoFitting
		{
			get
			{
				return this.m_isAutoFitting;
			}
			set
			{
				this.m_isAutoFitting = value;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06001B1E RID: 6942 RVA: 0x0008A653 File Offset: 0x00088853
		public Vector3[] corners
		{
			get
			{
				return this.m_corners;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06001B1F RID: 6943 RVA: 0x0008A65B File Offset: 0x0008885B
		public Vector3[] worldCorners
		{
			get
			{
				return this.m_worldCorners;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06001B20 RID: 6944 RVA: 0x0008A663 File Offset: 0x00088863
		// (set) Token: 0x06001B21 RID: 6945 RVA: 0x0008A66B File Offset: 0x0008886B
		public Vector4 margins
		{
			get
			{
				return this.m_margins;
			}
			set
			{
				if (this.m_margins != value)
				{
					this.m_margins = value;
					this.m_hasChanged = true;
					this.OnContainerChanged();
				}
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06001B22 RID: 6946 RVA: 0x0008A68F File Offset: 0x0008888F
		public RectTransform rectTransform
		{
			get
			{
				if (this.m_rectTransform == null)
				{
					this.m_rectTransform = base.GetComponent<RectTransform>();
				}
				return this.m_rectTransform;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06001B23 RID: 6947 RVA: 0x0008A6B1 File Offset: 0x000888B1
		public TextMeshPro textMeshPro
		{
			get
			{
				if (this.m_textMeshPro == null)
				{
					this.m_textMeshPro = base.GetComponent<TextMeshPro>();
				}
				return this.m_textMeshPro;
			}
		}

		// Token: 0x06001B24 RID: 6948 RVA: 0x0008A6D4 File Offset: 0x000888D4
		protected override void Awake()
		{
			this.m_rectTransform = this.rectTransform;
			if (this.m_rectTransform == null)
			{
				Vector2 pivot = this.m_pivot;
				this.m_rectTransform = base.gameObject.AddComponent<RectTransform>();
				this.m_pivot = pivot;
			}
			this.m_textMeshPro = base.GetComponent(typeof(TextMeshPro)) as TextMeshPro;
			if (this.m_rect.width == 0f || this.m_rect.height == 0f)
			{
				if (this.m_textMeshPro != null && this.m_textMeshPro.anchor != TMP_Compatibility.AnchorPositions.None)
				{
					Debug.LogWarning("Converting from using anchor and lineLength properties to Text Container.", this);
					this.m_isDefaultHeight = true;
					int num = (int)this.m_textMeshPro.anchor;
					this.m_textMeshPro.anchor = TMP_Compatibility.AnchorPositions.None;
					if (num == 9)
					{
						switch (this.m_textMeshPro.alignment)
						{
						case TextAlignmentOptions.TopLeft:
							this.m_textMeshPro.alignment = TextAlignmentOptions.BaselineLeft;
							break;
						case TextAlignmentOptions.Top:
							this.m_textMeshPro.alignment = TextAlignmentOptions.Baseline;
							break;
						case TextAlignmentOptions.TopRight:
							this.m_textMeshPro.alignment = TextAlignmentOptions.BaselineRight;
							break;
						case TextAlignmentOptions.TopJustified:
							this.m_textMeshPro.alignment = TextAlignmentOptions.BaselineJustified;
							break;
						}
						num = 3;
					}
					this.m_anchorPosition = (TextContainerAnchors)num;
					this.m_pivot = this.GetPivot(this.m_anchorPosition);
					if (this.m_textMeshPro.lineLength == 72f)
					{
						this.m_rect.size = this.m_textMeshPro.GetPreferredValues(this.m_textMeshPro.text);
					}
					else
					{
						this.m_rect.width = this.m_textMeshPro.lineLength;
						this.m_rect.height = this.m_textMeshPro.GetPreferredValues(this.m_rect.width, float.PositiveInfinity).y;
					}
				}
				else
				{
					this.m_isDefaultWidth = true;
					this.m_isDefaultHeight = true;
					this.m_pivot = this.GetPivot(this.m_anchorPosition);
					this.m_rect.width = 20f;
					this.m_rect.height = 5f;
					this.m_rectTransform.sizeDelta = this.size;
				}
				this.m_margins = new Vector4(0f, 0f, 0f, 0f);
				this.UpdateCorners();
			}
		}

		// Token: 0x06001B25 RID: 6949 RVA: 0x0008A919 File Offset: 0x00088B19
		protected override void OnEnable()
		{
			this.OnContainerChanged();
		}

		// Token: 0x06001B26 RID: 6950 RVA: 0x0008A921 File Offset: 0x00088B21
		protected override void OnDisable()
		{
		}

		// Token: 0x06001B27 RID: 6951 RVA: 0x0008A924 File Offset: 0x00088B24
		private void OnContainerChanged()
		{
			this.UpdateCorners();
			if (this.m_rectTransform != null)
			{
				this.m_rectTransform.sizeDelta = this.size;
				this.m_rectTransform.hasChanged = true;
			}
			if (this.textMeshPro != null)
			{
				this.m_textMeshPro.SetVerticesDirty();
				this.m_textMeshPro.margin = this.m_margins;
			}
		}

		// Token: 0x06001B28 RID: 6952 RVA: 0x0008A98C File Offset: 0x00088B8C
		protected override void OnRectTransformDimensionsChange()
		{
			if (this.rectTransform == null)
			{
				this.m_rectTransform = base.gameObject.AddComponent<RectTransform>();
			}
			if (this.m_rectTransform.sizeDelta != TextContainer.k_defaultSize)
			{
				this.size = this.m_rectTransform.sizeDelta;
			}
			this.pivot = this.m_rectTransform.pivot;
			this.m_hasChanged = true;
			this.OnContainerChanged();
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x0008A9FE File Offset: 0x00088BFE
		private void SetRect(Vector2 size)
		{
			this.m_rect = new Rect(this.m_rect.x, this.m_rect.y, size.x, size.y);
		}

		// Token: 0x06001B2A RID: 6954 RVA: 0x0008AA30 File Offset: 0x00088C30
		private void UpdateCorners()
		{
			this.m_corners[0] = new Vector3(-this.m_pivot.x * this.m_rect.width, -this.m_pivot.y * this.m_rect.height);
			this.m_corners[1] = new Vector3(-this.m_pivot.x * this.m_rect.width, (1f - this.m_pivot.y) * this.m_rect.height);
			this.m_corners[2] = new Vector3((1f - this.m_pivot.x) * this.m_rect.width, (1f - this.m_pivot.y) * this.m_rect.height);
			this.m_corners[3] = new Vector3((1f - this.m_pivot.x) * this.m_rect.width, -this.m_pivot.y * this.m_rect.height);
			if (this.m_rectTransform != null)
			{
				this.m_rectTransform.pivot = this.m_pivot;
			}
		}

		// Token: 0x06001B2B RID: 6955 RVA: 0x0008AB74 File Offset: 0x00088D74
		private Vector2 GetPivot(TextContainerAnchors anchor)
		{
			Vector2 zero = Vector2.zero;
			switch (anchor)
			{
			case TextContainerAnchors.TopLeft:
				zero = new Vector2(0f, 1f);
				break;
			case TextContainerAnchors.Top:
				zero = new Vector2(0.5f, 1f);
				break;
			case TextContainerAnchors.TopRight:
				zero = new Vector2(1f, 1f);
				break;
			case TextContainerAnchors.Left:
				zero = new Vector2(0f, 0.5f);
				break;
			case TextContainerAnchors.Middle:
				zero = new Vector2(0.5f, 0.5f);
				break;
			case TextContainerAnchors.Right:
				zero = new Vector2(1f, 0.5f);
				break;
			case TextContainerAnchors.BottomLeft:
				zero = new Vector2(0f, 0f);
				break;
			case TextContainerAnchors.Bottom:
				zero = new Vector2(0.5f, 0f);
				break;
			case TextContainerAnchors.BottomRight:
				zero = new Vector2(1f, 0f);
				break;
			}
			return zero;
		}

		// Token: 0x06001B2C RID: 6956 RVA: 0x0008AC68 File Offset: 0x00088E68
		private TextContainerAnchors GetAnchorPosition(Vector2 pivot)
		{
			if (pivot == new Vector2(0f, 1f))
			{
				return TextContainerAnchors.TopLeft;
			}
			if (pivot == new Vector2(0.5f, 1f))
			{
				return TextContainerAnchors.Top;
			}
			if (pivot == new Vector2(1f, 1f))
			{
				return TextContainerAnchors.TopRight;
			}
			if (pivot == new Vector2(0f, 0.5f))
			{
				return TextContainerAnchors.Left;
			}
			if (pivot == new Vector2(0.5f, 0.5f))
			{
				return TextContainerAnchors.Middle;
			}
			if (pivot == new Vector2(1f, 0.5f))
			{
				return TextContainerAnchors.Right;
			}
			if (pivot == new Vector2(0f, 0f))
			{
				return TextContainerAnchors.BottomLeft;
			}
			if (pivot == new Vector2(0.5f, 0f))
			{
				return TextContainerAnchors.Bottom;
			}
			if (pivot == new Vector2(1f, 0f))
			{
				return TextContainerAnchors.BottomRight;
			}
			return TextContainerAnchors.Custom;
		}

		// Token: 0x04001704 RID: 5892
		private bool m_hasChanged;

		// Token: 0x04001705 RID: 5893
		[SerializeField]
		private Vector2 m_pivot;

		// Token: 0x04001706 RID: 5894
		[SerializeField]
		private TextContainerAnchors m_anchorPosition = TextContainerAnchors.Middle;

		// Token: 0x04001707 RID: 5895
		[SerializeField]
		private Rect m_rect;

		// Token: 0x04001708 RID: 5896
		private bool m_isDefaultWidth;

		// Token: 0x04001709 RID: 5897
		private bool m_isDefaultHeight;

		// Token: 0x0400170A RID: 5898
		private bool m_isAutoFitting;

		// Token: 0x0400170B RID: 5899
		private Vector3[] m_corners = new Vector3[4];

		// Token: 0x0400170C RID: 5900
		private Vector3[] m_worldCorners = new Vector3[4];

		// Token: 0x0400170D RID: 5901
		[SerializeField]
		private Vector4 m_margins;

		// Token: 0x0400170E RID: 5902
		private RectTransform m_rectTransform;

		// Token: 0x0400170F RID: 5903
		private static Vector2 k_defaultSize = new Vector2(100f, 100f);

		// Token: 0x04001710 RID: 5904
		private TextMeshPro m_textMeshPro;
	}
}
