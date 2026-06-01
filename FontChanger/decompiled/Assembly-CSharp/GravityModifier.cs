using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000153 RID: 339
public class GravityModifier : TMGMonoBehaviour
{
	// Token: 0x0600106C RID: 4204 RVA: 0x0005E033 File Offset: 0x0005C233
	public override void Init()
	{
		base.Init();
		this.m_Rigidbody = base.GetComponent<Rigidbody>();
		this.m_Timer = 0f;
	}

	// Token: 0x0600106D RID: 4205 RVA: 0x0005E054 File Offset: 0x0005C254
	private void Update()
	{
		if (this.m_UseKinematic && !this.m_IsKinematic)
		{
			this.m_Timer += Time.deltaTime;
			if (this.m_Timer > this.m_TimerMax && this.m_Rigidbody.velocity.magnitude <= 0.1f)
			{
				this.LockRigidbody();
			}
		}
		if (base.transform.position.y < this.m_KillYValue && !this.m_IsKinematic)
		{
			this.LockRigidbody();
		}
	}

	// Token: 0x0600106E RID: 4206 RVA: 0x0005E0D7 File Offset: 0x0005C2D7
	private void LockRigidbody()
	{
		this.m_Rigidbody.Sleep();
		this.m_IsKinematic = true;
		this.m_Rigidbody.isKinematic = this.m_IsKinematic;
		base.enabled = false;
	}

	// Token: 0x0600106F RID: 4207 RVA: 0x0005E104 File Offset: 0x0005C304
	private void FixedUpdate()
	{
		if (!this.m_IsKinematic && this.m_Rigidbody.velocity.magnitude > 0.25f)
		{
			this.m_Rigidbody.AddForce(Physics.gravity * this.modifier);
		}
	}

	// Token: 0x06001070 RID: 4208 RVA: 0x0005E14E File Offset: 0x0005C34E
	public void TriggerKinematic()
	{
		this.m_UseKinematic = true;
	}

	// Token: 0x06001071 RID: 4209 RVA: 0x0005E157 File Offset: 0x0005C357
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000DBC RID: 3516
	[SerializeField]
	private float modifier = 4f;

	// Token: 0x04000DBD RID: 3517
	[SerializeField]
	private bool m_UseKinematic;

	// Token: 0x04000DBE RID: 3518
	private Rigidbody m_Rigidbody;

	// Token: 0x04000DBF RID: 3519
	private float m_KillYValue = -1000f;

	// Token: 0x04000DC0 RID: 3520
	private float m_Timer;

	// Token: 0x04000DC1 RID: 3521
	private float m_TimerMax = 3f;

	// Token: 0x04000DC2 RID: 3522
	private bool m_IsKinematic;
}
