using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000151 RID: 337
public class FallDamangeController : TMGMonoBehaviour
{
	// Token: 0x06001061 RID: 4193 RVA: 0x0005DEBA File Offset: 0x0005C0BA
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_FallTrigger.SetActive(false);
		this.AddChecker();
	}

	// Token: 0x06001062 RID: 4194 RVA: 0x0005DED4 File Offset: 0x0005C0D4
	private void HandleFallCheckerOnEnter(object sender, EventArgs e)
	{
		this.m_FallChecker.OnEnter -= this.HandleFallCheckerOnEnter;
		this.AddTrigger();
	}

	// Token: 0x06001063 RID: 4195 RVA: 0x0005DEF4 File Offset: 0x0005C0F4
	private void HandleFallTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_FallTrigger.OnEnter -= this.HandleFallTriggerOnEnter;
		for (int i = 0; i < 3; i++)
		{
			GameManager.Instance.ShowHurtBorder(false);
		}
		this.AddChecker();
	}

	// Token: 0x06001064 RID: 4196 RVA: 0x0005DF35 File Offset: 0x0005C135
	private void AddChecker()
	{
		this.m_FallChecker.ResetTrigger();
		this.m_FallChecker.OnEnter += this.HandleFallCheckerOnEnter;
		this.m_FallChecker.SetActive(true);
	}

	// Token: 0x06001065 RID: 4197 RVA: 0x0005DF65 File Offset: 0x0005C165
	private void AddTrigger()
	{
		this.m_FallTrigger.ResetTrigger();
		this.m_FallTrigger.OnEnter += this.HandleFallTriggerOnEnter;
		this.m_FallTrigger.SetActive(true);
	}

	// Token: 0x06001066 RID: 4198 RVA: 0x0005DF95 File Offset: 0x0005C195
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000DB9 RID: 3513
	[SerializeField]
	private EventTrigger m_FallChecker;

	// Token: 0x04000DBA RID: 3514
	[SerializeField]
	private EventTrigger m_FallTrigger;
}
