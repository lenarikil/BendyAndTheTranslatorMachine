using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020001C8 RID: 456
public class SimpleOnHit : TMGMonoBehaviour
{
	// Token: 0x1400009F RID: 159
	// (add) Token: 0x060013C8 RID: 5064 RVA: 0x0006CB24 File Offset: 0x0006AD24
	// (remove) Token: 0x060013C9 RID: 5065 RVA: 0x0006CB5C File Offset: 0x0006AD5C
	public event EventHandler OnHit;

	// Token: 0x140000A0 RID: 160
	// (add) Token: 0x060013CA RID: 5066 RVA: 0x0006CB94 File Offset: 0x0006AD94
	// (remove) Token: 0x060013CB RID: 5067 RVA: 0x0006CBCC File Offset: 0x0006ADCC
	public event EventHandler OnHitGeneric;

	// Token: 0x060013CC RID: 5068 RVA: 0x0006CC04 File Offset: 0x0006AE04
	private void OnCollisionEnter(Collision collision)
	{
		if (!this.m_IsHit)
		{
			this.m_IsHit = true;
			if (collision.gameObject.GetComponent<Rigidbody>())
			{
				this.OnHit.Send(this);
				return;
			}
			if (collision.gameObject.GetComponent<IgnoreObject>())
			{
				this.m_IsHit = false;
				return;
			}
			this.OnHitGeneric.Send(this);
		}
	}

	// Token: 0x060013CD RID: 5069 RVA: 0x0006CC65 File Offset: 0x0006AE65
	protected override void OnDisposed()
	{
		this.OnHit = null;
		this.OnHitGeneric = null;
		base.OnDisposed();
	}

	// Token: 0x0400129A RID: 4762
	private bool m_IsHit;
}
