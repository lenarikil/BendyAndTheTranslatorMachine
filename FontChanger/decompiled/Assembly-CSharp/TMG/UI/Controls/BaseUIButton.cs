using System;
using TMG.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TMG.UI.Controls
{
	// Token: 0x020002C8 RID: 712
	[RequireComponent(typeof(Button))]
	public class BaseUIButton : TMGMonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerExitHandler
	{
		// Token: 0x140000BE RID: 190
		// (add) Token: 0x06001EE5 RID: 7909 RVA: 0x000B0E60 File Offset: 0x000AF060
		// (remove) Token: 0x06001EE6 RID: 7910 RVA: 0x000B0E98 File Offset: 0x000AF098
		public event EventHandler OnDown;

		// Token: 0x140000BF RID: 191
		// (add) Token: 0x06001EE7 RID: 7911 RVA: 0x000B0ED0 File Offset: 0x000AF0D0
		// (remove) Token: 0x06001EE8 RID: 7912 RVA: 0x000B0F08 File Offset: 0x000AF108
		public event EventHandler OnUp;

		// Token: 0x140000C0 RID: 192
		// (add) Token: 0x06001EE9 RID: 7913 RVA: 0x000B0F40 File Offset: 0x000AF140
		// (remove) Token: 0x06001EEA RID: 7914 RVA: 0x000B0F78 File Offset: 0x000AF178
		public event EventHandler OnClick;

		// Token: 0x140000C1 RID: 193
		// (add) Token: 0x06001EEB RID: 7915 RVA: 0x000B0FB0 File Offset: 0x000AF1B0
		// (remove) Token: 0x06001EEC RID: 7916 RVA: 0x000B0FE8 File Offset: 0x000AF1E8
		public event EventHandler OnSelected;

		// Token: 0x140000C2 RID: 194
		// (add) Token: 0x06001EED RID: 7917 RVA: 0x000B1020 File Offset: 0x000AF220
		// (remove) Token: 0x06001EEE RID: 7918 RVA: 0x000B1058 File Offset: 0x000AF258
		public event EventHandler OnDeselected;

		// Token: 0x140000C3 RID: 195
		// (add) Token: 0x06001EEF RID: 7919 RVA: 0x000B1090 File Offset: 0x000AF290
		// (remove) Token: 0x06001EF0 RID: 7920 RVA: 0x000B10C8 File Offset: 0x000AF2C8
		public event EventHandler OnEnter;

		// Token: 0x140000C4 RID: 196
		// (add) Token: 0x06001EF1 RID: 7921 RVA: 0x000B1100 File Offset: 0x000AF300
		// (remove) Token: 0x06001EF2 RID: 7922 RVA: 0x000B1138 File Offset: 0x000AF338
		public event EventHandler OnExit;

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06001EF3 RID: 7923 RVA: 0x000B116D File Offset: 0x000AF36D
		public Button Button
		{
			get
			{
				if (this.m_Button == null)
				{
					this.m_Button = base.GetComponent<Button>();
				}
				return this.m_Button;
			}
		}

		// Token: 0x06001EF4 RID: 7924 RVA: 0x000B1190 File Offset: 0x000AF390
		public override void Init()
		{
			base.Init();
			if (this.m_HasImageSwap)
			{
				if (this.m_ImageActive)
				{
					this.m_ImageActive.SetActive(true);
				}
				if (this.m_ImageHighlight)
				{
					this.m_ImageHighlight.SetActive(false);
				}
			}
			if (this.m_HasImageBG && this.m_ImageBG)
			{
				this.m_ImageBG.SetActive(false);
			}
		}

		// Token: 0x06001EF5 RID: 7925 RVA: 0x000B1200 File Offset: 0x000AF400
		public override void OnDisable()
		{
			if (this.m_HasImageSwap)
			{
				if (this.m_ImageActive)
				{
					this.m_ImageActive.SetActive(true);
				}
				if (this.m_ImageHighlight)
				{
					this.m_ImageHighlight.SetActive(false);
				}
			}
			if (this.m_HasImageBG && this.m_ImageBG)
			{
				this.m_ImageBG.SetActive(false);
			}
		}

		// Token: 0x06001EF6 RID: 7926 RVA: 0x000B1268 File Offset: 0x000AF468
		public void OnPointerDown(PointerEventData eventData)
		{
			if (!this.Button.interactable)
			{
				return;
			}
			this.OnDown.Send(this);
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x000B1284 File Offset: 0x000AF484
		public void OnPointerUp(PointerEventData eventData)
		{
			if (!this.Button.interactable)
			{
				return;
			}
			this.OnUp.Send(this);
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x000B12A0 File Offset: 0x000AF4A0
		public virtual void OnPointerClick(PointerEventData eventData)
		{
			if (!this.Button.interactable)
			{
				return;
			}
			this.OnClick.Send(this);
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x000B12BC File Offset: 0x000AF4BC
		public void OnSelect(BaseEventData eventData)
		{
			if (!this.Button.interactable)
			{
				return;
			}
			this.OnSelected.Send(this);
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x000B12D8 File Offset: 0x000AF4D8
		public void OnDeselect(BaseEventData eventData)
		{
			if (!this.Button.interactable)
			{
				return;
			}
			this.OnDeselected.Send(this);
		}

		// Token: 0x06001EFB RID: 7931 RVA: 0x000B12F4 File Offset: 0x000AF4F4
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (!this.Button.interactable)
			{
				return;
			}
			if (this.m_HasImageSwap)
			{
				if (this.m_ImageActive)
				{
					this.m_ImageActive.SetActive(false);
				}
				if (this.m_ImageHighlight)
				{
					this.m_ImageHighlight.SetActive(true);
				}
			}
			if (this.m_HasImageBG && this.m_ImageBG)
			{
				this.m_ImageBG.SetActive(true);
			}
			this.OnEnter.Send(this);
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x000B1378 File Offset: 0x000AF578
		public void OnPointerExit(PointerEventData eventData)
		{
			if (!this.Button.interactable)
			{
				return;
			}
			if (this.m_HasImageSwap)
			{
				if (this.m_ImageActive)
				{
					this.m_ImageActive.SetActive(true);
				}
				if (this.m_ImageHighlight)
				{
					this.m_ImageHighlight.SetActive(false);
				}
			}
			if (this.m_HasImageBG && this.m_ImageBG)
			{
				this.m_ImageBG.SetActive(false);
			}
			this.OnExit.Send(this);
		}

		// Token: 0x06001EFD RID: 7933 RVA: 0x000B13FA File Offset: 0x000AF5FA
		protected override void OnDisposed()
		{
			this.OnDown = null;
			this.OnUp = null;
			this.OnClick = null;
			this.OnSelected = null;
			this.OnDeselected = null;
			base.OnDisposed();
		}

		// Token: 0x04001A64 RID: 6756
		[Header("Image Swap")]
		[SerializeField]
		private bool m_HasImageSwap;

		// Token: 0x04001A65 RID: 6757
		[SerializeField]
		private GameObject m_ImageActive;

		// Token: 0x04001A66 RID: 6758
		[SerializeField]
		private GameObject m_ImageHighlight;

		// Token: 0x04001A67 RID: 6759
		[Header("Image BG")]
		[SerializeField]
		private bool m_HasImageBG;

		// Token: 0x04001A68 RID: 6760
		[SerializeField]
		private GameObject m_ImageBG;

		// Token: 0x04001A69 RID: 6761
		private Button m_Button;
	}
}
