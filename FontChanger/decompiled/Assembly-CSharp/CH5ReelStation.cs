using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x02000108 RID: 264
public class CH5ReelStation : TMGMonoBehaviour
{
	// Token: 0x14000058 RID: 88
	// (add) Token: 0x06000CD1 RID: 3281 RVA: 0x000502AC File Offset: 0x0004E4AC
	// (remove) Token: 0x06000CD2 RID: 3282 RVA: 0x000502E4 File Offset: 0x0004E4E4
	public event EventHandler OnInteracted;

	// Token: 0x14000059 RID: 89
	// (add) Token: 0x06000CD3 RID: 3283 RVA: 0x0005031C File Offset: 0x0004E51C
	// (remove) Token: 0x06000CD4 RID: 3284 RVA: 0x00050354 File Offset: 0x0004E554
	public event EventHandler OnComplete;

	// Token: 0x06000CD5 RID: 3285 RVA: 0x00050389 File Offset: 0x0004E589
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_EmptyReel.gameObject.SetActive(false);
		this.m_Reel.gameObject.SetActive(false);
	}

	// Token: 0x06000CD6 RID: 3286 RVA: 0x000503B3 File Offset: 0x0004E5B3
	public void Activate()
	{
		this.m_EmptyReel.gameObject.SetActive(true);
		this.m_EmptyReel.OnInteracted += this.HandleEmptyReelOnInteracted;
		this.m_EmptyReel.SetActive(true);
	}

	// Token: 0x06000CD7 RID: 3287 RVA: 0x000503EC File Offset: 0x0004E5EC
	private void HandleEmptyReelOnInteracted(object sender, EventArgs e)
	{
		this.m_EmptyReel.OnInteracted -= this.HandleEmptyReelOnInteracted;
		this.m_EmptyReel.Dispose();
		this.OnInteracted.Send(this);
		Vector3 localPosition = this.m_Reel.localPosition;
		Vector3 vector = localPosition - new Vector3(0.2f, 0f, 0f);
		this.m_Reel.localPosition = vector;
		this.m_Reel.gameObject.SetActive(true);
		Sequence sequence = DOTween.Sequence();
		sequence.Insert(0f, this.m_Reel.DOLocalMove(localPosition, 0.5f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(0.5f, this.m_Reel.DOLocalRotate(new Vector3(720f, 0f, 0f), 4f, RotateMode.LocalAxisAdd).SetDelay(0.5f).SetEase(Ease.Linear));
		sequence.InsertCallback(2f, delegate
		{
			this.OnComplete.Send(this);
		});
	}

	// Token: 0x06000CD8 RID: 3288 RVA: 0x000504EC File Offset: 0x0004E6EC
	protected override void OnDisposed()
	{
		this.OnComplete = null;
		base.OnDisposed();
	}

	// Token: 0x04000B55 RID: 2901
	[SerializeField]
	private Interactable m_EmptyReel;

	// Token: 0x04000B56 RID: 2902
	[SerializeField]
	private Transform m_Reel;
}
