using System;
using System.Collections;
using TMG.Core;
using UnityEngine;

// Token: 0x020001C5 RID: 453
public class InitDispose : TMGMonoBehaviour
{
	// Token: 0x060013BA RID: 5050 RVA: 0x0006C94C File Offset: 0x0006AB4C
	public override void Init()
	{
		base.Init();
		if (!base.IsDisposed && !this.m_OnStart)
		{
			base.StartCoroutine(this.ActualDispose());
		}
	}

	// Token: 0x060013BB RID: 5051 RVA: 0x0006C971 File Offset: 0x0006AB71
	public override void InitOnComplete()
	{
		if (!base.IsDisposed && this.m_OnStart)
		{
			base.StartCoroutine(this.ActualDispose());
		}
	}

	// Token: 0x060013BC RID: 5052 RVA: 0x0006C990 File Offset: 0x0006AB90
	private IEnumerator ActualDispose()
	{
		yield return new WaitForEndOfFrame();
		base.Dispose();
		yield break;
	}

	// Token: 0x060013BD RID: 5053 RVA: 0x0006C99F File Offset: 0x0006AB9F
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400128F RID: 4751
	[SerializeField]
	private bool m_OnStart;
}
