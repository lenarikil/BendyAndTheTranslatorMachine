using System;
using DG.Tweening;
using TMG.Core;
using TMG.UI.Controls;
using UnityEngine;

// Token: 0x020001FF RID: 511
public class MenuItemArrows : TMGMonoBehaviour
{
	// Token: 0x140000A7 RID: 167
	// (add) Token: 0x060015D4 RID: 5588 RVA: 0x00076A90 File Offset: 0x00074C90
	// (remove) Token: 0x060015D5 RID: 5589 RVA: 0x00076AC8 File Offset: 0x00074CC8
	public event EventHandler OnLeft;

	// Token: 0x140000A8 RID: 168
	// (add) Token: 0x060015D6 RID: 5590 RVA: 0x00076B00 File Offset: 0x00074D00
	// (remove) Token: 0x060015D7 RID: 5591 RVA: 0x00076B38 File Offset: 0x00074D38
	public event EventHandler OnRight;

	// Token: 0x060015D8 RID: 5592 RVA: 0x00076B70 File Offset: 0x00074D70
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_OriginSprite = this.m_LeftArrow.Button.image.sprite;
		this.m_LeftArrow.OnClick += this.HandleLeftArrowOnClick;
		this.m_RightArrow.OnClick += this.HandleRightArrowOnClick;
	}

	// Token: 0x060015D9 RID: 5593 RVA: 0x00076BCC File Offset: 0x00074DCC
	private void HandleLeftArrowOnClick(object sender, EventArgs e)
	{
		this.OnLeft.Send(this);
	}

	// Token: 0x060015DA RID: 5594 RVA: 0x00076BDA File Offset: 0x00074DDA
	private void HandleRightArrowOnClick(object sender, EventArgs e)
	{
		this.OnRight.Send(this);
	}

	// Token: 0x060015DB RID: 5595 RVA: 0x00076BE8 File Offset: 0x00074DE8
	public void TriggerLeft()
	{
		this.ResetSequence();
		this.m_LeftArrow.Button.image.sprite = this.m_LeftArrow.Button.spriteState.pressedSprite;
		this.OnLeft.Send(this);
		this.m_Sequence.InsertCallback(0.1f, new TweenCallback(this.ResetSprites));
	}

	// Token: 0x060015DC RID: 5596 RVA: 0x00076C54 File Offset: 0x00074E54
	public void TriggerRight()
	{
		this.ResetSequence();
		this.m_RightArrow.Button.image.sprite = this.m_RightArrow.Button.spriteState.pressedSprite;
		this.OnRight.Send(this);
		this.m_Sequence.InsertCallback(0.1f, new TweenCallback(this.ResetSprites));
	}

	// Token: 0x060015DD RID: 5597 RVA: 0x00076CBD File Offset: 0x00074EBD
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
	}

	// Token: 0x060015DE RID: 5598 RVA: 0x00076CDA File Offset: 0x00074EDA
	private void ResetSequence()
	{
		this.KillSequence();
		this.ResetSprites();
		this.m_Sequence = DOTween.Sequence();
	}

	// Token: 0x060015DF RID: 5599 RVA: 0x00076CF3 File Offset: 0x00074EF3
	private void ResetSprites()
	{
		this.m_LeftArrow.Button.image.sprite = this.m_OriginSprite;
		this.m_RightArrow.Button.image.sprite = this.m_OriginSprite;
	}

	// Token: 0x060015E0 RID: 5600 RVA: 0x00076D2B File Offset: 0x00074F2B
	protected override void OnDisposed()
	{
		this.KillSequence();
		this.OnLeft = null;
		this.OnRight = null;
		this.m_OriginSprite = null;
		base.OnDisposed();
	}

	// Token: 0x0400143E RID: 5182
	[SerializeField]
	private BaseUIButton m_LeftArrow;

	// Token: 0x0400143F RID: 5183
	[SerializeField]
	private BaseUIButton m_RightArrow;

	// Token: 0x04001440 RID: 5184
	private Sequence m_Sequence;

	// Token: 0x04001441 RID: 5185
	private Sprite m_OriginSprite;
}
