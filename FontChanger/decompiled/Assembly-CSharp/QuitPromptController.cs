using System;
using DG.Tweening;
using TMG.UI.Controls;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x020001F1 RID: 497
public class QuitPromptController : AbstractPromptController
{
	// Token: 0x0600150B RID: 5387 RVA: 0x00072688 File Offset: 0x00070888
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_FullBlocker.enabled = false;
		this.m_FullBlocker.color = new Color(this.m_FullBlocker.color.r, this.m_FullBlocker.color.g, this.m_FullBlocker.color.b, 0f);
	}

	// Token: 0x0600150C RID: 5388 RVA: 0x000726ED File Offset: 0x000708ED
	public override void PlayInComplete()
	{
		this.AddListeners();
	}

	// Token: 0x0600150D RID: 5389 RVA: 0x000726F5 File Offset: 0x000708F5
	private void HandleYesBtnOnClick(object sender, EventArgs e)
	{
		this.RemoveListeners();
		this.m_IsQuitting = true;
		base.Kill();
	}

	// Token: 0x0600150E RID: 5390 RVA: 0x0007270A File Offset: 0x0007090A
	private void HandleNoBtnOnClick(object sender, EventArgs e)
	{
		this.RemoveListeners();
		this.m_IsQuitting = false;
		base.Kill();
	}

	// Token: 0x0600150F RID: 5391 RVA: 0x00072720 File Offset: 0x00070920
	public override void PlayOutComplete()
	{
		if (this.m_IsQuitting)
		{
			DOTweenUtil.DOAudioListenerVolume(0f, 0.4f, null);
			this.m_FullBlocker.enabled = true;
			this.m_FullBlocker.DOFade(1f, 0.5f).SetEase(Ease.Linear).OnComplete(delegate
			{
				SceneManager.LoadScene("Reset");
				base.PlayOutComplete();
			});
			return;
		}
		base.PlayOutComplete();
	}

	// Token: 0x06001510 RID: 5392 RVA: 0x00072786 File Offset: 0x00070986
	private void AddListeners()
	{
		this.YesBtn.OnClick += this.HandleYesBtnOnClick;
		this.NoBtn.OnClick += this.HandleNoBtnOnClick;
	}

	// Token: 0x06001511 RID: 5393 RVA: 0x000727B6 File Offset: 0x000709B6
	private void RemoveListeners()
	{
		this.YesBtn.OnClick -= this.HandleYesBtnOnClick;
		this.NoBtn.OnClick -= this.HandleNoBtnOnClick;
	}

	// Token: 0x06001512 RID: 5394 RVA: 0x000727E6 File Offset: 0x000709E6
	protected override void OnDisposed()
	{
		this.RemoveListeners();
		this.m_FullBlocker.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x0400139B RID: 5019
	[Header("Blockers")]
	[SerializeField]
	private Image m_FullBlocker;

	// Token: 0x0400139C RID: 5020
	[Header("Buttons")]
	[SerializeField]
	private BaseUIButton YesBtn;

	// Token: 0x0400139D RID: 5021
	[SerializeField]
	private BaseUIButton NoBtn;

	// Token: 0x0400139E RID: 5022
	private bool m_IsQuitting;
}
