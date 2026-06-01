using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x020000A4 RID: 164
public class CH3Dropbox : Interactable
{
	// Token: 0x14000014 RID: 20
	// (add) Token: 0x06000789 RID: 1929 RVA: 0x000310BC File Offset: 0x0002F2BC
	// (remove) Token: 0x0600078A RID: 1930 RVA: 0x000310F4 File Offset: 0x0002F2F4
	public event EventHandler OnDopped;

	// Token: 0x0600078B RID: 1931 RVA: 0x0003112C File Offset: 0x0002F32C
	public override void OnInteract()
	{
		this.m_Door.DOKill(false);
		this.m_Door.DOLocalRotate(new Vector3(0f, 0f, 360f), 2f, RotateMode.LocalAxisAdd).SetEase(Ease.OutElastic).OnComplete(new TweenCallback(this.SendOnDropped));
	}

	// Token: 0x0600078C RID: 1932 RVA: 0x00031184 File Offset: 0x0002F384
	private void SendOnDropped()
	{
		this.OnDopped.Send(this);
	}

	// Token: 0x0600078D RID: 1933 RVA: 0x00031192 File Offset: 0x0002F392
	protected override void OnDisposed()
	{
		this.OnDopped = null;
		base.OnDisposed();
	}

	// Token: 0x040006CB RID: 1739
	[Header("Dropbox")]
	[SerializeField]
	private Transform m_Door;
}
