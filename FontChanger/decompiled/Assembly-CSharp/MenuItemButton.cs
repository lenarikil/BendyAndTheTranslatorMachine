using System;
using I2.Loc;
using TMG.Core;
using TMG.UI.Controls;
using TMPro;
using UnityEngine;

// Token: 0x02000200 RID: 512
public class MenuItemButton : TMGMonoBehaviour
{
	// Token: 0x140000A9 RID: 169
	// (add) Token: 0x060015E2 RID: 5602 RVA: 0x00076D58 File Offset: 0x00074F58
	// (remove) Token: 0x060015E3 RID: 5603 RVA: 0x00076D90 File Offset: 0x00074F90
	public event EventHandler OnSelected;

	// Token: 0x140000AA RID: 170
	// (add) Token: 0x060015E4 RID: 5604 RVA: 0x00076DC8 File Offset: 0x00074FC8
	// (remove) Token: 0x060015E5 RID: 5605 RVA: 0x00076E00 File Offset: 0x00075000
	public event EventHandler OnClick;

	// Token: 0x17000178 RID: 376
	// (get) Token: 0x060015E6 RID: 5606 RVA: 0x00076E35 File Offset: 0x00075035
	public BaseUIButton Button
	{
		get
		{
			return this.m_Button;
		}
	}

	// Token: 0x17000179 RID: 377
	// (get) Token: 0x060015E7 RID: 5607 RVA: 0x00076E3D File Offset: 0x0007503D
	public string Label
	{
		get
		{
			return this.m_Label.Term;
		}
	}

	// Token: 0x060015E8 RID: 5608 RVA: 0x00076E4C File Offset: 0x0007504C
	public void Init(MenuItemButtonDataVO vo)
	{
		if (this.m_Label)
		{
			this.m_Label.SetTerm(vo.Label);
		}
		if (this.m_LabelUGUI)
		{
			this.m_LabelUGUI.text = vo.Label;
		}
		this.m_Callback = vo.Callback;
		if (this.m_Arrows)
		{
			this.m_Arrows.SetActive(false);
		}
		this.AddListeners();
	}

	// Token: 0x060015E9 RID: 5609 RVA: 0x00076EC0 File Offset: 0x000750C0
	public void InitBasic()
	{
		this.m_Button.OnClick += this.HandleButtonBasicOnClick;
	}

	// Token: 0x060015EA RID: 5610 RVA: 0x00076ED9 File Offset: 0x000750D9
	private void HandleButtonOnSelected(object sender, EventArgs e)
	{
		this.OnSelected.Send(this);
		if (this.m_Arrows)
		{
			this.m_Arrows.SetActive(true);
		}
	}

	// Token: 0x060015EB RID: 5611 RVA: 0x00076F00 File Offset: 0x00075100
	private void HandleButtonOnDeselected(object sender, EventArgs e)
	{
		if (this.m_Arrows)
		{
			this.m_Arrows.SetActive(false);
		}
	}

	// Token: 0x060015EC RID: 5612 RVA: 0x00076F1B File Offset: 0x0007511B
	private void HandleButtonBasicOnClick(object sender, EventArgs e)
	{
		this.OnClick.Send(this);
	}

	// Token: 0x060015ED RID: 5613 RVA: 0x00076F2C File Offset: 0x0007512C
	private void HandleButtonOnClick(object sender, EventArgs e)
	{
		this.RemoveListeners();
		if (this.m_Arrows)
		{
			this.m_Arrows.SetActive(true);
		}
		this.m_IsClicked = true;
		this.OnClick.Send(this);
		if (this.m_Callback != null)
		{
			this.m_Callback();
		}
		this.m_Button.OnClick += this.HandleButtonOnClick;
	}

	// Token: 0x060015EE RID: 5614 RVA: 0x00076F95 File Offset: 0x00075195
	public void Deselect()
	{
		if (this.m_IsClicked)
		{
			this.AddListeners();
			this.m_IsClicked = false;
		}
		if (this.m_Arrows)
		{
			this.m_Arrows.SetActive(false);
		}
	}

	// Token: 0x060015EF RID: 5615 RVA: 0x00076FC5 File Offset: 0x000751C5
	private void AddListeners()
	{
		this.RemoveListeners();
		this.m_Button.OnClick += this.HandleButtonOnClick;
		this.AddSelectionListeners();
	}

	// Token: 0x060015F0 RID: 5616 RVA: 0x00076FEA File Offset: 0x000751EA
	private void RemoveListeners()
	{
		this.m_Button.OnClick -= this.HandleButtonOnClick;
		this.RemoveSelectionListeners();
	}

	// Token: 0x060015F1 RID: 5617 RVA: 0x00077009 File Offset: 0x00075209
	private void AddSelectionListeners()
	{
		if (this.m_Arrows)
		{
			this.m_Button.OnEnter += this.HandleButtonOnSelected;
			this.m_Button.OnExit += this.HandleButtonOnDeselected;
		}
	}

	// Token: 0x060015F2 RID: 5618 RVA: 0x00077046 File Offset: 0x00075246
	private void RemoveSelectionListeners()
	{
		if (this.m_Arrows)
		{
			this.m_Button.OnEnter -= this.HandleButtonOnSelected;
			this.m_Button.OnExit -= this.HandleButtonOnDeselected;
		}
	}

	// Token: 0x060015F3 RID: 5619 RVA: 0x00077083 File Offset: 0x00075283
	protected override void OnDisposed()
	{
		this.RemoveListeners();
		this.OnSelected = null;
		this.OnClick = null;
		this.m_Callback = null;
		base.OnDisposed();
	}

	// Token: 0x04001444 RID: 5188
	[Header("TextMeshProUGUI")]
	[SerializeField]
	private Localize m_Label;

	// Token: 0x04001445 RID: 5189
	[SerializeField]
	private TextMeshProUGUI m_LabelUGUI;

	// Token: 0x04001446 RID: 5190
	[Header("Images")]
	[SerializeField]
	private GameObject m_Arrows;

	// Token: 0x04001447 RID: 5191
	[Header("Button")]
	[SerializeField]
	private BaseUIButton m_Button;

	// Token: 0x04001448 RID: 5192
	private Action m_Callback;

	// Token: 0x04001449 RID: 5193
	private bool m_IsClicked;
}
