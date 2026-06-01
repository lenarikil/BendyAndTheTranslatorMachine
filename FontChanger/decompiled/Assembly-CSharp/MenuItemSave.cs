using System;
using TMG.Core;
using TMG.UI.Controls;
using TMPro;
using UnityEngine;

// Token: 0x02000206 RID: 518
public class MenuItemSave : TMGMonoBehaviour
{
	// Token: 0x1700017B RID: 379
	// (get) Token: 0x06001610 RID: 5648 RVA: 0x00077666 File Offset: 0x00075866
	public BaseUIButton Button
	{
		get
		{
			return this.m_Button;
		}
	}

	// Token: 0x04001461 RID: 5217
	[Header("Button")]
	[SerializeField]
	private BaseUIButton m_Button;

	// Token: 0x04001462 RID: 5218
	[Header("Text")]
	[SerializeField]
	private TextMeshProUGUI m_SaveLbl;

	// Token: 0x04001463 RID: 5219
	[SerializeField]
	private TextMeshProUGUI m_DescriptionLbl;

	// Token: 0x04001464 RID: 5220
	[Header("Arrows")]
	[SerializeField]
	private GameObject m_Arrows;
}
