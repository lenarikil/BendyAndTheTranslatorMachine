using System;
using TMG.Core;
using UnityEngine;

namespace TMG.UI
{
	// Token: 0x020002C5 RID: 709
	public class BaseUIController : TMGMonoBehaviour
	{
		// Token: 0x140000BC RID: 188
		// (add) Token: 0x06001EC8 RID: 7880 RVA: 0x000B07EC File Offset: 0x000AE9EC
		// (remove) Token: 0x06001EC9 RID: 7881 RVA: 0x000B0824 File Offset: 0x000AEA24
		public event EventHandler OnPlayInComplete;

		// Token: 0x140000BD RID: 189
		// (add) Token: 0x06001ECA RID: 7882 RVA: 0x000B085C File Offset: 0x000AEA5C
		// (remove) Token: 0x06001ECB RID: 7883 RVA: 0x000B0894 File Offset: 0x000AEA94
		public event EventHandler OnPlayOutComplete;

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06001ECC RID: 7884 RVA: 0x000B08C9 File Offset: 0x000AEAC9
		public RectTransform rectTransform
		{
			get
			{
				if (this.m_RectTransform == null)
				{
					this.m_RectTransform = base.GetComponent<RectTransform>();
				}
				return this.m_RectTransform;
			}
		}

		// Token: 0x06001ECD RID: 7885 RVA: 0x000B08EC File Offset: 0x000AEAEC
		public virtual void InitController(object _data)
		{
			Canvas component = base.GetComponent<Canvas>();
			Camera camera = GameManager.Instance.UIManager.Camera;
			component.worldCamera = camera;
			component.pixelPerfect = false;
			component.planeDistance = Math.Abs(component.transform.parent.position.z - camera.transform.position.z);
			component.sortingOrder = (int)(-(int)component.planeDistance);
		}

		// Token: 0x06001ECE RID: 7886 RVA: 0x000B095B File Offset: 0x000AEB5B
		public virtual void PlayIn()
		{
			this.PlayInComplete();
		}

		// Token: 0x06001ECF RID: 7887 RVA: 0x000B0963 File Offset: 0x000AEB63
		public virtual void PlayInComplete()
		{
			this.OnPlayInComplete.Send(this);
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x000B0971 File Offset: 0x000AEB71
		public void Kill()
		{
			this.PlayOut();
		}

		// Token: 0x06001ED1 RID: 7889 RVA: 0x000B0979 File Offset: 0x000AEB79
		public virtual void PlayOut()
		{
			this.PlayOutComplete();
		}

		// Token: 0x06001ED2 RID: 7890 RVA: 0x000B0981 File Offset: 0x000AEB81
		public virtual void PlayOutComplete()
		{
			this.OnPlayOutComplete.Send(this);
			base.Dispose();
		}

		// Token: 0x04001A56 RID: 6742
		private RectTransform m_RectTransform;
	}
}
