using System;
using I2.Loc;
using TMG.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000204 RID: 516
public class MenuItemNavInput : TMGMonoBehaviour
{
	// Token: 0x1700017A RID: 378
	// (get) Token: 0x060015FD RID: 5629 RVA: 0x00077163 File Offset: 0x00075363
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

	// Token: 0x060015FE RID: 5630 RVA: 0x00077185 File Offset: 0x00075385
	public void Init(NavInputDataVO vo)
	{
		this.m_DataVO = vo;
		this.m_InputLbl.text = this.m_DataVO.Input;
		this.m_InputDescriptionLbl.SetTerm(this.m_DataVO.Description);
	}

	// Token: 0x060015FF RID: 5631 RVA: 0x000771BA File Offset: 0x000753BA
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400144E RID: 5198
	[Header("Text")]
	[SerializeField]
	private TextMeshProUGUI m_InputLbl;

	// Token: 0x0400144F RID: 5199
	[SerializeField]
	private Localize m_InputDescriptionLbl;

	// Token: 0x04001450 RID: 5200
	[Header("Images")]
	[SerializeField]
	private Image m_CircleImg;

	// Token: 0x04001451 RID: 5201
	private NavInputDataVO m_DataVO;

	// Token: 0x04001452 RID: 5202
	private RectTransform m_RectTransform;
}
