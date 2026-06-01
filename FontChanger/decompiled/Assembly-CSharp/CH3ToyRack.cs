using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000B1 RID: 177
public class CH3ToyRack : TMGMonoBehaviour
{
	// Token: 0x06000838 RID: 2104 RVA: 0x00034C0A File Offset: 0x00032E0A
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.DOSway(true);
	}

	// Token: 0x06000839 RID: 2105 RVA: 0x00034C1C File Offset: 0x00032E1C
	private void DOSway(bool isPositive)
	{
		this.m_Content.DOLocalRotate(this.GetRandomRotation(isPositive), Random.Range(2f, 3.5f), RotateMode.Fast).SetEase(Ease.InOutQuad).OnComplete(delegate
		{
			this.DOSway(!isPositive);
		});
	}

	// Token: 0x0600083A RID: 2106 RVA: 0x00034C7C File Offset: 0x00032E7C
	private Vector3 GetRandomRotation(bool isPositive)
	{
		float num = (isPositive ? 0f : (-1f));
		float num2 = (isPositive ? 1f : 0f);
		return new Vector3(this.GetRandomValue(num, num2), this.GetRandomValue(num, num2), this.GetRandomValue(num, num2));
	}

	// Token: 0x0600083B RID: 2107 RVA: 0x00034CC6 File Offset: 0x00032EC6
	private float GetRandomValue(float min, float max)
	{
		return Random.Range(min, max);
	}

	// Token: 0x0600083C RID: 2108 RVA: 0x00034CCF File Offset: 0x00032ECF
	protected override void OnDisposed()
	{
		this.m_Content.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x04000742 RID: 1858
	[SerializeField]
	private Transform m_Content;
}
