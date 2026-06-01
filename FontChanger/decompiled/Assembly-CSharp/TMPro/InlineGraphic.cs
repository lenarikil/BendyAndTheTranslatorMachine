using System;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x02000273 RID: 627
	public class InlineGraphic : MaskableGraphic
	{
		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06001AD8 RID: 6872 RVA: 0x00089B7D File Offset: 0x00087D7D
		public override Texture mainTexture
		{
			get
			{
				if (this.texture == null)
				{
					return Graphic.s_WhiteTexture;
				}
				return this.texture;
			}
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x00089B99 File Offset: 0x00087D99
		protected override void Awake()
		{
			this.m_manager = base.GetComponentInParent<InlineGraphicManager>();
		}

		// Token: 0x06001ADA RID: 6874 RVA: 0x00089BA8 File Offset: 0x00087DA8
		protected override void OnEnable()
		{
			if (this.m_RectTransform == null)
			{
				this.m_RectTransform = base.gameObject.GetComponent<RectTransform>();
			}
			if (this.m_manager != null && this.m_manager.spriteAsset != null)
			{
				this.texture = this.m_manager.spriteAsset.spriteSheet;
			}
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x00089C0B File Offset: 0x00087E0B
		protected override void OnDisable()
		{
			base.OnDisable();
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x00089C13 File Offset: 0x00087E13
		protected override void OnTransformParentChanged()
		{
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x00089C18 File Offset: 0x00087E18
		protected override void OnRectTransformDimensionsChange()
		{
			if (this.m_RectTransform == null)
			{
				this.m_RectTransform = base.gameObject.GetComponent<RectTransform>();
			}
			if (this.m_ParentRectTransform == null)
			{
				this.m_ParentRectTransform = this.m_RectTransform.parent.GetComponent<RectTransform>();
			}
			if (this.m_RectTransform.pivot != this.m_ParentRectTransform.pivot)
			{
				this.m_RectTransform.pivot = this.m_ParentRectTransform.pivot;
			}
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x00089C9B File Offset: 0x00087E9B
		public new void UpdateMaterial()
		{
			base.UpdateMaterial();
		}

		// Token: 0x06001ADF RID: 6879 RVA: 0x00089CA3 File Offset: 0x00087EA3
		protected override void UpdateGeometry()
		{
		}

		// Token: 0x040016E1 RID: 5857
		public Texture texture;

		// Token: 0x040016E2 RID: 5858
		private InlineGraphicManager m_manager;

		// Token: 0x040016E3 RID: 5859
		private RectTransform m_RectTransform;

		// Token: 0x040016E4 RID: 5860
		private RectTransform m_ParentRectTransform;
	}
}
