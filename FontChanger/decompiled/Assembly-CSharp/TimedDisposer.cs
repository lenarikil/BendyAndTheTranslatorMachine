using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020001C9 RID: 457
public class TimedDisposer : TMGMonoBehaviour
{
	// Token: 0x060013CF RID: 5071 RVA: 0x0006CC83 File Offset: 0x0006AE83
	public override void OnEnable()
	{
		base.OnEnable();
		this.m_Sequence = DOTween.Sequence();
		this.m_Sequence.InsertCallback(this.m_TimeDelay, new TweenCallback(this.Dispose));
	}

	// Token: 0x060013D0 RID: 5072 RVA: 0x0006CCB5 File Offset: 0x0006AEB5
	public override void OnDisable()
	{
		base.OnDisable();
		this.KillSequence();
	}

	// Token: 0x060013D1 RID: 5073 RVA: 0x0006CCC3 File Offset: 0x0006AEC3
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
	}

	// Token: 0x060013D2 RID: 5074 RVA: 0x0006CCE0 File Offset: 0x0006AEE0
	protected override void OnDisposed()
	{
		this.KillSequence();
		base.OnDisposed();
	}

	// Token: 0x0400129B RID: 4763
	[SerializeField]
	private float m_TimeDelay;

	// Token: 0x0400129C RID: 4764
	private Sequence m_Sequence;
}
