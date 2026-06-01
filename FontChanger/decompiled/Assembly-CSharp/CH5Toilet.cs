using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x0200010D RID: 269
public class CH5Toilet : TMGMonoBehaviour
{
	// Token: 0x1400005C RID: 92
	// (add) Token: 0x06000CF6 RID: 3318 RVA: 0x00050974 File Offset: 0x0004EB74
	// (remove) Token: 0x06000CF7 RID: 3319 RVA: 0x000509AC File Offset: 0x0004EBAC
	public event EventHandler OnInteracted;

	// Token: 0x1400005D RID: 93
	// (add) Token: 0x06000CF8 RID: 3320 RVA: 0x000509E4 File Offset: 0x0004EBE4
	// (remove) Token: 0x06000CF9 RID: 3321 RVA: 0x00050A1C File Offset: 0x0004EC1C
	public event EventHandler OnComplete;

	// Token: 0x06000CFA RID: 3322 RVA: 0x00050A51 File Offset: 0x0004EC51
	public override void InitOnComplete()
	{
		this.m_Lid.SetActive(false);
	}

	// Token: 0x06000CFB RID: 3323 RVA: 0x00050A5F File Offset: 0x0004EC5F
	public void Activate()
	{
		this.m_Lid.OnInteracted += this.HandleLidOnInteracted;
		this.m_Lid.SetActive(true);
	}

	// Token: 0x06000CFC RID: 3324 RVA: 0x00050A84 File Offset: 0x0004EC84
	public void ForceComplete()
	{
		this.m_Lid.gameObject.layer = LayerMask.NameToLayer("InvisibleCollider");
		this.m_Lid.transform.localPosition += new Vector3(0.7f, 0f, 0f);
		this.m_Lid.transform.localEulerAngles = new Vector3(0f, 20f, 0f);
	}

	// Token: 0x06000CFD RID: 3325 RVA: 0x00050B00 File Offset: 0x0004ED00
	private void HandleLidOnInteracted(object sender, EventArgs e)
	{
		this.m_Lid.OnInteracted -= this.HandleLidOnInteracted;
		this.OnInteracted.Send(this);
		this.m_Lid.gameObject.layer = LayerMask.NameToLayer("InvisibleCollider");
		this.m_Lid.transform.DOLocalMoveX(0.7f, 1f, false).SetEase(Ease.InOutQuad);
		this.m_Lid.transform.DOLocalRotate(new Vector3(0f, 20f, 0f), 1f, RotateMode.Fast).OnComplete(new TweenCallback(this.SendOnComplete));
	}

	// Token: 0x06000CFE RID: 3326 RVA: 0x00050BA8 File Offset: 0x0004EDA8
	private void SendOnComplete()
	{
		this.OnComplete.Send(this);
	}

	// Token: 0x06000CFF RID: 3327 RVA: 0x00050BB6 File Offset: 0x0004EDB6
	protected override void OnDisposed()
	{
		this.OnInteracted = null;
		this.OnComplete = null;
		base.OnDisposed();
	}

	// Token: 0x04000B65 RID: 2917
	[SerializeField]
	private Interactable m_Lid;
}
