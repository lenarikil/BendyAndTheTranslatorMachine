using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020001D2 RID: 466
public class SwayProp : TMGMonoBehaviour
{
	// Token: 0x060013FC RID: 5116 RVA: 0x0006D51F File Offset: 0x0006B71F
	public override void Init()
	{
		base.Init();
		this.m_InitialMinMax = this.m_MinMax;
	}

	// Token: 0x060013FD RID: 5117 RVA: 0x0006D533 File Offset: 0x0006B733
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		if (this.m_OnStart)
		{
			this.DOSway(true);
		}
	}

	// Token: 0x060013FE RID: 5118 RVA: 0x0006D54C File Offset: 0x0006B74C
	private void DOSway(bool isPositive)
	{
		base.transform.DOLocalRotate(this.GetRandomRotation(isPositive), Random.Range(this.m_DurationMin, this.m_DurationMax), RotateMode.Fast).SetEase(Ease.InOutQuad).OnComplete(delegate
		{
			this.DOSway(!isPositive);
		});
	}

	// Token: 0x060013FF RID: 5119 RVA: 0x0006D5B0 File Offset: 0x0006B7B0
	private void DOHeavySway(bool isPositive)
	{
		base.transform.DOLocalRotate(this.GetRandomRotation(isPositive), Random.Range(this.m_DurationMin / 4f, this.m_DurationMax / 4f), RotateMode.Fast).SetEase(Ease.InOutQuad).OnComplete(delegate
		{
			this.DOSway(!isPositive);
		});
	}

	// Token: 0x06001400 RID: 5120 RVA: 0x0006D620 File Offset: 0x0006B820
	private Vector3 GetRandomRotation(bool isPositive)
	{
		float num = (isPositive ? 0f : (-this.m_MinMax));
		float num2 = (isPositive ? this.m_MinMax : 0f);
		return new Vector3(this.GetRandomValue(num, num2), this.GetRandomValue(num, num2), this.GetRandomValue(num, num2));
	}

	// Token: 0x06001401 RID: 5121 RVA: 0x0006D66D File Offset: 0x0006B86D
	private float GetRandomValue(float min, float max)
	{
		return Random.Range(min, max);
	}

	// Token: 0x06001402 RID: 5122 RVA: 0x0006D676 File Offset: 0x0006B876
	public void Sway()
	{
		this.m_MinMax = this.m_InitialMinMax;
		base.transform.DOKill(false);
		this.DOSway(true);
	}

	// Token: 0x06001403 RID: 5123 RVA: 0x0006D698 File Offset: 0x0006B898
	public void HeavySway(float intensity)
	{
		this.m_MinMax = this.m_InitialMinMax * intensity;
		base.transform.DOKill(false);
		this.DOHeavySway(true);
	}

	// Token: 0x06001404 RID: 5124 RVA: 0x0006D6BC File Offset: 0x0006B8BC
	public void ResetSway()
	{
		base.transform.DOKill(false);
		base.transform.localEulerAngles = Vector3.zero;
		this.Sway();
	}

	// Token: 0x06001405 RID: 5125 RVA: 0x0006D6E1 File Offset: 0x0006B8E1
	public void Stop()
	{
		base.transform.DOKill(false);
		base.transform.DOLocalRotate(Vector3.zero, 1f, RotateMode.Fast).OnComplete(delegate
		{
			base.transform.localEulerAngles = Vector3.zero;
		});
	}

	// Token: 0x06001406 RID: 5126 RVA: 0x0006D718 File Offset: 0x0006B918
	protected override void OnDisposed()
	{
		base.transform.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x040012C6 RID: 4806
	[SerializeField]
	private float m_MinMax = 1f;

	// Token: 0x040012C7 RID: 4807
	[Header("Duration")]
	[SerializeField]
	private float m_DurationMin = 2f;

	// Token: 0x040012C8 RID: 4808
	[SerializeField]
	private float m_DurationMax = 3.5f;

	// Token: 0x040012C9 RID: 4809
	[Header("Options")]
	[SerializeField]
	private bool m_OnStart = true;

	// Token: 0x040012CA RID: 4810
	private float m_InitialMinMax;
}
