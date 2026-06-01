using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x02000104 RID: 260
public class CH5FenceDoor : TMGMonoBehaviour
{
	// Token: 0x170000DC RID: 220
	// (get) Token: 0x06000C4C RID: 3148 RVA: 0x0004DEBE File Offset: 0x0004C0BE
	public Transform AttackLocation
	{
		get
		{
			return this.m_AttackLocation;
		}
	}

	// Token: 0x06000C4D RID: 3149 RVA: 0x0004DEC8 File Offset: 0x0004C0C8
	public void Open()
	{
		Sequence sequence = DOTween.Sequence();
		float num = 0.5f;
		sequence.Insert(num, this.m_LeftDoor.DOLocalRotate(new Vector3(0f, 75f, 0f), 1f, RotateMode.LocalAxisAdd).SetEase(Ease.OutQuad));
		sequence.Insert(num, this.m_RightDoor.DOLocalRotate(new Vector3(0f, -97f, 0f), 1f, RotateMode.LocalAxisAdd).SetEase(Ease.OutQuad));
		sequence.InsertCallback(num, delegate
		{
			this.m_Chains.SetActive(false);
		});
	}

	// Token: 0x06000C4E RID: 3150 RVA: 0x0004DF5C File Offset: 0x0004C15C
	public void ForceOpen()
	{
		this.m_LeftDoor.localEulerAngles = new Vector3(0f, 75f, 0f);
		this.m_RightDoor.localEulerAngles = new Vector3(0f, -97f, 0f);
		this.m_Chains.SetActive(false);
	}

	// Token: 0x06000C4F RID: 3151 RVA: 0x0004DFB3 File Offset: 0x0004C1B3
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000B01 RID: 2817
	[SerializeField]
	private Transform m_LeftDoor;

	// Token: 0x04000B02 RID: 2818
	[SerializeField]
	private Transform m_RightDoor;

	// Token: 0x04000B03 RID: 2819
	[SerializeField]
	private GameObject m_Chains;

	// Token: 0x04000B04 RID: 2820
	[SerializeField]
	private Transform m_AttackLocation;
}
