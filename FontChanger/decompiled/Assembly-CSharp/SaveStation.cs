using System;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020001A4 RID: 420
public class SaveStation : TMGMonoBehaviour
{
	// Token: 0x14000096 RID: 150
	// (add) Token: 0x06001247 RID: 4679 RVA: 0x000663FC File Offset: 0x000645FC
	// (remove) Token: 0x06001248 RID: 4680 RVA: 0x00066434 File Offset: 0x00064634
	public event EventHandler OnSaving;

	// Token: 0x1700015B RID: 347
	// (get) Token: 0x06001249 RID: 4681 RVA: 0x00066469 File Offset: 0x00064669
	// (set) Token: 0x0600124A RID: 4682 RVA: 0x00066471 File Offset: 0x00064671
	public bool CanSave { get; private set; }

	// Token: 0x0600124B RID: 4683 RVA: 0x0006647A File Offset: 0x0006467A
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.EnableSaving();
	}

	// Token: 0x0600124C RID: 4684 RVA: 0x00066488 File Offset: 0x00064688
	public void EnableSaving()
	{
		this.CanSave = true;
		this.m_Interact.SetActive(true);
		this.m_Interact.OnInteracted += this.HandleOnInteracted;
	}

	// Token: 0x0600124D RID: 4685 RVA: 0x000664B4 File Offset: 0x000646B4
	public void DisableSaving()
	{
		this.CanSave = false;
		this.m_Interact.OnInteracted -= this.HandleOnInteracted;
		this.m_Interact.SetActive(false);
	}

	// Token: 0x0600124E RID: 4686 RVA: 0x000664E0 File Offset: 0x000646E0
	private void HandleOnInteracted(object sender, EventArgs e)
	{
		this.DisableSaving();
		S13AudioManager.Instance.InvokeEvent("evt_save_punchin", 0f);
		this.OnSaving.Send(this);
		this.OnSave().OnComplete(new TweenCallback(this.OnSaveComplete));
	}

	// Token: 0x0600124F RID: 4687 RVA: 0x00066520 File Offset: 0x00064720
	private Sequence OnSave()
	{
		this.ResetSequence();
		float num = 0f;
		Vector3 localPosition = this.m_Card.localPosition;
		Vector3 vector = localPosition + new Vector3(-0.075f, -0.2f, 0f);
		this.m_Sequence.Insert(num, this.m_Card.DOLocalMove(vector, 0.25f, false).SetEase(Ease.Linear));
		num += 0.25f;
		this.m_Sequence.Insert(num, this.m_Content.DOScaleY(1.01f, 0.05f).SetEase(Ease.OutQuad));
		num += 0.05f;
		this.m_Sequence.Insert(num, this.m_Content.DOScaleY(1f, 0.05f).SetEase(Ease.InQuad));
		num += 0.05f;
		this.m_Sequence.Insert(num, this.m_Card.DOLocalMove(localPosition, 0.25f, false).SetEase(Ease.Linear));
		return this.m_Sequence;
	}

	// Token: 0x06001250 RID: 4688 RVA: 0x00066618 File Offset: 0x00064818
	private void OnSaveComplete()
	{
		this.EnableSaving();
		if (GameManager.Instance.GameData.NoSaveFile != null && GameManager.Instance.GameData.NoSaveFile.ID == -1)
		{
			GameManager.Instance.GameDataManager.Save(false, true);
		}
	}

	// Token: 0x06001251 RID: 4689 RVA: 0x00066664 File Offset: 0x00064864
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_Sequence = DOTween.Sequence();
	}

	// Token: 0x06001252 RID: 4690 RVA: 0x00066677 File Offset: 0x00064877
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
	}

	// Token: 0x06001253 RID: 4691 RVA: 0x00066694 File Offset: 0x00064894
	protected override void OnDisposed()
	{
		this.KillSequence();
		base.OnDisposed();
	}

	// Token: 0x0400119D RID: 4509
	[SerializeField]
	private Transform m_Content;

	// Token: 0x0400119E RID: 4510
	[SerializeField]
	private Transform m_Card;

	// Token: 0x0400119F RID: 4511
	[SerializeField]
	private Interactable m_Interact;

	// Token: 0x040011A0 RID: 4512
	private Sequence m_Sequence;
}
