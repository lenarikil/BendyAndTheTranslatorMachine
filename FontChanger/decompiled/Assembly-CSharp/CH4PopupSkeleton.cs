using System;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020000D9 RID: 217
public class CH4PopupSkeleton : TMGMonoBehaviour
{
	// Token: 0x06000A5B RID: 2651 RVA: 0x00041824 File Offset: 0x0003FA24
	public void Activate()
	{
		S13AudioSource componentInChildren = base.GetComponentInChildren<S13AudioSource>();
		if (componentInChildren != null)
		{
			componentInChildren.Play();
		}
		this.m_Skeleton.DOLocalMoveY(3f, 0.2f, false).SetRelative<Tweener>().SetEase(Ease.Linear);
	}

	// Token: 0x06000A5C RID: 2652 RVA: 0x00041869 File Offset: 0x0003FA69
	protected override void OnDisposed()
	{
		this.m_Skeleton.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x04000925 RID: 2341
	[SerializeField]
	private Transform m_Skeleton;
}
