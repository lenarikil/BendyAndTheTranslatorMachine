using System;
using TMG.UI.Controls;
using UnityEngine;

// Token: 0x020001F0 RID: 496
public class ControlsPromptController : AbstractPromptController
{
	// Token: 0x06001504 RID: 5380 RVA: 0x000725EB File Offset: 0x000707EB
	public override void InitController(object _data)
	{
		base.InitController(_data);
	}

	// Token: 0x06001505 RID: 5381 RVA: 0x000725F4 File Offset: 0x000707F4
	public override void PlayInComplete()
	{
		this.AddListeners();
		base.PlayInComplete();
	}

	// Token: 0x06001506 RID: 5382 RVA: 0x00072602 File Offset: 0x00070802
	private void HandleBackBtnOnClick(object sender, EventArgs e)
	{
		this.RemoveListeners();
		base.Kill();
	}

	// Token: 0x06001507 RID: 5383 RVA: 0x00072610 File Offset: 0x00070810
	private void AddListeners()
	{
		this.m_BackBtn.OnClick += this.HandleBackBtnOnClick;
		this.m_BackBGBtn.OnClick += this.HandleBackBtnOnClick;
	}

	// Token: 0x06001508 RID: 5384 RVA: 0x00072640 File Offset: 0x00070840
	private void RemoveListeners()
	{
		this.m_BackBtn.OnClick -= this.HandleBackBtnOnClick;
		this.m_BackBGBtn.OnClick -= this.HandleBackBtnOnClick;
	}

	// Token: 0x06001509 RID: 5385 RVA: 0x00072670 File Offset: 0x00070870
	protected override void OnDisposed()
	{
		this.RemoveListeners();
		base.OnDisposed();
	}

	// Token: 0x04001399 RID: 5017
	[Header("Buttons")]
	[SerializeField]
	private BaseUIButton m_BackBtn;

	// Token: 0x0400139A RID: 5018
	[SerializeField]
	private BaseUIButton m_BackBGBtn;
}
