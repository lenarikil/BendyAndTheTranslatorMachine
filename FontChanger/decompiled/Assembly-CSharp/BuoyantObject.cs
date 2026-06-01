using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020001BE RID: 446
public class BuoyantObject : TMGMonoBehaviour
{
	// Token: 0x0600139F RID: 5023 RVA: 0x0006C279 File Offset: 0x0006A479
	public override void OnEnable()
	{
		if (this.m_OnStart)
		{
			this.Buoyancy(true);
		}
	}

	// Token: 0x060013A0 RID: 5024 RVA: 0x0006C28C File Offset: 0x0006A48C
	public void Buoyancy(bool isPositive)
	{
		base.transform.DOKill(false);
		base.transform.DOLocalRotate(this.GetRandomRotation(isPositive), 2f, RotateMode.Fast).SetEase(Ease.InOutQuad).OnComplete(delegate
		{
			this.Buoyancy(!isPositive);
		});
	}

	// Token: 0x060013A1 RID: 5025 RVA: 0x0006C2F0 File Offset: 0x0006A4F0
	private Vector3 GetRandomRotation(bool isPositive)
	{
		float num = (isPositive ? 0f : (-1f));
		float num2 = (isPositive ? 1f : 0f);
		return new Vector3(this.GetRandomValue(num, num2), 0f, this.GetRandomValue(-1f, 1f));
	}

	// Token: 0x060013A2 RID: 5026 RVA: 0x0006C33F File Offset: 0x0006A53F
	private float GetRandomValue(float min, float max)
	{
		return Random.Range(min, max);
	}

	// Token: 0x060013A3 RID: 5027 RVA: 0x0006C348 File Offset: 0x0006A548
	protected override void OnDisposed()
	{
		base.transform.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x04001281 RID: 4737
	[SerializeField]
	private bool m_OnStart;
}
