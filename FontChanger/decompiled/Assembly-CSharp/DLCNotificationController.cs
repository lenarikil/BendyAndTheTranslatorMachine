using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

// Token: 0x020001EC RID: 492
public class DLCNotificationController : AbstractGameMenuController
{
	// Token: 0x060014EC RID: 5356 RVA: 0x000720D7 File Offset: 0x000702D7
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_MessageLbl.text = (string)_data;
		this.m_PlayInDelay = 1f;
		this.m_PlayoutDelay = 4f;
	}

	// Token: 0x060014ED RID: 5357 RVA: 0x00072107 File Offset: 0x00070307
	public override void PlayInComplete()
	{
		base.PlayInComplete();
		base.Kill();
	}

	// Token: 0x060014EE RID: 5358 RVA: 0x00072115 File Offset: 0x00070315
	public void KillNow()
	{
		this.m_PlayoutDelay = 0f;
		this.m_Visuals.DOKill(false);
		base.Kill();
	}

	// Token: 0x060014EF RID: 5359 RVA: 0x00072135 File Offset: 0x00070335
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04001385 RID: 4997
	[Header("TextMeshPro")]
	[SerializeField]
	private TextMeshProUGUI m_MessageLbl;
}
