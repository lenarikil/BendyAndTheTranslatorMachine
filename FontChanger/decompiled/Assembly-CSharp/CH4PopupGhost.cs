using System;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020000D8 RID: 216
public class CH4PopupGhost : TMGMonoBehaviour
{
	// Token: 0x06000A58 RID: 2648 RVA: 0x00041738 File Offset: 0x0003F938
	public void Activate()
	{
		S13AudioSource componentInChildren = base.GetComponentInChildren<S13AudioSource>();
		if (componentInChildren != null)
		{
			componentInChildren.Play();
		}
		this.m_Ghost.DOLocalMoveY(3f, 0.2f, false).SetRelative<Tweener>().SetEase(Ease.Linear);
		this.m_LeftArm.DOLocalRotate(new Vector3(0f, -100f, 0f), 0.15f, RotateMode.LocalAxisAdd).SetDelay(0.2f).SetEase(Ease.OutBounce);
		this.m_RightArm.DOLocalRotate(new Vector3(0f, 100f, 0f), 0.15f, RotateMode.LocalAxisAdd).SetDelay(0.2f).SetEase(Ease.OutBounce);
	}

	// Token: 0x06000A59 RID: 2649 RVA: 0x000417EB File Offset: 0x0003F9EB
	protected override void OnDisposed()
	{
		this.m_Ghost.DOKill(false);
		this.m_LeftArm.DOKill(false);
		this.m_RightArm.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x04000922 RID: 2338
	[SerializeField]
	private Transform m_Ghost;

	// Token: 0x04000923 RID: 2339
	[SerializeField]
	private Transform m_LeftArm;

	// Token: 0x04000924 RID: 2340
	[SerializeField]
	private Transform m_RightArm;
}
