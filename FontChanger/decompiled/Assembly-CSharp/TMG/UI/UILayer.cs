using System;
using TMG.Core;
using UnityEngine;

namespace TMG.UI
{
	// Token: 0x020002C7 RID: 711
	public class UILayer : TMGMonoBehaviour
	{
		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06001EDE RID: 7902 RVA: 0x000B0D16 File Offset: 0x000AEF16
		// (set) Token: 0x06001EDF RID: 7903 RVA: 0x000B0D1E File Offset: 0x000AEF1E
		public string Name { get; private set; }

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06001EE0 RID: 7904 RVA: 0x000B0D27 File Offset: 0x000AEF27
		// (set) Token: 0x06001EE1 RID: 7905 RVA: 0x000B0D2F File Offset: 0x000AEF2F
		public float Order { get; private set; }

		// Token: 0x06001EE2 RID: 7906 RVA: 0x000B0D38 File Offset: 0x000AEF38
		public static UILayer Create(string layerName, float layerOrder, Transform layerParent)
		{
			UILayer uilayer = new GameObject
			{
				name = "[UI Layer] - " + layerName
			}.AddComponent<UILayer>();
			uilayer.Name = layerName;
			uilayer.Order = layerOrder;
			uilayer.Init(layerParent);
			return uilayer;
		}

		// Token: 0x06001EE3 RID: 7907 RVA: 0x000B0D6C File Offset: 0x000AEF6C
		public void Init(Transform parent)
		{
			this.m_RectTransform = base.gameObject.AddComponent<RectTransform>();
			this.m_RectTransform.SetParent(parent);
			this.m_RectTransform.localPosition = new Vector3(0f, 0f, this.Order);
			this.m_RectTransform.localEulerAngles = Vector3.zero;
			this.m_RectTransform.localScale = Vector3.one;
			this.m_RectTransform.pivot = new Vector2(0.5f, 0.5f);
			this.m_RectTransform.anchorMax = new Vector2(1f, 1f);
			this.m_RectTransform.anchorMin = new Vector2(0f, 0f);
			this.m_RectTransform.offsetMax = new Vector2(0f, 0f);
			this.m_RectTransform.offsetMin = new Vector2(0f, 0f);
		}

		// Token: 0x04001A59 RID: 6745
		public bool isActive;

		// Token: 0x04001A5C RID: 6748
		private RectTransform m_RectTransform;
	}
}
