using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x0200019D RID: 413
public class InteractableDrawer : Interactable
{
	// Token: 0x0600120E RID: 4622 RVA: 0x00065A54 File Offset: 0x00063C54
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_OriginPosition = base.transform.localPosition;
		this.m_DrawerClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Drawer");
	}

	// Token: 0x0600120F RID: 4623 RVA: 0x00065A84 File Offset: 0x00063C84
	public override void OnInteract()
	{
		base.transform.DOKill(false);
		if (this.m_IsOpen)
		{
			base.transform.DOLocalMoveX(this.m_OriginPosition.x, 1f, false).SetEase(Ease.InOutQuad);
		}
		else
		{
			base.transform.DOLocalMoveX(-0.2f, 1f, false).SetEase(Ease.InOutQuad);
		}
		this.m_IsOpen = !this.m_IsOpen;
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_DrawerClip, base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
	}

	// Token: 0x06001210 RID: 4624 RVA: 0x00065B1C File Offset: 0x00063D1C
	protected override void OnDisposed()
	{
		this.m_DrawerClip = null;
		base.OnDisposed();
	}

	// Token: 0x04001181 RID: 4481
	private AudioClip m_DrawerClip;

	// Token: 0x04001182 RID: 4482
	private Vector3 m_OriginPosition;

	// Token: 0x04001183 RID: 4483
	private bool m_IsOpen;
}
